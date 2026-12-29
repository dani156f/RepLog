import { ref } from 'vue'

// Dates are handled as "2026-01-05" keys, which sort and compare as plain strings

export const weekdays = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday']

const parse = (key) => new Date(`${key}T12:00:00Z`)
const toKey = (date) => date.toISOString().slice(0, 10)

function todayKey() {
    const now = new Date()
    return `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`
}

// Stays correct when the app is left open past midnight
export const today = ref(todayKey())
const refreshToday = () => { today.value = todayKey() }
window.setInterval(refreshToday, 30_000)
window.addEventListener('focus', refreshToday)

export function shift(key, days) {
    const date = parse(key)
    date.setUTCDate(date.getUTCDate() + days)
    return toKey(date)
}

// Monday = 0 ... Sunday = 6
export const dayIndex = (key) => (parse(key).getUTCDay() + 6) % 7

export const monday = (key) => shift(key, -dayIndex(key))

export const firstOfMonth = (key) => `${key.slice(0, 7)}-01`

export function shiftMonth(key, months) {
    const date = parse(firstOfMonth(key))
    date.setUTCMonth(date.getUTCMonth() + months)
    return toKey(date)
}

export const daysBetween = (from, to) => (parse(to) - parse(from)) / 86_400_000

export const isDate = (key) =>
    typeof key === 'string' && /^2\d{3}-\d{2}-\d{2}$/.test(key) && !Number.isNaN(parse(key).getTime()) && toKey(parse(key)) === key

export const format = (key, options) =>
    new Intl.DateTimeFormat('en-US', { ...options, timeZone: 'UTC' }).format(parse(key))

export const shortDate = (key) => format(key, { month: 'short', day: 'numeric' })

export function weekRange(start) {
    const end = shift(start, 6)
    const sameMonth = start.slice(0, 7) === end.slice(0, 7)
    return `${shortDate(start)} – ${sameMonth ? format(end, { day: 'numeric' }) : shortDate(end)}`
}
