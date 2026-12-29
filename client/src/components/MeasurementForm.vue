<template>
    <form class="space-y-4" @submit.prevent="emit('save', { ...form })">
        <label class="field-label">
            Measurement
            <select v-model="form.metric" class="field">
                <option v-for="item in metrics" :key="item.key" :value="item.key">{{ item.label }} ({{ item.unit }})</option>
            </select>
        </label>
        <label class="field-label">
            Value ({{ metrics.find((item) => item.key === form.metric).unit }})
            <input v-model.number="form.value" class="field" type="number" min=".1" max="999" step=".01" placeholder="0.0" required />
        </label>
        <label class="field-label">
            Date
            <input v-model="form.date" class="field" type="date" min="2000-01-01" :max="today" required />
        </label>
        <button type="submit" class="btn-primary w-full" :disabled="pending">{{ pending ? 'Saving…' : 'Save measurement' }}</button>
    </form>
</template>

<script setup>
    import { reactive } from 'vue'
    import { today } from '@/lib/dates'
    import { metrics } from '@/stores/measurements'

    const props = defineProps({
        metric: { type: String, required: true },
        pending: { type: Boolean, default: false },
    })

    // { metric, value, date }
    const emit = defineEmits(['save'])

    const form = reactive({ metric: props.metric, value: '', date: today.value })
</script>
