import type { RespostaApi, DadosUpload, DadosStatus, ResultadoAnaliseAmostra } from '@/types'

const BASE_URL = import.meta.env.VITE_API_URL ?? 'https://localhost:7276'

async function request<T>(url: string, options?: RequestInit): Promise<RespostaApi<T>> {
  const response = await fetch(`${BASE_URL}${url}`, options)
  return response.json() as Promise<RespostaApi<T>>
}

export function uploadAmostras(file: File): Promise<RespostaApi<DadosUpload>> {
  const formData = new FormData()
  formData.append('arquivo', file)

  return request<DadosUpload>('/api/amostras/upload', {
    method: 'POST',
    body: formData,
  })
}

export function obterStatus(jobId: string): Promise<RespostaApi<DadosStatus>> {
  return request<DadosStatus>(`/api/amostras/status/${jobId}`)
}

export function obterResultados(jobId: string): Promise<RespostaApi<ResultadoAnaliseAmostra[]>> {
  return request<ResultadoAnaliseAmostra[]>(`/api/amostras/resultados/${jobId}`)
}
