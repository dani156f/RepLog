<template>
    <span class="shrink-0 rounded-md px-2 py-1 text-xs font-extrabold" :class="colors[status] ?? 'bg-raised text-muted'">{{ status }}</span>
</template>

<script setup>
    const colors = {
        Done: 'bg-lime-dim text-lime',
        Taken: 'bg-lime-dim text-lime',
        Missed: 'bg-danger-soft text-danger',
    }

    defineProps({
        status: { type: String, required: true },
    })
</script>
