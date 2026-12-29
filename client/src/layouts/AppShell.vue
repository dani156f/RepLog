<template>
    <div class="min-h-dvh bg-canvas text-ink">
        <aside class="fixed inset-y-0 left-0 z-20 hidden w-[218px] flex-col border-r border-edge bg-deep lg:flex xl:w-[232px]">
            <RouterLink to="/" aria-label="RepLog overview" class="flex min-h-[73px] items-center border-b border-edge px-6">
                <BrandLogo />
            </RouterLink>

            <div class="px-4 pt-7">
                <p class="mb-3 px-3 text-xs font-extrabold uppercase tracking-[.18em] text-muted">Workspace</p>
                <nav aria-label="Main navigation" class="space-y-1">
                    <RouterLink v-for="item in nav" :key="item.href" :to="item.href" :aria-current="isActive(item) ? 'page' : undefined" :class="sideLink">
                        <AppIcon :name="item.icon" :size="19" /> {{ item.label }}
                    </RouterLink>
                </nav>
            </div>

            <div class="mt-auto border-t border-edge p-4">
                <div class="mb-2 flex min-h-12 items-center gap-3 px-1">
                    <span class="grid size-9 shrink-0 place-items-center rounded-full border border-edge bg-panel text-xs font-extrabold text-lime">{{ initials }}</span>
                    <div class="min-w-0 flex-1">
                        <p class="truncate text-sm font-bold">{{ name }}</p>
                        <p class="mt-0.5 truncate text-xs text-muted">{{ auth.user?.email }}</p>
                    </div>
                </div>
                <RouterLink to="/settings" :aria-current="isActive(settings) ? 'page' : undefined" :class="sideLink">
                    <Settings :size="18" :stroke-width="1.65" /> Settings
                </RouterLink>
                <button type="button" :class="sideLink" @click="logout">
                    <LogOut :size="18" :stroke-width="1.65" /> Sign out
                </button>
            </div>
        </aside>

        <div class="lg:ml-[218px] xl:ml-[232px]">
            <header class="flex min-h-[65px] items-center justify-between gap-2 border-b border-edge bg-deep px-4 sm:px-7 lg:min-h-[73px] xl:px-8">
                <span class="hidden items-center gap-2.5 text-sm font-extrabold lg:flex">
                    <span class="text-muted">Training</span><AppIcon name="right" :size="13" />{{ route.meta.title }}
                </span>
                <RouterLink to="/" aria-label="RepLog overview" class="flex min-h-11 items-center lg:hidden">
                    <BrandLogo small />
                </RouterLink>
                <div class="flex items-center gap-1 sm:gap-4">
                    <span class="hidden min-h-9 items-center gap-2 rounded-lg border border-edge px-3 text-sm font-bold text-muted sm:flex">
                        <AppIcon name="calendar" :size="16" />{{ format(today, { weekday: 'short', month: 'short', day: 'numeric' }) }}
                    </span>
                    <div class="flex items-center lg:hidden">
                        <RouterLink to="/settings" aria-label="Settings" class="btn-icon"><Settings :size="19" :stroke-width="1.65" /></RouterLink>
                        <button type="button" aria-label="Sign out" class="btn-icon" @click="logout"><LogOut :size="19" :stroke-width="1.65" /></button>
                    </div>
                </div>
            </header>

            <main class="mx-auto w-full max-w-[1510px] space-y-5 px-4 pt-5 pb-24 sm:px-7 sm:pt-7 lg:pb-9 xl:px-8 xl:pt-8">
                <div v-if="loadError" role="alert" class="alert flex flex-wrap items-center justify-between gap-3">
                    {{ loadError }}
                    <button type="button" class="btn" @click="load">Try again</button>
                </div>
                <RouterView v-else-if="loaded" />
                <p v-else role="status" class="py-10 text-center text-sm font-bold text-muted">Loading your training…</p>
            </main>
        </div>

        <nav aria-label="Main navigation" class="fixed inset-x-0 bottom-0 z-20 flex gap-1 border-t border-edge bg-deep px-2 pt-1 pb-[max(0.25rem,env(safe-area-inset-bottom))] lg:hidden">
            <RouterLink
                v-for="item in nav"
                :key="item.href"
                :to="item.href"
                :aria-label="item.label"
                :aria-current="isActive(item) ? 'page' : undefined"
                class="flex min-h-14 min-w-0 flex-1 flex-col items-center justify-center gap-0.5 rounded-lg text-sm font-extrabold text-muted aria-[current=page]:text-lime">
                <AppIcon :name="item.icon" :size="19" />{{ item.short }}
            </RouterLink>
        </nav>
    </div>
</template>

<script setup>
    import { computed, onMounted, ref } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { LogOut, Settings } from 'lucide-vue-next'
    import AppIcon from '@/components/AppIcon.vue'
    import BrandLogo from '@/components/BrandLogo.vue'
    import { format, today } from '@/lib/dates'
    import { useAuthStore } from '@/stores/auth'
    import { useMeasurementsStore } from '@/stores/measurements'
    import { useSupplementsStore } from '@/stores/supplements'
    import { useTrainingStore } from '@/stores/training'

    const route = useRoute()
    const router = useRouter()
    const auth = useAuthStore()
    const training = useTrainingStore()
    const measurements = useMeasurementsStore()
    const supplements = useSupplementsStore()

    const sideLink = 'flex min-h-11 w-full items-center gap-3 rounded-lg border border-transparent px-3 text-left text-sm font-extrabold text-muted hover:bg-white/5 aria-[current=page]:border-lime-edge aria-[current=page]:bg-lime-dim aria-[current=page]:text-lime'

    const settings = { href: '/settings' }

    const nav = [
        { href: '/', label: 'Overview', short: 'Home', icon: 'overview' },
        { href: '/plan', label: 'Weekly Plan', short: 'Plan', icon: 'calendar' },
        { href: '/supplements', label: 'Supplements', short: 'Supps', icon: 'pill' },
        { href: '/progress', label: 'Progress', short: 'Progress', icon: 'trend' },
        { href: '/recap', label: 'Monthly Recap', short: 'Recap', icon: 'chart' },
    ]

    const isActive = (item) => route.path === item.href

    const name = computed(() => auth.user?.displayName?.trim() || auth.user?.email || '')

    const initials = computed(() => name.value
        .split(' ')
        .map((part) => part[0])
        .join('')
        .slice(0, 2)
        .toUpperCase())

    // Every page works on the same data, so it's loaded once after signing in
    const loaded = ref(false)
    const loadError = ref('')

    onMounted(load)

    async function load() {
        loadError.value = ''
        try {
            await Promise.all([training.load(), measurements.load(), supplements.load()])
            loaded.value = true
        } catch (problem) {
            loadError.value = problem.message
        }
    }

    async function logout() {
        await auth.logout()
        router.push({ name: 'login' })
    }
</script>
