<template>
    <PageHeading title="Monthly Recap" />

    <section class="panel p-4 sm:p-6">
        <div class="mb-5 flex flex-wrap items-center justify-between gap-3">
            <h2 class="text-xl font-extrabold">Training summary</h2>
            <DateNav :title="format(month, { month: 'short', year: 'numeric' })" unit="month" :next-disabled="month >= currentMonth" @move="move" />
        </div>

        <div class="grid gap-3 sm:grid-cols-3">
            <div v-for="stat in stats" :key="stat.label" class="rounded-xl border border-edge bg-deep p-4">
                <div class="mb-2 flex items-center gap-2 text-sm font-bold text-muted"><AppIcon :name="stat.icon" :size="17" />{{ stat.label }}</div>
                <p class="font-display text-4xl font-bold text-lime">{{ stat.value }}</p>
            </div>
        </div>

        <h3 class="mt-6 mb-2 font-extrabold">Workouts · {{ summary.planned }} planned</h3>
        <div v-if="summary.sessions.length" class="divide-y divide-edge">
            <RouterLink
                v-for="session in summary.sessions"
                :key="session.date"
                :to="{ name: 'plan', query: { week: session.start } }"
                class="flex min-h-12 w-full items-center gap-3 text-sm hover:text-lime">
                <span class="w-16 shrink-0 text-muted">{{ shortDate(session.date) }}</span>
                <strong class="min-w-0 flex-1 break-words">{{ session.name }}</strong>
                <span class="shrink-0" :class="session.done ? 'text-lime' : 'text-muted'">{{ session.done ? 'Done' : session.date < today ? 'Missed' : 'Planned' }}</span>
                <AppIcon name="right" :size="14" />
            </RouterLink>
        </div>
        <p v-else class="py-3 text-sm text-muted">No workouts recorded for this month.</p>
    </section>
</template>

<script setup>
    import { computed } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import AppIcon from '@/components/AppIcon.vue'
    import DateNav from '@/components/DateNav.vue'
    import PageHeading from '@/components/PageHeading.vue'
    import { firstOfMonth, format, isDate, shiftMonth, shortDate, today } from '@/lib/dates'
    import { useTrainingStore } from '@/stores/training'

    const route = useRoute()
    const router = useRouter()
    const store = useTrainingStore()

    const currentMonth = computed(() => firstOfMonth(today.value))

    // Shows last month unless the address says otherwise: /recap?month=2026-01-01
    const month = computed(() => {
        const requested = isDate(route.query.month) ? firstOfMonth(route.query.month) : null
        return requested && requested <= currentMonth.value ? requested : shiftMonth(today.value, -1)
    })

    const summary = computed(() => store.monthSummary(month.value))

    const stats = computed(() => [
        { label: 'Completed', value: summary.value.complete, icon: 'checkCircle' },
        { label: 'Missed', value: summary.value.missed, icon: 'time' },
        { label: 'Completion rate', value: `${summary.value.rate}%`, icon: 'target' },
    ])

    const move = (direction) => router.replace({ query: { month: shiftMonth(month.value, direction) } })
</script>
