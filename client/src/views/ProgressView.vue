<template>
    <PageHeading title="Progress" />
    <ProgressCard v-model:metric="metric" full />
</template>

<script setup>
    import { ref } from 'vue'
    import { useRoute } from 'vue-router'
    import PageHeading from '@/components/PageHeading.vue'
    import ProgressCard from '@/components/ProgressCard.vue'
    import { metrics } from '@/stores/measurements'

    const route = useRoute()

    // The overview links here with the metric it was showing: /progress?metric=arm
    const metric = ref(metrics.find((item) => item.key === route.query.metric)?.key ?? 'weight')
</script>
