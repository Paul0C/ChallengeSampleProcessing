<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { uploadAmostras, obterStatus } from '@/services/api'
import { StatusJob } from '@/types'

const router = useRouter()

const arquivo = ref<File | null>(null)
const dragover = ref(false)
const carregando = ref(false)
const erro = ref('')
const jobId = ref('')
const progresso = ref(0)
const totalAmostras = ref(0)
const amostrasProcessadas = ref(0)
const statusAtual = ref<StatusJob | null>(null)

function onDrop(e: DragEvent) {
  dragover.value = false
  const file = e.dataTransfer?.files[0]
  if (file && file.name.endsWith('.json')) {
    arquivo.value = file
    erro.value = ''
  } else {
    erro.value = 'Por favor, selecione um arquivo .json'
  }
}

function onFileSelect(e: Event) {
  const input = e.target as HTMLInputElement
  const file = input.files?.[0]
  if (file) {
    arquivo.value = file
    erro.value = ''
  }
}

async function iniciarAnalise() {
  if (!arquivo.value) return

  carregando.value = true
  erro.value = ''

  try {
    const resposta = await uploadAmostras(arquivo.value)

    if (!resposta.sucesso || !resposta.dados) {
      erro.value = resposta.mensagem ?? 'Erro ao enviar arquivo.'
      carregando.value = false
      return
    }

    jobId.value = resposta.dados.jobId
    statusAtual.value = StatusJob.Processando
    await pollingStatus()
  } catch (e) {
    erro.value = 'Erro de conexão com o servidor.'
    carregando.value = false
  }
}

async function pollingStatus() {
  const intervalo = setInterval(async () => {
    try {
      const resposta = await obterStatus(jobId.value)

      if (!resposta.sucesso || !resposta.dados) {
        clearInterval(intervalo)
        erro.value = resposta.mensagem ?? 'Erro ao consultar status.'
        carregando.value = false
        return
      }

      const dados = resposta.dados
      totalAmostras.value = dados.totalAmostras
      amostrasProcessadas.value = dados.amostrasProcessadas
      statusAtual.value = dados.status
      progresso.value = dados.totalAmostras > 0
        ? Math.round((dados.amostrasProcessadas / dados.totalAmostras) * 100)
        : 0

      if (dados.status === StatusJob.Concluido) {
        clearInterval(intervalo)
        progresso.value = 100
        setTimeout(() => {
          router.push(`/dashboard/${jobId.value}`)
        }, 800)
      }

      if (dados.status === StatusJob.Falha) {
        clearInterval(intervalo)
        erro.value = 'O processamento falhou.'
        carregando.value = false
      }
    } catch {
      clearInterval(intervalo)
      erro.value = 'Erro de conexão ao consultar status.'
      carregando.value = false
    }
  }, 500)
}
</script>

<template>
  <div class="page">
    <div class="container">
      <div class="upload-card card" style="max-width: 600px; margin: 0 auto;">
        <h2 class="section-title">Upload de Amostras</h2>

        <div
          v-if="!carregando"
          class="upload-area"
          :class="{ dragover: dragover, 'has-file': arquivo }"
          @dragover.prevent="dragover = true"
          @dragleave="dragover = false"
          @drop.prevent="onDrop"
          @click="($refs.fileInput as HTMLInputElement).click()"
        >
          <div v-if="!arquivo">
            <p style="font-size: 1.1rem; font-weight: 500; margin-bottom: 8px;">
              Arraste o arquivo .json aqui
            </p>
            <p style="color: var(--color-text-secondary); font-size: 0.9rem;">
              ou clique para selecionar
            </p>
          </div>
          <div v-else>
            <p style="font-weight: 500; color: var(--color-normal);">
              {{ arquivo.name }}
            </p>
            <p style="color: var(--color-text-secondary); font-size: 0.85rem; margin-top: 4px;">
              {{ (arquivo.size / 1024).toFixed(1) }} KB
            </p>
          </div>
        </div>

        <input
          ref="fileInput"
          type="file"
          accept=".json"
          style="display: none;"
          @change="onFileSelect"
        />

        <div v-if="carregando" style="margin-top: 20px;">
          <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
            <span style="font-weight: 500;">
              {{ statusAtual === 'concluido' ? 'Concluído!' : 'Processando...' }}
            </span>
            <span style="color: var(--color-text-secondary);">
              {{ amostrasProcessadas }} / {{ totalAmostras }}
            </span>
          </div>
          <div class="progress-bar">
            <div class="progress-bar-fill" :style="{ width: progresso + '%' }"></div>
          </div>
          <p style="text-align: center; margin-top: 8px; color: var(--color-text-secondary); font-size: 0.85rem;">
            {{ progresso }}%
          </p>
        </div>

        <button
          v-if="!carregando"
          class="btn btn-primary"
          style="width: 100%; margin-top: 20px;"
          :disabled="!arquivo"
          @click="iniciarAnalise"
        >
          Iniciar Analise
        </button>

        <div v-if="erro" class="message message-error">
          {{ erro }}
        </div>
      </div>
    </div>
  </div>
</template>
