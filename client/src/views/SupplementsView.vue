<template>
    <PageHeading title="Supplements" eyebrow="Daily routine">
        <button type="button" class="btn-primary" @click="open('add')"><AppIcon name="plus" :size="19" /> Add supplement</button>
    </PageHeading>

    <p v-if="error && !dialog" role="alert" class="alert">{{ error }}</p>

    <div class="grid min-w-0 items-start gap-4 xl:grid-cols-[minmax(0,1.7fr)_minmax(0,1fr)] xl:gap-5">
        <section class="panel min-w-0 p-4 sm:p-6">
            <div class="flex flex-wrap items-center justify-between gap-2">
                <h2 class="text-xl font-extrabold">Daily checklist</h2>
                <DateNav :title="weekRange(start)" unit="week" @move="(direction) => select(shift(selected, 7 * direction))" />
            </div>

            <div class="mt-4 grid grid-cols-7 gap-1 min-[400px]:gap-2">
                <button
                    v-for="item in calendar"
                    :key="item.date"
                    type="button"
                    :aria-label="`${format(item.date, { weekday: 'long', month: 'short', day: 'numeric' })}${item.date === today ? ' (Today)' : ''}`"
                    :aria-pressed="item.date === selected"
                    :aria-current="item.date === today ? 'date' : undefined"
                    class="flex min-h-[76px] min-w-0 flex-col items-center justify-center gap-1 rounded-lg border border-edge bg-deep text-sm font-extrabold hover:border-muted aria-pressed:border-lime/70 aria-pressed:bg-lime-dim aria-pressed:text-lime"
                    @click="select(item.date)">
                    <span class="text-xs uppercase">{{ item.weekday.slice(0, 3) }}</span>
                    <span>{{ Number(item.date.slice(-2)) }}</span>
                    <span class="grid size-4 place-items-center" :class="item.allTaken ? 'rounded-full bg-lime text-deep' : 'text-muted'">
                        <AppIcon v-if="item.allTaken" name="check" :size="12" />
                        <span v-else-if="item.planned" class="size-1.5 rounded-full bg-current"></span>
                        <AppIcon v-else name="minus" :size="12" />
                    </span>
                </button>
            </div>

            <div class="mt-4 flex min-h-20 items-center gap-3 rounded-xl border border-edge bg-deep p-3 sm:gap-4 sm:p-4">
                <div class="relative grid size-[52px] shrink-0 place-items-center rounded-full text-lime">
                    <svg aria-hidden="true" class="absolute inset-0" viewBox="0 0 52 52" fill="none" stroke-width="3">
                        <circle cx="26" cy="26" r="22" stroke="var(--color-edge)" />
                        <circle v-if="percent" cx="26" cy="26" r="22" stroke="currentColor" stroke-linecap="round" pathLength="100" :stroke-dasharray="`${percent} 100`" transform="rotate(-90 26 26)" />
                    </svg>
                    <AppIcon :name="percent === 100 ? 'check' : 'pill'" :size="20" />
                </div>
                <div class="min-w-0 flex-1">
                    <p class="text-base font-extrabold">{{ selected === today ? 'Today' : format(selected, { weekday: 'short', month: 'short', day: 'numeric' }) }}</p>
                    <p class="text-sm text-muted">{{ takenCount }} of {{ entries.length }} taken</p>
                </div>
                <button v-if="selected !== today" type="button" class="btn" @click="select(today)">Today</button>
            </div>

            <ul v-if="entries.length" class="mt-3 divide-y divide-edge">
                <li v-for="entry in entries" :key="entry.id" class="flex min-h-[66px] items-center gap-2 py-1 sm:gap-3">
                    <span
                        class="grid size-9 shrink-0 place-items-center rounded-lg border sm:size-10"
                        :class="entry.taken ? 'border-lime-edge bg-lime-dim text-lime' : 'border-edge bg-deep text-muted'">
                        <AppIcon name="pill" :size="17" />
                    </span>
                    <div class="min-w-0 flex-1 break-words">
                        <p class="text-sm font-extrabold">{{ entry.name }}</p>
                        <p class="mt-0.5 text-sm text-muted">{{ [entry.time, entry.amount].filter(Boolean).join(' · ') }}</p>
                    </div>
                    <StatusBadge :status="entry.taken ? 'Taken' : selected < today ? 'Missed' : selected > today ? 'Planned' : 'Pending'" />
                    <CheckButton
                        :checked="entry.taken"
                        :disabled="pending || selected > today"
                        :aria-label="`${entry.taken ? 'Undo taken:' : 'Mark as taken:'} ${entry.name}`"
                        @click="run(() => store.check(entry, selected, !entry.taken))" />
                </li>
            </ul>
            <div v-else class="mt-4 rounded-xl border border-dashed border-edge p-5 text-sm text-muted">
                No supplements scheduled for {{ selected === today ? 'today' : 'this day' }}.
            </div>

            <div class="mt-4 flex flex-wrap items-center justify-between gap-2 border-t border-edge pt-3">
                <span class="flex items-center gap-2 text-sm font-bold text-muted">
                    <template v-if="pasted">Pasted plan</template>
                    <template v-else><AppIcon name="repeat" :size="16" /> Your routine</template>
                </span>
                <WeekCopyBar
                    v-model:copied="store.copied"
                    :start="start"
                    :can-copy="calendar.some((item) => item.planned)"
                    :can-paste="editable"
                    :paste="(weeks) => store.paste(start, weeks)"
                    note="Replaces the plan in those weeks. Days that have passed and your routine stay the same.">
                    <button v-if="pasted && editable" type="button" class="btn" :disabled="pending" @click="run(() => store.resetWeek(start))">Use routine</button>
                </WeekCopyBar>
            </div>
        </section>

        <section class="panel min-w-0 p-4 sm:p-6">
            <div class="flex items-center justify-between gap-2">
                <div>
                    <h2 class="text-xl font-extrabold">Your routine</h2>
                    <p class="mt-1 text-sm text-muted">{{ store.routine.length }} active {{ store.routine.length === 1 ? 'supplement' : 'supplements' }}</p>
                </div>
                <span class="grid size-10 shrink-0 place-items-center rounded-lg border border-lime-edge bg-lime-dim text-lime"><AppIcon name="repeat" :size="19" /></span>
            </div>
            <ul v-if="store.routine.length" class="mt-4 divide-y divide-edge border-t border-edge">
                <li v-for="item in store.routine" :key="item.id" class="flex min-h-[66px] items-center gap-1.5 py-2">
                    <div class="min-w-0 flex-1 break-words">
                        <p class="text-sm font-extrabold">{{ item.name }}</p>
                        <p class="mt-0.5 text-sm text-muted">{{ describeDays(item.days) }} · {{ item.time }}</p>
                    </div>
                    <button type="button" :aria-label="`Edit ${item.name}`" class="btn-icon" @click="open('edit', item)"><AppIcon name="pencil" :size="16" /></button>
                    <button type="button" :aria-label="`Remove ${item.name}`" class="btn-icon hover:bg-danger-soft hover:text-danger" @click="open('remove', item)"><AppIcon name="trash" :size="17" /></button>
                </li>
            </ul>
            <p v-else class="mt-4 border-t border-edge pt-4 text-sm text-muted">Add a supplement and pick the days it should appear.</p>
        </section>
    </div>

    <ModalShell v-if="dialog === 'add' || dialog === 'edit'" :title="dialog === 'add' ? 'Add supplement' : 'Edit supplement'" :error="error" @close="dialog = null">
        <p v-if="dialog === 'edit'" class="mb-4 text-sm text-muted">Changes apply from today. Later weeks with a pasted plan keep that plan.</p>
        <SupplementEditor :supplement="editing" :pending="pending" @save="save" />
    </ModalShell>

    <ModalShell v-if="dialog === 'remove'" title="Remove supplement?" :error="error" @close="dialog = null">
        <p class="mb-4 break-words text-sm text-muted">
            <strong class="text-ink">{{ editing.name }}</strong> will stop appearing on upcoming checklists. Your past checkoffs are kept.
        </p>
        <div class="flex flex-wrap justify-end gap-2">
            <button type="button" class="btn" @click="dialog = null">Cancel</button>
            <button type="button" class="btn-primary" :disabled="pending" @click="run(() => store.remove(editing.id))">{{ pending ? 'Removing…' : 'Remove supplement' }}</button>
        </div>
    </ModalShell>
</template>

<script setup>
    import { computed, ref } from 'vue'
    import AppIcon from '@/components/AppIcon.vue'
    import CheckButton from '@/components/CheckButton.vue'
    import DateNav from '@/components/DateNav.vue'
    import ModalShell from '@/components/ModalShell.vue'
    import PageHeading from '@/components/PageHeading.vue'
    import StatusBadge from '@/components/StatusBadge.vue'
    import SupplementEditor from '@/components/SupplementEditor.vue'
    import WeekCopyBar from '@/components/WeekCopyBar.vue'
    import { format, monday, shift, today, weekdays, weekRange } from '@/lib/dates'
    import { describeDays, useSupplementsStore } from '@/stores/supplements'

    const store = useSupplementsStore()

    // null follows today
    const day = ref(null)
    const selected = computed(() => day.value ?? today.value)
    const start = computed(() => monday(selected.value))

    const editable = computed(() => start.value >= monday(today.value))
    const pasted = computed(() => store.isPasted(shift(start.value, 6)))

    // null | add | edit | remove
    const dialog = ref(null)
    const editing = ref(undefined)
    const pending = ref(false)
    const error = ref('')

    const entries = computed(() => store.checklist(selected.value))
    const takenCount = computed(() => entries.value.filter((entry) => entry.taken).length)
    const percent = computed(() => (entries.value.length ? (100 * takenCount.value) / entries.value.length : 0))

    const calendar = computed(() => weekdays.map((weekday, index) => {
        const date = shift(start.value, index)
        const checklist = store.checklist(date)
        return {
            weekday,
            date,
            planned: checklist.length > 0,
            allTaken: checklist.length > 0 && checklist.every((entry) => entry.taken),
        }
    }))

    function select(date) {
        day.value = date === today.value ? null : date
    }

    function open(name, supplement) {
        error.value = ''
        editing.value = supplement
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

    const save = (schedule) => run(() => store.save(editing.value?.id, schedule))
</script>
