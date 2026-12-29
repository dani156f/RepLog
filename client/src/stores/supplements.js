import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { api } from '@/lib/api'
import { dayIndex, today, weekdays } from '@/lib/dates'

export const intakeTimes = ['Anytime', 'Morning', 'Afternoon', 'Evening']

const checklistOrder = ['Morning', 'Afternoon', 'Evening', 'Anytime']

// Weekdays are stored as one bit each, Monday first. 0 means one time only.
export const everyDay = 127

export function describeDays(days) {
    if (!days) return 'One time'
    if (days === everyDay) return 'Every day'
    return weekdays.filter((_, index) => days & (1 << index)).map((day) => day.slice(0, 3)).join(', ')
}

export const useSupplementsStore = defineStore('supplements', () => {
    // { id, removedOn, schedule: [{ from, name, amount, time, days }] }, with one schedule version per edit
    const items = ref([])

    // Taken supplements: { supplementId, date, name, amount, time }
    const intakes = ref([])

    async function load() {
        items.value = []
        intakes.value = []
        const data = await api('/api/supplements')
        items.value = data.supplements
        intakes.value = data.intakes
    }

    function scheduleOn(item, date) {
        if (item.removedOn && date >= item.removedOn) return undefined
        return item.schedule.findLast((version) => version.from <= date)
    }

    // What to take on a date: { id, name, amount, time, taken }
    function checklist(date) {
        const taken = intakes.value
            .filter((intake) => intake.date === date)
            .map((intake) => ({ id: intake.supplementId, name: intake.name, amount: intake.amount, time: intake.time, taken: true }))

        const planned = items.value
            .filter((item) => !taken.some((entry) => entry.id === item.id))
            .map((item) => ({ id: item.id, schedule: scheduleOn(item, date) }))
            .filter(({ schedule }) => schedule && (schedule.days ? schedule.days & (1 << dayIndex(date)) : schedule.from === date))
            .map(({ id, schedule }) => ({ id, name: schedule.name, amount: schedule.amount, time: schedule.time, taken: false }))

        return [...taken, ...planned].sort((a, b) =>
            checklistOrder.indexOf(a.time) - checklistOrder.indexOf(b.time) || a.name.localeCompare(b.name))
    }

    // Active supplements with their current schedule
    const routine = computed(() => items.value
        .map((item) => ({ id: item.id, ...scheduleOn(item, today.value) }))
        .filter((item) => item.from && (item.days || item.from === today.value)))

    async function save(id, schedule) {
        const saved = await api(id ? `/api/supplements/${id}` : '/api/supplements', { method: id ? 'PUT' : 'POST', body: schedule })
        items.value = id ? items.value.map((item) => (item.id === id ? saved : item)) : [...items.value, saved]
    }

    async function remove(id) {
        const saved = await api(`/api/supplements/${id}`, { method: 'DELETE' })
        items.value = items.value.map((item) => (item.id === id ? saved : item))
    }

    async function check(entry, date, taken) {
        await api(`/api/supplements/${entry.id}/intakes/${date}`, { method: 'PUT', body: { taken } })
        const others = intakes.value.filter((intake) => intake.supplementId !== entry.id || intake.date !== date)
        intakes.value = taken
            ? [...others, { supplementId: entry.id, date, name: entry.name, amount: entry.amount, time: entry.time }]
            : others
    }

    return { items, intakes, load, checklist, routine, save, remove, check }
})
