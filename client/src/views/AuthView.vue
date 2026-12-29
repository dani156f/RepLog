<template>
    <main class="relative grid min-h-dvh place-items-center overflow-hidden bg-canvas px-4 py-10 text-ink">
        <!-- Soft glow behind the card -->
        <div aria-hidden="true" class="pointer-events-none absolute inset-0 bg-[radial-gradient(circle_at_20%_10%,var(--color-lime-dim),transparent_45%)] opacity-60"></div>

        <section class="panel relative w-full max-w-[980px] overflow-hidden shadow-2xl lg:grid lg:min-h-[610px] lg:grid-cols-[.95fr_1.05fr]">
            <div class="relative isolate hidden overflow-hidden border-r border-edge bg-[#212224] p-9 lg:flex lg:flex-col">
                <img src="/training-barbell.webp" alt="" class="absolute inset-0 -z-20 size-full object-cover object-[80%_center]" />
                <div aria-hidden="true" class="absolute inset-0 -z-10 bg-linear-to-b from-[#111214]/70 to-[#111214]/10"></div>

                <BrandLogo />
            </div>

            <div class="flex flex-col justify-center p-5 sm:p-9 lg:p-11">
                <BrandLogo class="mb-8 lg:hidden" />

                <div class="mb-6">
                    <template v-if="twoFactor">
                        <p class="eyebrow">Two-step verification</p>
                        <h1 :class="titleClass">Enter your code</h1>
                        <p class="mt-3 text-sm text-muted">
                            {{ useRecovery
                                ? 'Enter one of the recovery codes you saved when you set up two-step verification.'
                                : 'Open your authenticator app and enter the 6-digit code for RepLog.' }}
                        </p>
                    </template>
                    <template v-else>
                        <p class="eyebrow">{{ isSignup ? 'Get started' : 'Welcome back' }}</p>
                        <h1 :class="titleClass">{{ isSignup ? 'Create account' : 'Sign in' }}</h1>
                        <p class="mt-3 text-sm text-muted">
                            {{ isSignup
                                ? 'You need an invite key to create an account.'
                                : 'Pick up your training where you left off.' }}
                        </p>
                    </template>
                </div>

                <form v-if="twoFactor" class="space-y-4" novalidate @submit.prevent="submitCode">
                    <label class="field-label">
                        <span>{{ useRecovery ? 'Recovery code' : 'Authentication code' }}</span>
                        <input
                            ref="codeInput"
                            v-model="code"
                            :inputmode="useRecovery ? 'text' : 'numeric'"
                            autocomplete="one-time-code"
                            spellcheck="false"
                            :maxlength="useRecovery ? 32 : 7"
                            class="field tracking-[0.2em]"
                            :placeholder="useRecovery ? 'xxxxx-xxxxx' : '123456'" />
                    </label>

                    <p v-if="message" role="alert" class="alert">{{ message }}</p>

                    <button type="submit" :disabled="pending || !code.trim()" class="btn-primary w-full">
                        {{ pending ? 'One moment…' : 'Verify' }}
                        <AppIcon v-if="!pending" name="arrow" :size="17" />
                    </button>

                    <div class="flex flex-wrap items-center justify-between gap-x-4 text-sm font-bold">
                        <button type="button" class="min-h-11 text-lime hover:underline" @click="toggleRecovery">
                            {{ useRecovery ? 'Use authenticator app' : 'Use a recovery code' }}
                        </button>
                        <button type="button" class="min-h-11 text-muted hover:text-ink" @click="cancelTwoFactor">Back to sign in</button>
                    </div>
                </form>

                <form v-else class="space-y-4" novalidate @submit.prevent="submit">
                    <template v-if="isSignup">
                        <label class="field-label">
                            <span>Invite key</span>
                            <input v-model="form.inviteKey" autocomplete="off" spellcheck="false" class="field" placeholder="Paste your invite key" />
                            <span v-if="fieldErrors.inviteKey" :class="errorClass">{{ fieldErrors.inviteKey }}</span>
                        </label>

                        <label class="field-label">
                            <span>Your name</span>
                            <input v-model="form.displayName" autocomplete="name" class="field" placeholder="Alex Morgan" />
                            <span v-if="fieldErrors.displayName" :class="errorClass">{{ fieldErrors.displayName }}</span>
                        </label>
                    </template>

                    <label class="field-label">
                        <span>Email address</span>
                        <input v-model="form.email" type="email" autocomplete="email" class="field" placeholder="you@example.com" />
                        <span v-if="fieldErrors.email" :class="errorClass">{{ fieldErrors.email }}</span>
                    </label>

                    <div class="field-label">
                        <label for="password" class="block">Password</label>
                        <div class="relative">
                            <input
                                id="password"
                                v-model="form.password"
                                :type="showPassword ? 'text' : 'password'"
                                :autocomplete="isSignup ? 'new-password' : 'current-password'"
                                class="field pr-12"
                                :placeholder="isSignup ? 'At least 12 characters' : 'Your password'" />
                            <button
                                type="button"
                                class="btn-icon absolute top-0 right-0"
                                :aria-label="showPassword ? 'Hide password' : 'Show password'"
                                @click="showPassword = !showPassword">
                                <EyeOff v-if="showPassword" :size="17" :stroke-width="1.65" />
                                <Eye v-else :size="17" :stroke-width="1.65" />
                            </button>
                        </div>
                        <span v-if="fieldErrors.password" :class="errorClass">{{ fieldErrors.password }}</span>
                    </div>

                    <p v-if="message" role="alert" class="alert">{{ message }}</p>

                    <button type="submit" :disabled="pending" class="btn-primary w-full">
                        {{ pending ? 'One moment…' : isSignup ? 'Create account' : 'Sign in' }}
                        <AppIcon v-if="!pending" name="arrow" :size="17" />
                    </button>
                </form>

                <p v-if="!twoFactor" class="mt-6 text-center text-sm text-muted">
                    {{ isSignup ? 'Already have an account?' : 'Got an invite key?' }}
                    <RouterLink :to="{ name: isSignup ? 'login' : 'register' }" class="font-bold text-lime hover:underline">
                        {{ isSignup ? 'Sign in' : 'Create your account' }}
                    </RouterLink>
                </p>
            </div>
        </section>
    </main>
</template>

<script setup>
    import { computed, nextTick, onMounted, reactive, ref, watch } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { Eye, EyeOff } from 'lucide-vue-next'
    import AppIcon from '@/components/AppIcon.vue'
    import BrandLogo from '@/components/BrandLogo.vue'

    const route = useRoute()
    const router = useRouter()

    const titleClass = 'mt-1 font-display text-5xl leading-none font-extrabold uppercase sm:text-6xl'
    const errorClass = 'block text-sm font-medium text-danger'

    const isSignup = computed(() => route.name === 'register')

    const form = reactive({ inviteKey: '', displayName: '', email: '', password: '' })
    const fieldErrors = ref({})
    const message = ref('')
    const pending = ref(false)
    const showPassword = ref(false)

    // Second login step, shown when the account has two-step verification on
    const twoFactor = ref(false)
    const useRecovery = ref(false)
    const code = ref('')
    const codeInput = ref(null)

    // Invite links can prefill the key: /register?invite=...
    if (typeof route.query.invite === 'string') {
        form.inviteKey = route.query.invite
    }

    watch(isSignup, () => {
        fieldErrors.value = {}
        message.value = ''
    })

    onMounted(async () => {
        const response = await fetch('/api/auth/me')
        if (response.ok) {
            router.replace('/')
        }
    })

    async function submit() {
        pending.value = true
        fieldErrors.value = {}
        message.value = ''

        const body = isSignup.value
            ? form
            : { email: form.email, password: form.password }

        try {
            const response = await fetch(`/api/auth/${isSignup.value ? 'register' : 'login'}`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(body),
            })

            if (response.ok) {
                const result = await response.json()
                if (result.requiresTwoFactor) {
                    showCodeStep()
                    return
                }
                router.push('/')
                return
            }

            showErrors(await response.json().catch(() => ({})))
        } catch {
            message.value = 'Could not reach the server.'
        } finally {
            pending.value = false
        }
    }

    async function showCodeStep() {
        twoFactor.value = true
        useRecovery.value = false
        code.value = ''
        await nextTick()
        codeInput.value?.focus()
    }

    async function toggleRecovery() {
        useRecovery.value = !useRecovery.value
        code.value = ''
        message.value = ''
        await nextTick()
        codeInput.value?.focus()
    }

    function cancelTwoFactor() {
        twoFactor.value = false
        form.password = ''
        message.value = ''
    }

    async function submitCode() {
        pending.value = true
        message.value = ''

        try {
            const response = await fetch(`/api/auth/login/${useRecovery.value ? 'recovery' : '2fa'}`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ code: code.value }),
            })

            if (response.ok) {
                router.push('/')
                return
            }

            const problem = await response.json().catch(() => ({}))
            message.value = problem.detail ?? 'Something went wrong.'
            code.value = ''
            await nextTick()
            codeInput.value?.focus()
        } catch {
            message.value = 'Could not reach the server.'
        } finally {
            pending.value = false
        }
    }

    // Maps ASP.NET error keys (e.g. "Email", "PasswordTooShort", "DuplicateUserName") to form fields
    function showErrors(problem) {
        const fieldFor = (key) => {
            const k = key.toLowerCase()
            if (k.includes('invite')) return 'inviteKey'
            if (k.includes('password')) return 'password'
            if (k.includes('email') || k.includes('username')) return 'email'
            if (k.includes('displayname')) return 'displayName'
            return null
        }

        const errors = {}
        const other = []

        for (const [key, messages] of Object.entries(problem.errors ?? {})) {
            const field = fieldFor(key)
            if (field && !errors[field]) {
                errors[field] = messages[0]
            } else if (!field) {
                other.push(messages[0])
            }
        }

        fieldErrors.value = errors
        message.value = problem.detail ?? other[0] ?? (Object.keys(errors).length ? '' : 'Something went wrong.')
    }
</script>
