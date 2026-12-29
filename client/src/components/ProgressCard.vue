<template>
    <section class="panel min-w-0 p-4 sm:p-5 lg:p-6">
        <div class="mb-4 flex items-center justify-between gap-2">
            <h2 class="text-lg font-extrabold sm:text-xl">{{ full ? 'Measurement trends' : 'Body Progress' }}</h2>
            <button type="button" class="btn" @click="openForm">
                <AppIcon name="plus" :size="16" /> <span>Log<span :class="{ 'sr-only': !full }"> measurement</span></span>
            </button>
        </div>

        <label v-if="full" class="field-label mb-4">
            Metric
            <select v-model="metric" class="field sm:max-w-56">
                <option v-for="item in metrics" :key="item.key" :value="item.key">{{ item.label }}</option>
            </select>
        </label>

        <div :class="{ 'grid gap-6 lg:grid-cols-2': full }">
            <div class="min-w-0">
                <div class="rounded-xl border border-edge bg-deep p-4">
                    <TrendChart :items="history.slice(-12)" :label="active.label" :unit="active.unit" />
                </div>

                <div v-if="!full" class="mt-3">
                    <button
                        v-for="item in shortcuts"
                        :key="item.key"
                        type="button"
                        :aria-pressed="metric === item.key"
                        class="flex min-h-12 w-full items-center gap-2.5 border-b border-edge text-left text-sm font-bold hover:text-lime aria-pressed:text-lime"
                        @click="metric = metric === item.key ? 'weight' : item.key">
                        <AppIcon :name="item.icon" :size="16" class="text-muted" />
                        {{ item.label }}
                        <span class="ml-auto whitespace-nowrap text-ink">{{ store.latest(item.key) ? `${store.latest(item.key).value} ${item.unit}` : '—' }}</span>
                    </button>
                    <RouterLink :to="{ name: 'progress', query: { metric } }" class="mt-2 flex min-h-11 w-full items-center justify-between text-sm font-extrabold text-lime hover:underline">
                        View all progress <AppIcon name="arrow" :size="17" />
                    </RouterLink>
                </div>
            </div>

            <div v-if="full" class="min-w-0">
                <h3 class="mb-2 font-extrabold">Measurement history</h3>
                <ul v-if="history.length" class="divide-y divide-edge">
                    <li v-for="item in [...history].reverse()" :key="item.id" class="flex justify-between gap-2 py-3 text-sm">
                        <span class="text-muted">{{ format(item.date, { month: 'short', day: 'numeric', year: 'numeric' }) }}</span>
                        <strong>{{ item.value }} {{ active.unit }}</strong>
                    </li>
                </ul>
                <p v-else class="py-3 text-sm text-muted">No entries yet.</p>
            </div>
        </div>

        <ModalShell v-if="formOpen" title="Log a measurement" :error="error" @close="formOpen = false">
            <MeasurementForm :metric="metric" :pending="pending" @save="save" />
        </ModalShell>
    </section>
</template>

<script setup>
    import { computed, ref } from 'vue'
    import AppIcon from '@/components/AppIcon.vue'
    import MeasurementForm from '@/components/MeasurementForm.vue'
    import ModalShell from '@/components/ModalShell.vue'
    import TrendChart from '@/components/TrendChart.vue'
    import { format } from '@/lib/dates'
    import { metrics, useMeasurementsStore } from '@/stores/measurements'

    defineProps({
        // Adds the metric picker and the full history
        full: { type: Boolean, default: false },
    })

    const store = useMeasurementsStore()
    const metric = defineModel('metric', { type: String, default: 'weight' })

    const formOpen = ref(false)
    const pending = ref(false)
    const error = ref('')

    const active = computed(() => metrics.find((item) => item.key === metric.value))
    const history = computed(() => store.history(metric.value))

    // Body weight is already in the chart, so it's only listed when another metric is shown
    const shortcuts = computed(() => metrics.slice(metric.value === 'weight' ? 1 : 0, 4))

    function openForm() {
        error.value = ''
        formOpen.value = true
    }

    async function save(measurement) {
        pending.value = true
        error.value = ''
        try {
            await store.save(measurement)
            metric.value = measurement.metric
            formOpen.value = false
        } catch (problem) {
            error.value = problem.message
        } finally {
            pending.value = false
        }
    }
</script>
