import { defineStore } from 'pinia'
import { ref } from 'vue'
import { api } from '@/lib/api'

export const metrics = [
    { key: 'weight', label: 'Body weight', unit: 'kg', icon: 'scale' },
    { key: 'arm', label: 'Upper arm', unit: 'cm', icon: 'activity' },
    { key: 'thigh', label: 'Thigh', unit: 'cm', icon: 'ruler' },
    { key: 'forearm', label: 'Forearm', unit: 'cm', icon: 'ruler' },
    { key: 'chest', label: 'Chest', unit: 'cm', icon: 'ruler' },
    { key: 'waist', label: 'Waist', unit: 'cm', icon: 'ruler' },
    { key: 'calf', label: 'Calf', unit: 'cm', icon: 'ruler' },
]

export const useMeasurementsStore = defineStore('measurements', () => {
    // { id, metric, date, value }
    const items = ref([])

    async function load() {
        items.value = []
        items.value = await api('/api/measurements')
    }

    // Oldest first
    const history = (metric) => items.value
        .filter((item) => item.metric === metric)
        .sort((a, b) => a.date.localeCompare(b.date))

    const latest = (metric) => history(metric).at(-1)

    async function save(measurement) {
        const saved = await api('/api/measurements', { method: 'PUT', body: measurement })
        items.value = [...items.value.filter((item) => item.id !== saved.id), saved]
    }

    return { items, load, history, latest, save }
})
