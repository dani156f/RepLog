<template>
    <dialog
        ref="dialog"
        :aria-labelledby="titleId"
        class="fixed inset-0 m-auto max-h-[calc(100dvh-2rem)] w-[calc(100%-2rem)] max-w-[550px] overflow-auto rounded-2xl border border-edge bg-panel p-5 text-ink shadow-2xl backdrop:bg-black/75 sm:p-7"
        @cancel.prevent="emit('close')">
        <div class="mb-5 flex items-center justify-between gap-3">
            <h2 :id="titleId" class="min-w-0 break-words text-xl font-extrabold">{{ title }}</h2>
            <button type="button" aria-label="Close dialog" class="btn" @click="emit('close')"><AppIcon name="x" :size="18" /></button>
        </div>
        <p v-if="error" role="alert" class="alert mb-4">{{ error }}</p>
        <slot />
    </dialog>
</template>

<script setup>
    import { onBeforeUnmount, onMounted, ref, useId } from 'vue'
    import AppIcon from '@/components/AppIcon.vue'

    defineProps({
        title: { type: String, required: true },
        error: { type: String, default: '' },
    })

    const emit = defineEmits(['close'])

    const titleId = useId()
    const dialog = ref(null)

    // Closing the dialog also moves focus back to the button that opened it
    onMounted(() => dialog.value.showModal())
    onBeforeUnmount(() => dialog.value.close())
</script>
