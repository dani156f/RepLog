import { defineStore } from 'pinia'
import { ref } from 'vue'
import { api } from '@/lib/api'
import { shift, shiftMonth, monday, today } from '@/lib/dates'

export const useTrainingStore = defineStore('training', () => {
    // Stored weeks: { start, repeat: 'inherit' | 'repeat' | 'stop', days: [{ day, name, notes, done }] }
    const weeks = ref([])

    async function load() {
        weeks.value = []
        weeks.value = await api('/api/training/weeks')
    }

    // The plan for any week, filled in from the latest repeating week when it isn't stored itself
    function weekOf(start) {
        const stored = weeks.value.find((week) => week.start === start)
        const rule = weeks.value
            .filter((week) => week.start <= start && week.repeat !== 'inherit')
            .sort((a, b) => b.start.localeCompare(a.start))[0]
        const repeating = rule?.repeat === 'repeat'

        return {
            start,
            repeating,
            days: stored?.days ?? (repeating ? rule.days.map((day) => ({ ...day, done: false })) : []),
        }
    }

    function monthSummary(month) {
        const end = shiftMonth(month, 1)
        const sessions = []

        for (let start = monday(month); start < end; start = shift(start, 7)) {
            for (const day of weekOf(start).days) {
                const date = shift(start, day.day)
                if (date >= month && date < end) {
                    sessions.push({ ...day, date, start })
                }
            }
        }

        const complete = sessions.filter((day) => day.done).length
        const missed = sessions.filter((day) => !day.done && day.date < today.value).length

        return {
            sessions: sessions.sort((a, b) => a.date.localeCompare(b.date)),
            planned: sessions.length,
            complete,
            missed,
            rate: complete + missed ? Math.round((100 * complete) / (complete + missed)) : 0,
        }
    }

    function store(week) {
        weeks.value = [...weeks.value.filter((item) => item.start !== week.start), week]
    }

    async function savePlan(start, plan) {
        store(await api(`/api/training/weeks/${start}`, { method: 'PUT', body: plan }))
    }

    async function check(start, day, done) {
        store(await api(`/api/training/weeks/${start}/days/${day}`, { method: 'PATCH', body: { done } }))
    }

    return { weeks, load, weekOf, monthSummary, savePlan, check }
})
