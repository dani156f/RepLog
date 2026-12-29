<template>
    <svg
        aria-hidden="true"
        :width="size"
        :height="size"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        stroke-width="1.65"
        stroke-linecap="round"
        stroke-linejoin="round"
        class="shrink-0"
        v-html="icons[name]"></svg>
</template>

<script>
    // The icon set from the RepLog design. Icons it doesn't have come from lucide-vue-next.
    const icons = {
        logo: '<path d="M4 10a2 2 0 0 1 2-2h2v8H6a2 2 0 0 1-2-2zM16 8h2a2 2 0 0 1 2 2v4a2 2 0 0 1-2 2h-2zM8 12h8M2 12h2m16 0h2"/><path d="M8 7v10m8-10v10"/>',
        overview: '<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',
        calendar: '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M16 3v4M8 3v4M3 10h18m-13 5h2m4 0h2"/>',
        trend: '<path d="m3 17 6-6 4 4 7-8m-5 0h5v5"/>',
        chart: '<path d="M3 3v17h18M8 15v-3m5 3V8m5 7V5"/>',
        check: '<path d="m5 12 4 4L19 6"/>',
        checkCircle: '<circle cx="12" cy="12" r="9"/><path d="m8 12 3 3 5-6"/>',
        target: '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="5"/><circle cx="12" cy="12" r="1"/>',
        scale: '<rect x="4" y="4" width="16" height="16" rx="3"/><path d="M8 10a4 4 0 0 1 8 0m-4 0 2-2"/>',
        ruler: '<path d="m4 15 11-11 5 5L9 20zm7-7 2 2m-5 1 2 2m4-8 2 2"/>',
        activity: '<path d="M3 12h4l3-7 4 14 3-7h4"/>',
        plus: '<path d="M12 5v14M5 12h14"/>',
        right: '<path d="m9 6 6 6-6 6"/>',
        left: '<path d="m15 6-6 6 6 6"/>',
        arrow: '<path d="M4 12h15m-6-6 6 6-6 6"/>',
        pencil: '<path d="m14 6 4 4M4 20l4-1 12-12-4-4L4 15z"/>',
        repeat: '<path d="m17 2 4 4-4 4m4-4H7a4 4 0 0 0-4 4m4 12-4-4 4-4m-4 4h14a4 4 0 0 0 4-4"/>',
        user: '<circle cx="12" cy="8" r="3"/><path d="M5 20v-2a4 4 0 0 1 4-4h6a4 4 0 0 1 4 4v2"/>',
        x: '<path d="m6 6 12 12M18 6 6 18"/>',
        minus: '<path d="M6 12h12"/>',
        time: '<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',
        pill: '<path d="m5.3 11.7 6.4-6.4a4.95 4.95 0 0 1 7 7l-6.4 6.4a4.95 4.95 0 0 1-7-7Z"/><path d="m8.5 8.5 7 7"/>',
        trash: '<path d="M4 7h16m-14 0 1 13h10l1-13M9 7V4h6v3m-5 3v6m4-6v6"/>',
    }
</script>

<script setup>
    defineProps({
        name: { type: String, required: true },
        size: { type: Number, default: 20 },
    })
</script>
