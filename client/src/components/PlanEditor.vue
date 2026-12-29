<template>
    <form class="space-y-4" @submit.prevent="submit">
        <p class="text-sm text-muted">{{ weekRange(week.start) }} · Leave the name blank for a rest day.</p>

        <div class="space-y-2">
            <div v-for="item in days" :key="item.day" class="grid grid-cols-[5.15rem_minmax(0,1fr)_44px] items-center gap-2">
                <label :for="`workout-${item.day}`" class="text-sm font-bold">{{ weekdays[item.day] }}</label>
                <input :id="`workout-${item.day}`" v-model="item.name" class="field" maxlength="80" placeholder="Rest day" autocomplete="off" />
                <button
                    type="button"
                    class="btn"
                    :aria-label="`${weekdays[item.day]} exercises and notes`"
                    :aria-expanded="expanded === item.day"
                    @click="expanded = expanded === item.day ? null : item.day">
                    <AppIcon name="pencil" :size="15" />
                </button>
                <textarea
                    v-if="expanded === item.day"
                    v-model="item.notes"
                    class="field col-span-full sm:col-start-2"
                    rows="3"
                    maxlength="1500"
                    :aria-label="`${weekdays[item.day]} notes`"
                    placeholder="Exercises, sets, reps, or notes"></textarea>
            </div>
        </div>

        <RepeatToggle
            v-model="repeat"
            :description="repeat ? 'Use this plan for future weeks.' : week.repeating ? 'Stop repeating after this week.' : 'Only save this week.'" />

        <button type="submit" class="btn-primary w-full" :disabled="pending">{{ pending ? 'Saving…' : 'Save plan' }}</button>
    </form>
</template>

<script setup>
    import { ref } from 'vue'
    import AppIcon from '@/components/AppIcon.vue'
    import RepeatToggle from '@/components/RepeatToggle.vue'
    import { weekdays, weekRange } from '@/lib/dates'

    const props = defineProps({
        week: { type: Object, required: true },
        pending: { type: Boolean, default: false },
    })

    // { repeat, days: [{ day, name, notes }] }
    const emit = defineEmits(['save'])

    const repeat = ref(props.week.repeating)
    const expanded = ref(null)

    // One row per weekday, rest days have an empty name
    const days = ref(weekdays.map((_, day) => {
        const workout = props.week.days.find((item) => item.day === day)
        return { day, name: workout?.name ?? '', notes: workout?.notes ?? '' }
    }))

    function submit() {
        emit('save', { repeat: repeat.value, days: days.value.filter((item) => item.name.trim()) })
    }
</script>
