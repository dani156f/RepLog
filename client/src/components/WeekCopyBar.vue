<template>
    <div class="flex flex-wrap items-center gap-2">
        <span v-if="copied" role="status" class="mr-auto flex items-center gap-1 text-sm font-bold text-muted">
            <span>Copied: <span class="text-ink">{{ weekRange(copied) }}</span></span>
            <button type="button" class="btn-icon" aria-label="Forget copied week" @click="copied = null"><AppIcon name="x" :size="15" /></button>
        </span>
        <button type="button" class="btn" :disabled="!canCopy" @click="copied = start">
            <Copy :size="15" :stroke-width="1.65" /> Copy week
        </button>
        <button v-if="copied && canPaste" type="button" class="btn" @click="open">
            <ClipboardPaste :size="15" :stroke-width="1.65" /> Paste
        </button>
        <slot />

        <ModalShell v-if="dialogOpen" title="Paste week plan" :error="error" @close="dialogOpen = false">
            <form class="space-y-4" @submit.prevent="submit">
                <label class="field-label">
                    Number of weeks
                    <input v-model.number="weeks" class="field" type="number" min="1" max="52" step="1" required />
                </label>
                <div class="rounded-xl border border-edge bg-deep p-4 text-sm">
                    <p class="text-muted">Plan from <strong class="text-ink">{{ weekRange(copied) }}</strong></p>
                    <p v-if="valid" class="mt-1 text-muted">
                        Goes into <strong class="text-lime">{{ weeks === 1 ? weekRange(start) : `${shortDate(start)} – ${shortDate(lastDay)}` }}</strong>
                    </p>
                </div>
                <p class="text-sm text-muted">{{ note }}</p>
                <button type="submit" class="btn-primary w-full" :disabled="pending || !valid">
                    {{ pending ? 'Pasting…' : weeks === 1 || !valid ? 'Paste plan' : `Paste into ${weeks} weeks` }}
                </button>
            </form>
        </ModalShell>
    </div>
</template>

<script setup>
    import { computed, ref } from 'vue'
    import { ClipboardPaste, Copy } from 'lucide-vue-next'
    import AppIcon from '@/components/AppIcon.vue'
    import ModalShell from '@/components/ModalShell.vue'
    import { shift, shortDate, weekRange } from '@/lib/dates'

    const props = defineProps({
        start: { type: String, required: true },
        canCopy: { type: Boolean, required: true },
        canPaste: { type: Boolean, required: true },
        note: { type: String, required: true },
        paste: { type: Function, required: true },
    })

    const copied = defineModel('copied', { type: String, default: null })

    const dialogOpen = ref(false)
    const weeks = ref(1)
    const pending = ref(false)
    const error = ref('')

    const valid = computed(() => Number.isInteger(weeks.value) && weeks.value >= 1 && weeks.value <= 52)
    const lastDay = computed(() => shift(props.start, 7 * weeks.value - 1))

    function open() {
        weeks.value = 1
        error.value = ''
        dialogOpen.value = true
    }

    async function submit() {
        pending.value = true
        error.value = ''
        try {
            await props.paste(weeks.value)
            dialogOpen.value = false
        } catch (problem) {
            error.value = problem.message
        } finally {
            pending.value = false
        }
    }
</script>
