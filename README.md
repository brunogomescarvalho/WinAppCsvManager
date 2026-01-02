# CsvManager

## Visão Geral

O **CsvManager** é uma aplicação **WinForms (.NET)** desenvolvida com foco didático para demonstrar **boas práticas de arquitetura, organização de código, validação de dados e gerenciamento de estado de tela**, utilizando um cenário simples e comum: **importar, editar, validar e salvar arquivos CSV**.

---

## Funcionalidades

* Importar arquivos CSV existentes
* Criar novos arquivos CSV
* Editar dados diretamente em um `DataGridView`
* Validação em tempo real das linhas
* Destaque visual de linhas inválidas
* Bloqueio de salvamento quando há erros
* Salvar alterações ou salvar como novo arquivo
* Feedback visual de estado da aplicação

---

### Estrutura

```
CsvManager
│
├── Controllers
│   └── CsvController.cs
│
├── Services
│   ├── CsvReaderService.cs
│   └── CsvWriterService.cs
│
├── Models
│   ├── Csv
│   │   └── ClientCsvModel.cs
│   │
│   └── Validation
│       └── GridValidationError.cs
│
├── Views
│   └── CsvGrid
│       └── UserControlClientCsv.cs
│
├── MainForm.cs
│
└── Program.cs

```

---

## Fluxos de Uso

### Importar CSV existente

1. Usuário seleciona **Importar CSV**
2. Arquivo é lido pelo `CsvReaderService`
3. Dados são exibidos no grid
4. Aplicação entra no estado **ViewingExisting**
5. Botão **Salvar Alterações** é habilitado

### Criar novo CSV

1. Usuário seleciona **Novo CSV**
2. Grid é inicializado vazio
3. Aplicação entra no estado **CreatingNew**
4. Botão **Salvar** é habilitado

---

## Gerenciamento de Estado da Tela

A aplicação utiliza um **controle explícito de estado da tela**, evitando lógica espalhada de habilitar/desabilitar botões.

### Enum de Estado

```csharp
public enum CsvScreenState
{
    Empty,
    ViewingExisting,
    CreatingNew
}
```

### Centralização do Controle da UI

```csharp
SetScreenState(CsvScreenState state)
```

Benefícios:

* UI sempre consistente
* Menos código duplicado
* Facilidade de manutenção
* Evolução simples para novos estados

---

## Estratégia de Validação

A validação acontece conforme o usuário interage com o grid.

### Eventos Utilizados

```csharp
dataGridView.CellLeave
dataGridView.CurrentCellDirtyStateChanged
```

### Motivações

* Evitar validação excessiva
* Garantir validação imediata ao editar células

### Regras de Validação

* Campos obrigatórios não podem ser vazios
* Idade deve ser numérica e positiva
* Salvamento é bloqueado enquanto houver erros

---

## Aplicação de SOLID (na prática)

### Single Responsibility Principle (SRP)

* `CsvReaderService`: apenas leitura de CSV
* `CsvWriterService`: apenas escrita de CSV
* `CsvController`: coordena fluxo entre View e Services
* `UserControlClientCsv`: apenas UI e validação visual

---

### Open/Closed Principle (OCP)

* Regras de validação podem ser estendidas sem alterar o fluxo principal
* Serviços podem ser substituídos por outras fontes (ex: Excel, API)

---

### Dependency Inversion Principle (DIP)

Mesmo sem um container completo de DI, o projeto:

* Injeta dependências via construtor
* Evita acoplamento direto da UI com lógica de leitura/escrita

---

## Boas Práticas de UI/UX

* Feedback visual no rodapé (`StatusStrip`)
* Botões exibidos conforme contexto
* Mensagens de erro e sucesso

---
