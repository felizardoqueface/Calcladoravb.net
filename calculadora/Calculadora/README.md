# 🧮 Calculadora VB.NET

**Disciplina:** Programação Visual  
**Universidade Licungo** – Curso de Licenciatura em Informática (Minor em Rede)  
**Linguagem:** VB.NET | **Plataforma:** Windows Forms

---

## 📋 Descrição do Projeto

Aplicação de calculadora simples desenvolvida em VB.NET com interface gráfica (Windows Forms), capaz de realizar as quatro operações matemáticas básicas com interface moderna inspirada na calculadora do Windows 11.

### Funcionalidades implementadas
- ✅ Botões numéricos (0 a 9) e ponto decimal (`,`)
- ✅ Operações: Adição `+`, Subtração `-`, Multiplicação `×`, Divisão `÷`
- ✅ Botão de igualdade `=`
- ✅ Botão `C` (limpar tudo) e `CE` (limpar entrada)
- ✅ Botão `⌫` (apagar último dígito)
- ✅ Botão `+/-` (inverter sinal)
- ✅ Display com linha de histórico (ex: `5 + 3 =`)
- ✅ Tratamento de divisão por zero (exibe `Erro: div/0`)
- ✅ Operações sequenciais (ex: `2 + 3 × 4`)
- ✅ Suporte ao teclado físico (dígitos, operadores, Enter, Backspace, Esc)
- ✅ Fonte do display ajusta automaticamente ao tamanho do número

---

## 🖥️ Interface da Aplicação

```
┌─────────────────────────────┐
│  12 + 5 =          histórico│
│                           17│  ← display principal
├───────┬───────┬───────┬─────┤
│  CE   │   C   │   ⌫   │  ÷  │
├───────┼───────┼───────┼─────┤
│   7   │   8   │   9   │  ×  │
├───────┼───────┼───────┼─────┤
│   4   │   5   │   6   │  -  │
├───────┼───────┼───────┼─────┤
│   1   │   2   │   3   │  +  │
├───────┼───────┼───────┼─────┤
│  +/-  │   0   │   ,   │  =  │
└───────┴───────┴───────┴─────┘
```

---

## ⚙️ Instruções de Execução – Passo a Passo

### PASSO 1 – Instalar o Visual Studio

1. Acesse: https://visualstudio.microsoft.com/
2. Baixe o **Visual Studio Community 2022** (gratuito)
3. Durante a instalação, selecione o workload:  
   **✔ Desenvolvimento para área de trabalho .NET**
4. Conclua a instalação

---

### PASSO 2 – Abrir o Projeto

1. Extraia o arquivo ZIP (ou clone o repositório)
2. Abra o Visual Studio
3. Clique em **Ficheiro → Abrir → Projeto/Solução**
4. Selecione o ficheiro **`Calculadora.sln`**
5. Clique em **Abrir**

---

### PASSO 3 – Compilar e Executar

1. Pressione **F5** (ou clique em ▶ **Iniciar**)
2. A calculadora abrirá automaticamente
3. Pronto! Pode começar a usar

> **Nota:** Não é necessária nenhuma base de dados ou pacote externo. O projeto usa apenas as bibliotecas padrão do .NET Framework 4.7.2.

---

### PASSO 4 – Usar a Calculadora

| Acção | Botão | Teclado |
|---|---|---|
| Inserir dígito | `0`–`9` | `0`–`9` ou NumPad |
| Ponto decimal | `,` | `,` ou `.` |
| Adição | `+` | `+` |
| Subtração | `-` | `-` |
| Multiplicação | `×` | `*` |
| Divisão | `÷` | `/` |
| Calcular | `=` | `Enter` |
| Limpar tudo | `C` | `Esc` |
| Apagar dígito | `⌫` | `Backspace` |

---

## 📁 Estrutura do Projeto

```
Calculadora/
│
├── Calculadora.sln             ← Abrir no Visual Studio
├── Calculadora.vbproj          ← Ficheiro do projecto
├── FrmCalculadora.vb           ← Código principal (toda a lógica)
├── README.md                   ← Este ficheiro
└── My Project/
    ├── Application.myapp
    ├── Application.Designer.vb
    ├── AssemblyInfo.vb
    ├── Resources.resx
    ├── Resources.Designer.vb
    ├── Settings.settings
    └── Settings.Designer.vb
```

---

## 🛠️ Resolução de Problemas

| Problema | Solução |
|---|---|
| "Framework não encontrado" | Instale o .NET Framework 4.7.2 em https://dotnet.microsoft.com |
| Projecto não abre | Certifique-se de abrir o ficheiro `.sln`, não o `.vbproj` |
| Caracteres estranhos (×, ÷, ⌫) | Certifique-se que o ficheiro está em codificação UTF-8 |

---

## 🚀 Como enviar no GitHub

```bash
git init
git add .
git commit -m "Calculadora VB.NET - Trabalho I - Programação Visual"
git branch -M main
git remote add origin https://github.com/SEU_USUARIO/calculadora-vbnet.git
git push -u origin main
```
