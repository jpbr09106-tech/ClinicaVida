# Clínica Vida+ — ClinicaVida.Web

Laboratório da **Aula 09** da disciplina Desenvolvimento Web (Uninove), sobre estruturas de controle e coleções em C#.
O corpo clínico da Clínica Vida+ fica em memória (`List<T>`), e as telas listam, filtram e contam os médicos com LINQ (`Where`, `OrderBy`, `Count`, `FirstOrDefault`) e um `Dictionary<int, int>`.

- Slides da aula: https://josercf.github.io/uninove-2026-2-desenvolvimento-web/aulas-1sem/aulas/aula09.html#/21
- Roteiro completo do laboratório: https://github.com/josercf/uninove-2026-2-desenvolvimento-web/blob/main/aulas-1sem/labs/aula09-lab/README.md

## Identificação

- Nome completo: _preencher_
- RA: _preencher_
- Turma: _preencher_

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`dotnet --list-sdks` deve listar uma versão 10.x)

## Como executar

```bash
git clone https://github.com/jpbr09106-tech/ClinicaVida.git
cd ClinicaVida
git switch feature/medicos-em-memoria

dotnet build
dotnet watch run
```

A aplicação sobe em **http://localhost:5209** (perfil `http` do `Properties/launchSettings.json`).

> Se a máquina tiver só o .NET 11, o build passa mas a execução falha com
> `You must install or update .NET to run this application`. Instale o .NET 10 ou,
> só para testar, rode `DOTNET_ROLL_FORWARD=Major dotnet watch run`.

## URLs para testar

| URL | Resultado esperado |
|---|---|
| http://localhost:5209/Medicos | 200: os 6 médicos em ordem alfabética de nome, ignorando o título Dr./Dra. |
| http://localhost:5209/Medicos?especialidadeId=1 | 200: só os médicos de Cardiologia |
| http://localhost:5209/Medicos?especialidadeId=2 | 200: só os médicos de Dermatologia |
| http://localhost:5209/Medicos/Details/2 | 200: nome, CRM e nome da especialidade do médico 2 |
| http://localhost:5209/Medicos/Details/999 | 404: página "não encontrada" |
| http://localhost:5209/Especialidades | 200: cada especialidade com a quantidade de médicos e link para a lista filtrada |
| http://localhost:5209/qualquer-coisa | 404: página "não encontrada" |

A raiz (`/`) abre a lista de médicos, que é a rota padrão do projeto.

## Dados em memória

| Id | Especialidade | Médicos |
|---|---|---|
| 1 | Cardiologia | Dra. Ana Beatriz, Dr. Carlos Eduardo |
| 2 | Dermatologia | Dr. Bruno Costa, Dra. Mariana Souza |
| 3 | Neurologia | Dra. Fernanda Lima |
| 4 | Pediatria | Dr. João Pedro |

## Estrutura

```
Models/
  Especialidade.cs        Id, Nome, Descricao
  Medico.cs               Id, Nome, Crm, EspecialidadeId, Especialidade?
  ClinicaEmMemoria.cs     listas estáticas com os dados
Controllers/
  MedicosController.cs    Index (filtro opcional por especialidade) e Details (404 se não existir)
  EspecialidadesController.cs  contagem de médicos por especialidade com Dictionary<int, int>
  HomeController.cs       página 404 amigável (CodigoStatus)
Views/
  Medicos/Index.cshtml    @model IEnumerable<Medico>
  Medicos/Details.cshtml  @model Medico
  Especialidades/Index.cshtml
  Home/NaoEncontrado.cshtml
```

## Branch de entrega

`feature/medicos-em-memoria`
