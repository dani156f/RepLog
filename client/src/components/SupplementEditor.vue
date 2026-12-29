<template>
    <form class="space-y-4" @submit.prevent="submit">
        <label class="field-label">
            Supplement name
            <input v-model="form.name" class="field" maxlength="80" placeholder="e.g. Vitamin D" pattern=".*\S.*" autocomplete="off" required />
        </label>

        <div class="grid gap-4 sm:grid-cols-2">
            <label class="field-label">
                <span>Amount <span class="font-medium text-muted">(optional)</span></span>
                <input v-model="form.amount" class="field" maxlength="80" placeholder="Your usual amount" autocomplete="off" />
            </label>
            <label class="field-label">
                <span>Time of day</span>
                <select v-model="form.time" class="field">
                    <option v-for="time in intakeTimes" :key="time">{{ time }}</option>
                </select>
            </label>
        </div>

        <RepeatToggle v-model="repeat" :description="repeat ? 'Show on the selected weekdays.' : 'Show on today’s checklist only.'" />

        <fieldset v-if="repeat" class="min-w-0">
            <legend class="mb-2 text-sm font-bold">Weekdays</legend>
            <div class="flex flex-wrap gap-1.5">
                <button
                    v-for="(day, index) in weekdays"
                    :key="day"
                    type="button"
                    :aria-label="day"
                    :aria-pressed="Boolean(days & (1 << index))"
                    class="btn px-2 aria-pressed:border-[#596a31] aria-pressed:bg-lime-dim aria-pressed:text-lime"
                    @click="days ^= 1 << index">
                    {{ day.slice(0, 3) }}
                </button>
            </div>
            <p v-if="!days" class="mt-2 text-sm text-muted">Choose at least one weekday.</p>
        </fieldset>

        <button type="submit" class="btn-primary w-full" :disabled="pending || (repeat && !days)">
            {{ pending ? 'Saving…' : supplement ? 'Save changes' : 'Add supplement' }}
        </button>
    </form>
</template>

<script setup>
    import { reactive, ref } from 'vue'
    import RepeatToggle from '@/components/RepeatToggle.vue'
    import { weekdays } from '@/lib/dates'
    import { everyDay, intakeTimes } from '@/stores/supplements'

    const props = defineProps({
        // The supplement to edit, leave out to add a new one
        supplement: { type: Object, default: undefined },
        pending: { type: Boolean, default: false },
    })

    // { name, amount, time, days }
    const emit = defineEmits(['save'])

    const form = reactive({
        name: props.supplement?.name ?? '',
        amount: props.supplement?.amount ?? '',
        time: props.supplement?.time ?? 'Anytime',
    })
    const repeat = ref(props.supplement ? props.supplement.days > 0 : true)
    const days = ref(props.supplement?.days || everyDay)

    function submit() {
        emit('save', { ...form, days: repeat.value ? days.value : 0 })
    }
</script>
