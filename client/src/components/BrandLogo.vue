<template>
    <span class="flex items-center" :class="small ? 'gap-2' : 'gap-2.5'">
        <span class="grid shrink-0 place-items-center rounded-lg bg-lime text-deep" :class="small ? 'size-8' : 'size-9'">
            <AppIcon name="logo" :size="small ? 20 : 23" />
        </span>
        <span class="font-display leading-none font-extrabold uppercase tracking-[.045em]" :class="small ? 'text-[1.6rem]' : 'text-[1.8rem]'">Rep<span class="text-lime">Log</span></span>
    </span>
</template>

<script setup>
    import AppIcon from '@/components/AppIcon.vue'

    defineProps({
        small: { type: Boolean, default: false },
    })
</script>
