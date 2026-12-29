<template>
    <PageHeading title="Weekly Plan">
        <button type="button" class="btn" @click="start = null">This week</button>
    </PageHeading>

    <WeeklyCard v-model:start="start" />

    <div class="panel p-4">
        <div class="mb-2 flex justify-between gap-2 text-sm font-bold">
            <span>Current week completion</span>
            <span class="text-lime">{{ rate }}%</span>
        </div>
        <div role="progressbar" aria-label="Current week completion" aria-valuemin="0" aria-valuemax="100" :aria-valuenow="rate" class="h-2 overflow-hidden rounded-full bg-raised">
            <div class="h-full rounded-full bg-lime transition-[width]" :style="{ width: `${rate}%` }"></div>
        </div>
    </div>
</template>

<script setup>
    import { computed } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import PageHeading from '@/components/PageHeading.vue'
    import WeeklyCard from '@/components/WeeklyCard.vue'
    import { isDate, monday, today } from '@/lib/dates'
    import { useTrainingStore } from '@/stores/training'

    const route = useRoute()
    const router = useRouter()
    const store = useTrainingStore()

    // The shown week is in the address (/plan?week=2026-01-05), so the recap can link to it
    const start = computed({
        get: () => (isDate(route.query.week) ? monday(route.query.week) : null),
        set: (week) => router.replace({ query: week ? { week } : {} }),
    })

    const rate = computed(() => {
        const { days } = store.weekOf(monday(today.value))
        return days.length ? Math.round((100 * days.filter((day) => day.done).length) / days.length) : 0
    })
</script>
