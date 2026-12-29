<template>
    <label class="flex min-h-14 cursor-pointer items-center gap-3 rounded-xl border border-edge bg-deep p-3">
        <AppIcon name="repeat" :size="18" />
        <span class="min-w-0 flex-1 text-sm font-bold">
            Repeat every week
            <span class="mt-0.5 block font-medium text-muted">{{ description }}</span>
        </span>
        <input v-model="repeat" type="checkbox" class="size-5 accent-lime" />
    </label>
</template>

<script setup>
    import AppIcon from '@/components/AppIcon.vue'

    defineProps({
        description: { type: String, required: true },
    })

    const repeat = defineModel({ type: Boolean, required: true })
</script>
