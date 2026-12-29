<template>
    <div v-if="!items.length" class="flex min-h-36 items-center justify-center rounded-xl border border-dashed border-edge px-4 text-center text-sm text-muted">
        Log a measurement to see your trend.
    </div>
    <div v-else>
        <div class="mb-2 flex flex-wrap items-end justify-between gap-2">
            <div>
                <p class="text-sm font-bold text-muted">{{ label }}</p>
                <p class="font-display text-[2.65rem] leading-none font-bold">{{ last.value }} <span class="font-sans text-sm font-bold text-muted">{{ unit }}</span></p>
            </div>
            <span v-if="items.length > 1" class="rounded-md bg-lime-dim px-2.5 py-1.5 text-xs font-extrabold text-lime">{{ change > 0 ? '+' : '' }}{{ change }} {{ unit }}</span>
        </div>

        <svg class="h-auto w-full" role="img" :aria-label="`${label}: first ${first.value} ${unit}, latest ${last.value} ${unit}`" viewBox="0 0 320 101">
            <defs>
                <linearGradient id="trend-chart-fill" x2="0" y2="1">
                    <stop stop-color="var(--color-lime)" stop-opacity=".22" />
                    <stop offset="1" stop-color="var(--color-lime)" stop-opacity="0" />
                </linearGradient>
            </defs>
            <line v-for="y in [19, 51, 83]" :key="y" x1="0" x2="320" :y1="y" :y2="y" stroke="#33353a" stroke-dasharray="4 4" />
            <template v-if="points.length > 1">
                <polygon :points="`${points[0][0]},96 ${line} ${end[0]},96`" fill="url(#trend-chart-fill)" />
                <polyline :points="line" fill="none" stroke="var(--color-lime)" stroke-width="2.5" stroke-linejoin="round" stroke-linecap="round" vector-effect="non-scaling-stroke" />
            </template>
            <circle :cx="end[0]" :cy="end[1]" r="4.5" fill="var(--color-lime)" stroke="var(--color-panel)" stroke-width="2" />
        </svg>

        <div class="flex justify-between gap-2 text-xs font-bold text-muted">
            <span>{{ shortDate(first.date) }}</span>
            <span v-if="items.length > 1">{{ shortDate(last.date) }}</span>
        </div>
    </div>
</template>

<script setup>
    import { computed } from 'vue'
    import { daysBetween, shortDate } from '@/lib/dates'

    const props = defineProps({
        // { date, value }, oldest first
        items: { type: Array, required: true },
        label: { type: String, required: true },
        unit: { type: String, required: true },
    })

    const first = computed(() => props.items[0])
    const last = computed(() => props.items.at(-1))
    const change = computed(() => Number((last.value.value - first.value.value).toFixed(2)))

    // Spread by date across the width, and from lowest to highest value across the height
    const points = computed(() => {
        const values = props.items.map((item) => item.value)
        const low = Math.min(...values)
        const high = Math.max(...values)
        const totalDays = Math.max(1, daysBetween(first.value.date, last.value.date))

        return props.items.map((item) => [
            props.items.length === 1 ? 160 : 8 + (304 * daysBetween(first.value.date, item.date)) / totalDays,
            83 - (high === low ? 32 : (64 * (item.value - low)) / (high - low)),
        ])
    })

    const line = computed(() => points.value.map((point) => point.join(',')).join(' '))
    const end = computed(() => points.value.at(-1))
</script>
