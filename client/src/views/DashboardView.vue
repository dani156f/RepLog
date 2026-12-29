<template>
    <section class="relative isolate flex min-h-[254px] overflow-hidden rounded-2xl border border-edge bg-[#212224] sm:min-h-[267px]">
        <img src="/training-barbell.webp" alt="" class="absolute inset-0 -z-20 size-full object-cover object-[68%_center] sm:object-[center_58%]" />
        <div aria-hidden="true" class="absolute inset-0 -z-10 bg-linear-to-r from-[#111214] from-5% via-[#111214]/89 via-42% to-[#111214]/10 sm:via-[#111214]/65"></div>
        <div class="flex max-w-full flex-col items-start justify-center p-5 sm:px-8 sm:py-7 lg:px-9">
            <p class="eyebrow flex items-center gap-2"><span class="size-2 shrink-0 rounded-full bg-lime"></span> Training dashboard</p>
            <h1 class="mt-2 font-display text-[3.25rem] leading-[.94] font-extrabold uppercase tracking-[-.018em] sm:text-[4.8rem] xl:text-[5.2rem]">Your Training</h1>
            <p class="mt-3 max-w-57 text-sm font-semibold text-[#d3d5d9] sm:max-w-none">Plan workouts, log sessions, and track progress.</p>
            <button type="button" class="btn-primary mt-5" @click="weeklyCard.editCurrentWeek()">
                <AppIcon name="calendar" :size="17" /> {{ week.days.length ? 'Edit weekly plan' : 'Create weekly plan' }}
            </button>
        </div>
    </section>

    <div class="grid grid-cols-3 gap-2 sm:gap-4 xl:gap-5">
        <RouterLink
            v-for="stat in stats"
            :key="stat.title"
            :to="stat.to"
            class="panel group flex min-h-[85px] min-w-0 items-start justify-between gap-1 p-2.5 hover:border-muted sm:min-h-28 sm:gap-2 sm:p-4 xl:p-5">
            <div class="min-w-0">
                <p class="text-sm font-bold text-muted"><span class="sm:hidden">{{ stat.short }}</span><span class="hidden sm:inline">{{ stat.title }}</span></p>
                <p class="mt-1 font-display text-[1.8rem] leading-none font-bold sm:whitespace-nowrap sm:text-[2.5rem]">
                    {{ stat.value }} <span class="whitespace-nowrap font-sans text-sm font-bold text-muted">{{ stat.unit }}</span>
                </p>
                <p class="mt-1.5 hidden text-sm text-muted sm:block">{{ stat.detail }}</p>
            </div>
            <span class="hidden size-10 shrink-0 place-items-center rounded-lg border border-lime-edge bg-lime-dim text-lime group-hover:bg-lime group-hover:text-deep sm:grid">
                <AppIcon :name="stat.icon" :size="19" />
            </span>
        </RouterLink>
    </div>

    <div class="grid min-w-0 items-start gap-4 lg:grid-cols-[minmax(0,1.65fr)_minmax(0,1fr)] xl:grid-cols-[minmax(0,1.75fr)_minmax(0,1fr)] xl:gap-5">
        <WeeklyCard ref="weeklyCard" v-model:start="start" />
        <ProgressCard v-model:metric="metric" />
    </div>

    <div class="grid gap-4 sm:grid-cols-2 xl:gap-5">
        <RouterLink v-for="link in links" :key="link.to" :to="link.to" class="panel flex min-h-16 min-w-0 items-center gap-3 p-4 hover:border-muted">
            <span class="grid size-9 shrink-0 place-items-center rounded-lg bg-lime-dim text-lime"><AppIcon :name="link.icon" :size="19" /></span>
            <span class="min-w-0 flex-1">
                <strong class="block text-sm">{{ link.title }}</strong>
                <span class="block text-sm text-muted">{{ link.detail }}</span>
            </span>
            <AppIcon name="arrow" :size="18" />
        </RouterLink>
    </div>
</template>

<script setup>
    import { computed, ref } from 'vue'
    import AppIcon from '@/components/AppIcon.vue'
    import ProgressCard from '@/components/ProgressCard.vue'
    import WeeklyCard from '@/components/WeeklyCard.vue'
    import { firstOfMonth, format, monday, shiftMonth, shortDate, today } from '@/lib/dates'
    import { useMeasurementsStore } from '@/stores/measurements'
    import { useSupplementsStore } from '@/stores/supplements'
    import { useTrainingStore } from '@/stores/training'

    const training = useTrainingStore()
    const measurements = useMeasurementsStore()
    const supplements = useSupplementsStore()

    const weeklyCard = ref(null)
    const start = ref(null)
    const metric = ref('weight')

    const week = computed(() => training.weekOf(monday(today.value)))

    const stats = computed(() => {
        const month = firstOfMonth(today.value)
        const summary = training.monthSummary(month)
        const weight = measurements.latest('weight')

        return [
            {
                title: 'Workouts this week',
                short: 'This week',
                value: week.value.days.filter((day) => day.done).length,
                unit: `/ ${week.value.days.length}`,
                detail: 'Sessions completed',
                icon: 'checkCircle',
                to: '/plan',
            },
            {
                title: 'Monthly consistency',
                short: 'Consistency',
                value: `${summary.rate}%`,
                unit: '',
                detail: `${summary.complete} completed this month`,
                icon: 'target',
                to: { name: 'recap', query: { month } },
            },
            {
                title: 'Body weight',
                short: 'Weight',
                value: weight?.value ?? '—',
                unit: weight ? 'kg' : '',
                detail: weight ? `Last logged ${shortDate(weight.date)}` : 'No measurements yet',
                icon: 'scale',
                to: '/progress',
            },
        ]
    })

    const links = computed(() => {
        const checklist = supplements.checklist(today.value)
        const lastMonth = shiftMonth(today.value, -1)
        const recap = training.monthSummary(lastMonth)

        return [
            {
                title: 'Today’s supplements',
                detail: checklist.length ? `${checklist.filter((entry) => entry.taken).length} of ${checklist.length} taken` : 'No supplements scheduled',
                icon: 'pill',
                to: '/supplements',
            },
            {
                title: `${format(lastMonth, { month: 'long' })} recap`,
                detail: `${recap.complete} completed · ${recap.missed} missed`,
                icon: 'chart',
                to: '/recap',
            },
        ]
    })
</script>
