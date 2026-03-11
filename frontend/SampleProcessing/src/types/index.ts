export interface RespostaApi<T> {
  sucesso: boolean
  dados?: T
  mensagem?: string
}

export enum StatusAnalise {
  Normal = 'normal',
  Alerta = 'alerta',
  Critico = 'critico',
  Invalida = 'invalida',
}

export enum StatusAnomalia {
  Normal = 'normal',
  Anomalia = 'anomalia',
  Invalida = 'invalida',
}

export enum StatusJob {
  Pendente = 'pendente',
  Processando = 'processando',
  Concluido = 'concluido',
  Falha = 'falha',
}

export interface AnaliseVariavel {
  status: StatusAnalise
  tipoLimite?: string | null
  valorLimite?: number | null
}

export interface ResultadoAnomalia {
  status: StatusAnomalia
}

export interface AnaliseAmostras {
  temperatura: AnaliseVariavel
  umidade: AnaliseVariavel
  pontoOrvalho: AnaliseVariavel
  anomalia: ResultadoAnomalia
}

export interface ResultadoAnaliseAmostra {
  sensor_id: string
  type: string
  timestamp: string | null
  temperature: number | null
  humidity: number | null
  dew_point: number | null
  analise: AnaliseAmostras
}

export interface DadosStatus {
  jobId: string
  status: StatusJob
  totalAmostras: number
  amostrasProcessadas: number
  criadoEm: string
  concluidoEm: string | null
}

export interface DadosUpload {
  jobId: string
}
