<template>
    <div class="flex min-w-0 items-center gap-1.5 sm:gap-2">
        <button type="button" :aria-label="`Previous ${unit}`" class="btn px-0" @click="emit('move', -1)"><AppIcon name="left" :size="17" /></button>
        <span class="px-0.5 text-center text-sm font-extrabold sm:min-w-24">{{ title }}</span>
        <button type="button" :aria-label="`Next ${unit}`" class="btn px-0" :disabled="nextDisabled" @click="emit('move', 1)"><AppIcon name="right" :size="17" /></button>
    </div>
</template>

<script setup>
    import AppIcon from '@/components/AppIcon.vue'

    defineProps({
        title: { type: String, required: true },
        unit: { type: String, required: true },
        nextDisabled: { type: Boolean, default: false },
    })

    // -1 for previous, 1 for next
    const emit = defineEmits(['move'])
</script>
