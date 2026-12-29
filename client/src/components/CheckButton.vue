<template>
    <button type="button" class="btn-icon" :aria-pressed="checked">
        <span class="grid size-5 place-items-center rounded border" :class="checked ? 'border-lime bg-lime text-deep' : 'border-control'">
            <AppIcon v-if="checked" name="check" :size="15" />
        </span>
    </button>
</template>

<script setup>
    import AppIcon from '@/components/AppIcon.vue'

    defineProps({
        checked: { type: Boolean, required: true },
    })
</script>
