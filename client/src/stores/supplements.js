import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { api } from '@/lib/api'
import { dayIndex, monday, today, weekdays } from '@/lib/dates'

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

    const weeks = ref([])

    const copied = ref(null)

    // Taken supplements: { supplementId, date, name, amount, time }
    const intakes = ref([])

    async function load() {
        items.value = []
        weeks.value = []
        intakes.value = []
        copied.value = null
        show(await api('/api/supplements'))
    }

    function show(data) {
        items.value = data.supplements
        weeks.value = data.weeks
        intakes.value = data.intakes
    }

    function scheduleOn(item, date) {
        if (item.removedOn && date >= item.removedOn) return undefined
        return item.schedule.findLast((version) => version.from <= date)
    }

    function weekPlan(date) {
        return weeks.value
            .filter((week) => week.start === monday(date) && week.from <= date)
            .sort((a, b) => b.from.localeCompare(a.from))[0]
    }

    const isPasted = (date) => Boolean(weekPlan(date)?.items.length)

    function plannedOn(item, date) {
        if (item.removedOn && date >= item.removedOn) return undefined

        const weekday = 1 << dayIndex(date)
        const pasted = weekPlan(date)?.items.find((entry) => entry.supplementId === item.id)
        if (pasted) return pasted.days & weekday ? pasted : undefined

        const schedule = scheduleOn(item, date)
        return schedule && (schedule.days ? schedule.days & weekday : schedule.from === date) ? schedule : undefined
    }

    // What to take on a date: { id, name, amount, time, taken }
    function checklist(date) {
        const taken = intakes.value
            .filter((intake) => intake.date === date)
            .map((intake) => ({ id: intake.supplementId, name: intake.name, amount: intake.amount, time: intake.time, taken: true }))

        const planned = items.value
            .filter((item) => !taken.some((entry) => entry.id === item.id))
            .map((item) => ({ id: item.id, schedule: plannedOn(item, date) }))
            .filter(({ schedule }) => schedule)
            .map(({ id, schedule }) => ({ id, name: schedule.name, amount: schedule.amount, time: schedule.time, taken: false }))

        return [...taken, ...planned].sort((a, b) =>
            checklistOrder.indexOf(a.time) - checklistOrder.indexOf(b.time) || a.name.localeCompare(b.name))
    }

    // Active supplements with their current schedule
    const routine = computed(() => items.value
        .map((item) => ({ id: item.id, ...scheduleOn(item, today.value) }))
        .filter((item) => item.from && (item.days || item.from === today.value)))

    async function save(id, schedule) {
        await api(id ? `/api/supplements/${id}` : '/api/supplements', { method: id ? 'PUT' : 'POST', body: schedule })
        show(await api('/api/supplements'))
    }

    async function paste(to, count) {
        show(await api('/api/supplements/weeks/copy', { method: 'POST', body: { from: copied.value, to, weeks: count } }))
    }

    async function resetWeek(start) {
        show(await api(`/api/supplements/weeks/${start}`, { method: 'DELETE' }))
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

    return { items, weeks, copied, intakes, load, isPasted, checklist, routine, save, paste, resetWeek, remove, check }
})
