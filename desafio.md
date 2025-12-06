# DESAFIO TÉCNICO – HIGH AGENTS AI

**Criação de Agente de IA com Memória, Funções e Base de Conhecimento**

---

## 🎯 OBJETIVO DO DESAFIO

Construir um agente de IA funcional que simule o papel de um **SDR digital para clínicas** e que seja capaz de:

- Atender leads via interface de chat (simulação ou real)
- Executar pelo menos 5 etapas conversacionais com controle de fluxo
- Ter memória e contexto (short-term + long-term)
- Ter base de conhecimento para responder perguntas frequentes (RAG com embeddings)
- Chamar funções externas (function calling) com integração simples

---

## ⚙️ FUNCIONALIDADES ESPERADAS

O agente deve:

### 1. Executar um fluxo completo com 5 etapas:

1. Recepção inicial do paciente
2. Coleta do nome e tipo de procedimento desejado
3. Confirmação da unidade e horários disponíveis
4. Verificação de disponibilidade
5. Agendamento (simulado ou real)

### 2. Ter base de conhecimento

- FAQ ou documentos simples
- Usando embeddings e RAG (Retrieval-Augmented Generation)

### 3. Implementar memória contextual:

- **Short-term:** resumos ou janelas de contexto
- **Long-term:** via vectorDB como Pinecone, pgvector, etc.

### 4. Utilizar funções externas com function calling:

- Consultar horários disponíveis de uma agenda mockada
- Simular agendamento
- Disparar mensagem de confirmação

### 5. Registrar variáveis preenchidas ao longo da conversa (slot filling):

- Nome
- Procedimento desejado
- Unidade
- Horário escolhido

### 6. Implementar fallback inteligente

- Redirecionamento seguro para humano (simulado)

---

## 🛠️ STACK SUGERIDA

- **Backend:** .NET e C#
- **LLMs:** OpenAI API (GPT-4o preferencial)
- **VectorDB:** Qdrant, Pinecone ou similar
- **Frontend:** React
- **Orquestração:**
  - Manual com Python (ou Node.js)
  - Opcional: LangChain, etc.

---

## 📂 ENTREGÁVEIS

### Repositório GitHub com:

- Código-fonte completo
- Instruções de execução
- Arquivos `.env.example`
- README com explicações técnicas e decisões arquiteturais

### Documentação mínima:

- Estrutura de fluxo implementado (diagrama ou texto)
- Estratégia de memória/contexto
- Lista de funções implementadas
- Prompt base do agente

---

## 🧪 DIFERENCIAIS

_Não obrigatórios, mas pontuam mais:_

- Testes automatizados
- Uso de Python/LangChain (ou similar) para orquestração
- Logging das conversas
- Análise de sentimento ou tagueamento automático
- Integração com banco de dados real (mesmo que mockado)
- Interface funcional no navegador para mensageria ou WhatsApp (via Evolution, por exemplo)

---

## 🕐 PRAZO

**Máximo de 7 dias corridos** após o envio do desafio.

---

## 🧭 AVALIAÇÃO

Será avaliado:

- Capacidade de criar agentes com comportamento inteligente e fluidez conversacional
- Estruturação do código (clareza, organização, escalabilidade)
- Domínio das técnicas de agentes de IA reais: memória, RAG, slot filling, function calling
- Autonomia e habilidade de entrega completa (end-to-end)
