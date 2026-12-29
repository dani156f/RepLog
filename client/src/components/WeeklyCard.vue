<template>
    <section class="panel min-w-0 p-4 sm:p-5 lg:p-6">
        <div class="flex flex-wrap items-center justify-between gap-x-3 gap-y-2">
            <div>
                <h2 class="text-lg font-extrabold sm:text-xl">Weekly Plan</h2>
                <p class="mt-1 text-sm text-muted">
                    {{ week.start === currentWeek ? 'This week' : format(week.start, { year: 'numeric' }) }}
                    <span class="mx-1">·</span> {{ completed }} of {{ week.days.length }} completed
                </p>
            </div>
            <DateNav :title="weekRange(week.start)" unit="week" @move="move" />
        </div>

        <div class="mt-5 grid grid-cols-7 gap-1 sm:gap-2">
            <button
                v-for="item in calendar"
                :key="item.date"
                type="button"
                :aria-label="`${item.weekday}, ${shortDate(item.date)}: ${item.description}`"
                :aria-current="item.isToday ? 'date' : undefined"
                class="flex min-h-[77px] min-w-0 flex-col items-center justify-center gap-1 rounded-lg border px-0.5 text-sm font-extrabold hover:border-muted"
                :class="item.isToday ? 'border-lime/70 bg-lime-dim' : 'border-edge bg-deep'"
                @click="open('detail', item.index)">
                <span class="text-xs uppercase tracking-wide" :class="item.isToday ? 'text-lime' : 'text-muted'">{{ item.weekday.slice(0, 3) }}</span>
                <span :class="{ 'text-lime': item.isToday }">{{ Number(item.date.slice(-2)) }}</span>
                <span
                    class="grid size-4 place-items-center"
                    :class="item.workout?.done ? 'rounded-full bg-lime text-deep' : item.workout && item.isToday ? 'text-lime' : 'text-muted'">
                    <AppIcon v-if="item.workout?.done" name="check" :size="12" />
                    <span v-else-if="item.workout" class="size-1.5 rounded-full bg-current"></span>
                    <AppIcon v-else name="minus" :size="12" />
                </span>
            </button>
        </div>

        <p v-if="error && !dialog" role="alert" class="alert mt-4">{{ error }}</p>

        <div class="mt-4 divide-y divide-edge">
            <div v-for="item in workouts" :key="item.day" class="flex min-h-[65px] items-center gap-2 py-1 sm:gap-3">
                <button type="button" class="flex min-h-11 min-w-0 flex-1 items-center gap-2.5 text-left hover:text-lime sm:gap-3" @click="open('detail', item.day)">
                    <span
                        class="grid size-9 shrink-0 place-items-center rounded-lg border sm:size-10"
                        :class="item.done ? 'border-lime-edge bg-lime-dim text-lime' : 'border-edge bg-deep text-muted'">
                        <AppIcon name="logo" :size="17" />
                    </span>
                    <span class="min-w-0">
                        <strong class="block break-words text-sm">{{ item.name }}</strong>
                        <span class="mt-0.5 block text-sm text-muted">{{ weekdays[item.day] }}{{ item.date === today ? ' · Today' : '' }}</span>
                    </span>
                </button>
                <StatusBadge :status="item.done ? 'Done' : item.date < today ? 'Missed' : item.date === today ? 'Today' : 'Planned'" />
                <CheckButton
                    :checked="item.done"
                    :disabled="pending || item.date > today"
                    :title="item.date > today ? 'Available on the workout date' : undefined"
                    :aria-label="`${item.done ? 'Undo completion for' : 'Mark complete:'} ${item.name} on ${weekdays[item.day]}`"
                    @click="check(item)" />
            </div>
            <div v-if="!workouts.length" class="rounded-xl border border-dashed border-edge p-5 text-sm text-muted">No workouts planned for this week.</div>
        </div>

        <div class="mt-4 flex flex-wrap items-center justify-between gap-2 border-t border-edge pt-3">
            <span class="flex items-center gap-2 text-sm font-bold text-muted">
                <template v-if="week.repeating"><AppIcon name="repeat" :size="16" /> Repeats weekly</template>
                <template v-else>One week</template>
            </span>
            <WeekCopyBar
                v-model:copied="store.copied"
                :start="week.start"
                :can-copy="week.days.length > 0"
                :can-paste="editable"
                :paste="(weeks) => store.paste(week.start, weeks)"
                note="Replaces the plan in those weeks. Completed workouts are kept, and other weeks stay the same.">
                <button v-if="editable" type="button" class="btn" @click="open('edit')">
                    <AppIcon name="pencil" :size="15" /> {{ week.days.length ? 'Edit plan' : 'Create plan' }}
                </button>
                <button v-else type="button" class="btn" @click="start = null">Back to this week</button>
            </WeekCopyBar>
        </div>

        <ModalShell v-if="dialog === 'edit'" title="Edit weekly plan" :error="error" @close="dialog = null">
            <PlanEditor :week="week" :pending="pending" @save="savePlan" />
        </ModalShell>

        <ModalShell v-if="dialog === 'detail'" :title="selected.workout?.name ?? 'Rest day'" :error="error" @close="dialog = null">
            <p class="mb-3 text-sm font-bold text-muted">{{ format(selected.date, { weekday: 'long', month: 'short', day: 'numeric' }) }}</p>
            <p class="mb-4 whitespace-pre-wrap break-words text-sm text-ink">{{ selected.workout ? selected.workout.notes || 'No exercises or notes added.' : 'No workout planned.' }}</p>
            <button v-if="selected.workout && selected.date <= today" type="button" class="btn-primary" :disabled="pending" @click="check(selected.workout)">
                <AppIcon name="check" :size="17" /> {{ selected.workout.done ? 'Undo completion' : 'Mark complete' }}
            </button>
            <button v-if="!selected.workout && editable" type="button" class="btn" @click="open('edit')">
                <AppIcon name="pencil" :size="17" /> Edit plan
            </button>
        </ModalShell>
    </section>
</template>

<script setup>
    import { computed, nextTick, ref } from 'vue'
    import AppIcon from '@/components/AppIcon.vue'
    import CheckButton from '@/components/CheckButton.vue'
    import DateNav from '@/components/DateNav.vue'
    import ModalShell from '@/components/ModalShell.vue'
    import PlanEditor from '@/components/PlanEditor.vue'
    import StatusBadge from '@/components/StatusBadge.vue'
    import WeekCopyBar from '@/components/WeekCopyBar.vue'
    import { format, monday, shift, shortDate, today, weekdays, weekRange } from '@/lib/dates'
    import { useTrainingStore } from '@/stores/training'

    const store = useTrainingStore()

    // The Monday of the shown week, null follows the current week
    const start = defineModel('start', { type: String, default: null })

    // null | edit | detail
    const dialog = ref(null)
    const selectedDay = ref(0)
    const pending = ref(false)
    const error = ref('')

    const currentWeek = computed(() => monday(today.value))
    const week = computed(() => store.weekOf(start.value ?? currentWeek.value))
    const editable = computed(() => week.value.start >= currentWeek.value)
    const completed = computed(() => week.value.days.filter((day) => day.done).length)

    const workouts = computed(() => [...week.value.days]
        .sort((a, b) => a.day - b.day)
        .map((day) => ({ ...day, date: shift(week.value.start, day.day) })))

    const calendar = computed(() => weekdays.map((weekday, index) => {
        const date = shift(week.value.start, index)
        const workout = week.value.days.find((day) => day.day === index)
        const status = workout?.done ? ', completed' : date < today.value ? ', missed' : ''
        return {
            weekday,
            index,
            date,
            workout,
            isToday: date === today.value,
            description: workout ? `${workout.name}${status}` : 'rest day',
        }
    }))

    const selected = computed(() => calendar.value[selectedDay.value])

    function move(direction) {
        error.value = ''
        const next = shift(week.value.start, 7 * direction)
        start.value = next === currentWeek.value ? null : next
    }

    function open(name, day = 0) {
        error.value = ''
        selectedDay.value = day
        dialog.value = name
    }

    async function run(action) {
        if (pending.value) {
            return
        }

        pending.value = true
        error.value = ''
        try {
            await action()
            dialog.value = null
        } catch (problem) {
            error.value = problem.message
        } finally {
            pending.value = false
        }
    }

    const check = (workout) => run(() => store.check(week.value.start, workout.day, !workout.done))
    const savePlan = (plan) => run(() => store.savePlan(week.value.start, plan))

    // Lets the overview open the editor for this week from its own button
    async function editCurrentWeek() {
        start.value = null
        await nextTick()
        open('edit')
    }

    defineExpose({ editCurrentWeek })
</script>
