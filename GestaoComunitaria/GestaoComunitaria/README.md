# Sistema de Gestao Comunitaria
### Disciplina: Programacao Visual - VB.net
### Universidade Licungo - Curso de Licenciatura em Informatica (Minor em Rede)

---

## PASSO A PASSO PARA EXECUTAR

### PASSO 1 - Instalar programas necessarios
- Visual Studio 2019 ou 2022 (Community - gratis): https://visualstudio.microsoft.com/
  - Durante a instalacao, seleccione: "Desenvolvimento para area de trabalho .NET"
- MySQL Server 8.0: https://dev.mysql.com/downloads/mysql/
- MySQL Workbench: https://dev.mysql.com/downloads/workbench/

### PASSO 2 - Criar a base de dados
1. Abra o MySQL Workbench
2. Va a File -> Open SQL Script -> seleccione o ficheiro "database.sql"
3. Clique em Execute (raio)
4. A base de dados "gestao_comunitaria" sera criada com 10 membros de exemplo

### PASSO 3 - Instalar o MySQL Connector para VB.net
1. Abra o projecto no Visual Studio
2. Menu Projecto -> Gerir Pacotes NuGet
3. Pesquise "MySql.Data"
4. Instale o pacote da Oracle

### PASSO 4 - Configurar a ligacao
Abra "ConexaoDB.vb" e edite:
  Private Const UTILIZADOR As String = "root"
  Private Const PASSWORD   As String = "a_sua_password"

### PASSO 5 - Abrir e executar
1. Abra o ficheiro "GestaoComunitaria.sln" no Visual Studio
2. Pressione F5
3. O menu principal abre - deve ver "Base de dados ligada com sucesso"

---

## FICHEIROS DO PROJECTO
- database.sql        -> Cria a BD no MySQL
- ConexaoDB.vb        -> Configuracao da ligacao MySQL
- FrmPrincipal.vb     -> Menu principal de navegacao
- FrmCadastro.vb      -> Registo e edicao de membros
- FrmLista.vb         -> Lista com filtros por genero e faixa etaria
- FrmEstatisticas.vb  -> Estatisticas em tempo real (actualiza a cada 30s)

---

## ENVIO NO GITHUB
git init
git add .
git commit -m "Sistema de Gestao Comunitaria - Trabalho I"
git remote add origin https://github.com/SEU_USUARIO/repositorio.git
git push -u origin main

Comprimir com o nome: primeirnome_apelido_vb_trabalho1.zip
