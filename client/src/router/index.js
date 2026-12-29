import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import AppShell from '@/layouts/AppShell.vue'
import DashboardView from '@/views/DashboardView.vue'

const router = createRouter({
    history: createWebHistory(),
    routes: [
        { path: '/login', name: 'login', component: () => import('@/views/AuthView.vue'), meta: { title: 'Sign in' } },
        { path: '/register', name: 'register', component: () => import('@/views/AuthView.vue'), meta: { title: 'Create account' } },
        {
            path: '/',
            component: AppShell,
            meta: { requiresAuth: true },
            children: [
                { path: '', name: 'dashboard', component: DashboardView, meta: { title: 'Overview' } },
                { path: 'plan', name: 'plan', component: () => import('@/views/WeeklyPlanView.vue'), meta: { title: 'Weekly Plan' } },
                { path: 'supplements', name: 'supplements', component: () => import('@/views/SupplementsView.vue'), meta: { title: 'Supplements' } },
                { path: 'progress', name: 'progress', component: () => import('@/views/ProgressView.vue'), meta: { title: 'Progress' } },
                { path: 'recap', name: 'recap', component: () => import('@/views/RecapView.vue'), meta: { title: 'Monthly Recap' } },
                { path: 'settings', name: 'settings', component: () => import('@/views/SettingsView.vue'), meta: { title: 'Settings' } },
            ],
        },
        { path: '/:pathMatch(.*)*', redirect: '/' },
    ],
    scrollBehavior: (to, from, saved) => saved ?? (to.path === from.path ? false : { top: 0 }),
})

router.beforeEach(async (to) => {
    if (!to.meta.requiresAuth) {
        return
    }

    const auth = useAuthStore()
    if (!auth.user && !(await auth.fetchUser())) {
        return { name: 'login' }
    }
})

router.afterEach((to) => {
    document.title = `${to.meta.title} · RepLog`
})

export default router
