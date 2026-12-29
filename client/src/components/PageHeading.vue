<template>
    <div class="flex flex-wrap items-end justify-between gap-3 py-2">
        <div>
            <p class="eyebrow mb-1">{{ eyebrow }}</p>
            <h1 class="font-display text-5xl leading-none font-extrabold uppercase sm:text-6xl">{{ title }}</h1>
        </div>
        <slot />
    </div>
</template>

<script setup>
    defineProps({
        title: { type: String, required: true },
        eyebrow: { type: String, default: 'Training' },
    })
</script>
