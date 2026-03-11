<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { obterResultados } from '@/services/api'
import { StatusAnalise, StatusAnomalia } from '@/types'
import type { ResultadoAnaliseAmostra } from '@/types'
import { Line } from 'vue-chartjs'
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend,
  type ChartOptions,
} from 'chart.js'

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend)

const route = useRoute()
const jobId = route.params.jobId as string

const resultados = ref<ResultadoAnaliseAmostra[]>([])
const carregando = ref(true)
const erro = ref('')
const filtroTipo = ref('todos')

onMounted(async () => {
  try {
    const resposta = await obterResultados(jobId)
    if (resposta.sucesso && resposta.dados) {
      resultados.value = resposta.dados
    } else {
      erro.value = resposta.mensagem ?? 'Erro ao carregar resultados.'
    }
  } catch {
    erro.value = 'Erro de conexão com o servidor.'
  } finally {
    carregando.value = false
  }
})

const tiposSensor = computed(() => {
  const tipos = new Set(resultados.value.map((r) => r.type))
  return ['todos', ...Array.from(tipos).sort()]
})

const dadosFiltrados = computed(() => {
  if (filtroTipo.value === 'todos') return resultados.value
  return resultados.value.filter((r) => r.type === filtroTipo.value)
})

const totalAnalisadas = computed(() => dadosFiltrados.value.length)

const totalInvalidas = computed(() =>
  dadosFiltrados.value.filter(
    (r) =>
      r.analise.temperatura.status === StatusAnalise.Invalida ||
      r.analise.umidade.status === StatusAnalise.Invalida ||
      r.analise.pontoOrvalho.status === StatusAnalise.Invalida,
  ).length,
)

function pct(count: number): string {
  if (totalAnalisadas.value === 0) return '0.0'
  return ((count / totalAnalisadas.value) * 100).toFixed(1)
}

const porcentagens = computed(() => {
  const d = dadosFiltrados.value
  const total = d.length
  if (total === 0) return []

  const invalidas = totalInvalidas.value
  const alertaMaxTemp = d.filter(
    (r) =>
      r.analise.temperatura.status === StatusAnalise.Alerta &&
      r.analise.temperatura.tipoLimite === 'max',
  ).length
  const criticoMaxTemp = d.filter(
    (r) =>
      r.analise.temperatura.status === StatusAnalise.Critico &&
      r.analise.temperatura.tipoLimite === 'max',
  ).length
  const alertaUmidade = d.filter(
    (r) => r.analise.umidade.status === StatusAnalise.Alerta,
  ).length
  const criticoUmidade = d.filter(
    (r) => r.analise.umidade.status === StatusAnalise.Critico,
  ).length
  const alertaMaxOrvalho = d.filter(
    (r) =>
      r.analise.pontoOrvalho.status === StatusAnalise.Alerta &&
      r.analise.pontoOrvalho.tipoLimite === 'max',
  ).length
  const criticoMaxOrvalho = d.filter(
    (r) =>
      r.analise.pontoOrvalho.status === StatusAnalise.Critico &&
      r.analise.pontoOrvalho.tipoLimite === 'max',
  ).length
  const alertaMinTempUmid = d.filter(
    (r) =>
      (r.analise.temperatura.status === StatusAnalise.Alerta &&
        r.analise.temperatura.tipoLimite === 'min') ||
      (r.analise.umidade.status === StatusAnalise.Alerta &&
        r.analise.umidade.tipoLimite === 'min'),
  ).length
  const criticoMinTempUmid = d.filter(
    (r) =>
      (r.analise.temperatura.status === StatusAnalise.Critico &&
        r.analise.temperatura.tipoLimite === 'min') ||
      (r.analise.umidade.status === StatusAnalise.Critico &&
        r.analise.umidade.tipoLimite === 'min'),
  ).length
  const anomalias = d.filter(
    (r) => r.analise.anomalia.status === StatusAnomalia.Anomalia,
  ).length
  const normais = d.filter(
    (r) =>
      r.analise.temperatura.status === StatusAnalise.Normal &&
      r.analise.umidade.status === StatusAnalise.Normal &&
      r.analise.pontoOrvalho.status === StatusAnalise.Normal &&
      r.analise.anomalia.status === StatusAnomalia.Normal,
  ).length

  return [
    { label: 'Invalidas (valores nulos)', count: invalidas, badge: 'invalida' },
    { label: 'Alerta max. temperatura', count: alertaMaxTemp, badge: 'alerta' },
    { label: 'Critico max. temperatura', count: criticoMaxTemp, badge: 'critico' },
    { label: 'Alerta umidade', count: alertaUmidade, badge: 'alerta' },
    { label: 'Critico umidade', count: criticoUmidade, badge: 'critico' },
    { label: 'Alerta max. ponto de orvalho', count: alertaMaxOrvalho, badge: 'alerta' },
    { label: 'Critico max. ponto de orvalho', count: criticoMaxOrvalho, badge: 'critico' },
    { label: 'Alerta min. temperatura/umidade', count: alertaMinTempUmid, badge: 'alerta' },
    { label: 'Critico min. temperatura/umidade', count: criticoMinTempUmid, badge: 'critico' },
    { label: 'Anomalias', count: anomalias, badge: 'anomalia' },
    { label: 'Normais', count: normais, badge: 'normal' },
  ]
})

// --- Graficos temporais ---

const amostrasValidas = computed(() =>
  dadosFiltrados.value
    .filter((r) => r.timestamp && r.temperature != null && r.humidity != null && r.dew_point != null)
    .sort((a, b) => new Date(a.timestamp!).getTime() - new Date(b.timestamp!).getTime()),
)

const labels = computed(() =>
  amostrasValidas.value.map((r) => {
    const d = new Date(r.timestamp!)
    return d.toLocaleString('pt-BR', { day: '2-digit', month: '2-digit', hour: '2-digit', minute: '2-digit' })
  }),
)

function criarLimiteLine(valor: number, label: string, cor: string, dash: number[] = []) {
  return {
    label,
    data: Array(labels.value.length).fill(valor),
    borderColor: cor,
    borderDash: dash,
    borderWidth: 1.5,
    pointRadius: 0,
    fill: false,
  }
}

const chartOptions: ChartOptions<'line'> = {
  responsive: true,
  maintainAspectRatio: false,
  interaction: { intersect: false, mode: 'index' },
  plugins: {
    legend: { position: 'bottom', labels: { boxWidth: 12, padding: 16, font: { size: 11 } } },
  },
  scales: {
    x: { ticks: { maxTicksLimit: 15, font: { size: 10 } } },
    y: { beginAtZero: false },
  },
}

const dadosTemperatura = computed(() => ({
  labels: labels.value,
  datasets: [
    {
      label: 'Temperatura (°C)',
      data: amostrasValidas.value.map((r) => r.temperature!),
      borderColor: '#3b82f6',
      backgroundColor: 'rgba(59, 130, 246, 0.1)',
      borderWidth: 2,
      pointRadius: 1.5,
      fill: false,
      tension: 0.3,
    },
    criarLimiteLine(30, 'Alerta max (30°C)', '#f59e0b', [6, 3]),
    criarLimiteLine(35, 'Critico max (35°C)', '#ef4444', [6, 3]),
    criarLimiteLine(15, 'Alerta min (15°C)', '#f59e0b', [3, 3]),
    criarLimiteLine(10, 'Critico min (10°C)', '#ef4444', [3, 3]),
  ],
}))

const dadosUmidade = computed(() => ({
  labels: labels.value,
  datasets: [
    {
      label: 'Umidade (%)',
      data: amostrasValidas.value.map((r) => r.humidity!),
      borderColor: '#22c55e',
      backgroundColor: 'rgba(34, 197, 94, 0.1)',
      borderWidth: 2,
      pointRadius: 1.5,
      fill: false,
      tension: 0.3,
    },
    criarLimiteLine(70, 'Alerta max (70%)', '#f59e0b', [6, 3]),
    criarLimiteLine(80, 'Critico max (80%)', '#ef4444', [6, 3]),
    criarLimiteLine(40, 'Alerta min (40%)', '#f59e0b', [3, 3]),
    criarLimiteLine(30, 'Critico min (30%)', '#ef4444', [3, 3]),
  ],
}))

const dadosPontoOrvalho = computed(() => ({
  labels: labels.value,
  datasets: [
    {
      label: 'Ponto de Orvalho (°C)',
      data: amostrasValidas.value.map((r) => r.dew_point!),
      borderColor: '#8b5cf6',
      backgroundColor: 'rgba(139, 92, 246, 0.1)',
      borderWidth: 2,
      pointRadius: 1.5,
      fill: false,
      tension: 0.3,
    },
    criarLimiteLine(22, 'Alerta max (22°C)', '#f59e0b', [6, 3]),
    criarLimiteLine(25, 'Critico max (25°C)', '#ef4444', [6, 3]),
  ],
}))
</script>

<template>
  <div class="page">
    <div class="container">
      <div v-if="carregando" style="text-align: center; padding: 64px 0;">
        <p style="font-size: 1.1rem; color: var(--color-text-secondary);">Carregando resultados...</p>
      </div>

      <div v-else-if="erro" class="message message-error" style="max-width: 600px; margin: 0 auto;">
        {{ erro }}
      </div>

      <template v-else>
        <!-- Filtro -->
        <div class="filter-bar">
          <label for="filtroTipo">Filtrar por tipo de sensor:</label>
          <select id="filtroTipo" v-model="filtroTipo">
            <option v-for="tipo in tiposSensor" :key="tipo" :value="tipo">
              {{ tipo === 'todos' ? 'Todos' : tipo }}
            </option>
          </select>
        </div>

        <!-- KPIs -->
        <div class="kpi-grid">
          <div class="card kpi-card">
            <div class="kpi-value" style="color: var(--color-primary);">{{ totalAnalisadas }}</div>
            <div class="kpi-label">Total Analisadas</div>
          </div>
          <div class="card kpi-card">
            <div class="kpi-value" style="color: var(--color-invalida);">{{ totalInvalidas }}</div>
            <div class="kpi-label">Total Invalidas</div>
          </div>
          <div class="card kpi-card">
            <div class="kpi-value" style="color: var(--color-normal);">
              {{ totalAnalisadas - totalInvalidas }}
            </div>
            <div class="kpi-label">Validas</div>
          </div>
        </div>

        <!-- Tabela de Porcentagens -->
        <div class="card" style="margin-bottom: 24px;">
          <h3 class="section-title">Distribuicao por Status</h3>
          <div class="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Status</th>
                  <th>Quantidade</th>
                  <th>Porcentagem</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="item in porcentagens" :key="item.label">
                  <td>
                    <span class="badge" :class="`badge-${item.badge}`">
                      {{ item.label }}
                    </span>
                  </td>
                  <td>{{ item.count }}</td>
                  <td>{{ pct(item.count) }}%</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- Graficos Temporais -->
        <div class="charts-grid">
          <div class="card">
            <h3 class="section-title">Temperatura ao longo do tempo</h3>
            <div class="chart-container">
              <Line :data="dadosTemperatura" :options="chartOptions" />
            </div>
          </div>

          <div class="card">
            <h3 class="section-title">Umidade ao longo do tempo</h3>
            <div class="chart-container">
              <Line :data="dadosUmidade" :options="chartOptions" />
            </div>
          </div>

          <div class="card">
            <h3 class="section-title">Ponto de Orvalho ao longo do tempo</h3>
            <div class="chart-container">
              <Line :data="dadosPontoOrvalho" :options="chartOptions" />
            </div>
          </div>
        </div>
      </template>
    </div>
  </div>
</template>
