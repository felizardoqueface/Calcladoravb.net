Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

' ============================================================
' Formulario de Lista de Membros com filtros
' ============================================================
Public Class FrmLista
    Inherits Form

    Private WithEvents dgvMembros      As New DataGridView()
    Private WithEvents cmbGenero       As New ComboBox()
    Private WithEvents cmbFaixaEtaria  As New ComboBox()
    Private WithEvents txtPesquisa     As New TextBox()
    Private WithEvents btnFiltrar      As New Button()
    Private WithEvents btnLimparFiltro As New Button()
    Private WithEvents btnEditar       As New Button()
    Private WithEvents btnExcluir      As New Button()
    Private WithEvents btnFechar       As New Button()
    Private pnlHeader  As New Panel()
    Private pnlFiltros As New Panel()
    Private lblTitulo  As New Label()
    Private lblTotal   As New Label()

    Public Sub New()
        MyBase.New()
        InicializarComponentes()
    End Sub

    Private Sub InicializarComponentes()
        Me.Text            = "Lista de Membros da Comunidade"
        Me.Size            = New Size(960, 620)
        Me.StartPosition   = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox     = False
        Me.BackColor       = Color.WhiteSmoke

        ' Cabecalho
        pnlHeader.Dock      = DockStyle.Top
        pnlHeader.Height    = 55
        pnlHeader.BackColor = Color.FromArgb(0, 102, 153)
        lblTitulo.Text      = "LISTA DE MEMBROS REGISTADOS"
        lblTitulo.Font      = New Font("Segoe UI", 14, FontStyle.Bold)
        lblTitulo.ForeColor = Color.White
        lblTitulo.Dock      = DockStyle.Fill
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        pnlHeader.Controls.Add(lblTitulo)
        Me.Controls.Add(pnlHeader)

        ' Painel de filtros
        pnlFiltros.Location    = New Point(0, 55)
        pnlFiltros.Size        = New Size(960, 58)
        pnlFiltros.BackColor   = Color.FromArgb(230, 240, 250)
        pnlFiltros.BorderStyle = BorderStyle.FixedSingle

        AddLabelFiltro("Pesquisar:", 8, 16, pnlFiltros)
        txtPesquisa.Location        = New Point(82, 14)
        txtPesquisa.Size            = New Size(165, 28)
        txtPesquisa.Font            = New Font("Segoe UI", 10)
        txtPesquisa.PlaceholderText = "Nome..."
        pnlFiltros.Controls.Add(txtPesquisa)

        AddLabelFiltro("Genero:", 260, 16, pnlFiltros)
        cmbGenero.Items.AddRange({"Todos", "Masculino", "Feminino"})
        cmbGenero.SelectedIndex  = 0
        cmbGenero.DropDownStyle  = ComboBoxStyle.DropDownList
        cmbGenero.Location       = New Point(312, 14)
        cmbGenero.Size           = New Size(130, 28)
        cmbGenero.Font           = New Font("Segoe UI", 10)
        pnlFiltros.Controls.Add(cmbGenero)

        AddLabelFiltro("Faixa Etaria:", 455, 16, pnlFiltros)
        cmbFaixaEtaria.Items.AddRange({"Todas", "Crianca (0-12)",
                                        "Jovem (13-17)",
                                        "Adulto (18-59)",
                                        "Idoso (60+)"})
        cmbFaixaEtaria.SelectedIndex = 0
        cmbFaixaEtaria.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFaixaEtaria.Location      = New Point(548, 14)
        cmbFaixaEtaria.Size          = New Size(155, 28)
        cmbFaixaEtaria.Font          = New Font("Segoe UI", 10)
        pnlFiltros.Controls.Add(cmbFaixaEtaria)

        SetupBotaoFiltro(btnFiltrar,      "FILTRAR",  Color.FromArgb(0, 102, 153), 715, 12, pnlFiltros)
        SetupBotaoFiltro(btnLimparFiltro, "LIMPAR",   Color.FromArgb(153, 76, 0),  825, 12, pnlFiltros)
        Me.Controls.Add(pnlFiltros)

        ' DataGridView
        dgvMembros.Location           = New Point(10, 125)
        dgvMembros.Size               = New Size(930, 390)
        dgvMembros.BackgroundColor    = Color.White
        dgvMembros.BorderStyle        = BorderStyle.FixedSingle
        dgvMembros.ReadOnly           = True
        dgvMembros.AllowUserToAddRows = False
        dgvMembros.SelectionMode      = DataGridViewSelectionMode.FullRowSelect
        dgvMembros.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 153)
        dgvMembros.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvMembros.ColumnHeadersDefaultCellStyle.Font      = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvMembros.DefaultCellStyle.Font                   = New Font("Segoe UI", 9)
        dgvMembros.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255)
        dgvMembros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMembros.RowHeadersVisible   = False
        Me.Controls.Add(dgvMembros)

        ' Rodape
        lblTotal.Location  = New Point(10, 525)
        lblTotal.Size      = New Size(500, 26)
        lblTotal.Font      = New Font("Segoe UI", 10, FontStyle.Bold)
        lblTotal.ForeColor = Color.DarkSlateBlue
        Me.Controls.Add(lblTotal)

        SetupBotao(btnEditar,  "EDITAR",   Color.FromArgb(0, 102, 153), 580, 524)
        SetupBotao(btnExcluir, "EXCLUIR",  Color.FromArgb(180, 0, 0),   720, 524)
        SetupBotao(btnFechar,  "FECHAR",   Color.FromArgb(100, 100, 100), 855, 524)
    End Sub

    Private Sub AddLabelFiltro(texto As String, x As Integer, y As Integer, pai As Control)
        Dim lbl As New Label()
        lbl.Text = texto : lbl.Location = New Point(x, y)
        lbl.Size = New Size(72, 24) : lbl.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lbl.ForeColor = Color.DarkSlateBlue
        pai.Controls.Add(lbl)
    End Sub

    Private Sub SetupBotaoFiltro(btn As Button, texto As String, cor As Color,
                                  x As Integer, y As Integer, pai As Control)
        btn.Text = texto : btn.Location = New Point(x, y) : btn.Size = New Size(98, 30)
        btn.BackColor = cor : btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat : btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 9, FontStyle.Bold) : btn.Cursor = Cursors.Hand
        pai.Controls.Add(btn)
    End Sub

    Private Sub SetupBotao(btn As Button, texto As String,
                            cor As Color, x As Integer, y As Integer)
        btn.Text = texto : btn.Location = New Point(x, y) : btn.Size = New Size(128, 34)
        btn.BackColor = cor : btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat : btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 9, FontStyle.Bold) : btn.Cursor = Cursors.Hand
        Me.Controls.Add(btn)
    End Sub

    Private Sub FrmLista_Load(sender As Object, e As EventArgs) Handles Me.Load
        CarregarDados()
    End Sub

    Private Sub CarregarDados(Optional genero As String = "Todos",
                               Optional faixa As String = "Todas",
                               Optional pesquisa As String = "")
        Try
            Dim sql As String =
                "SELECT id AS 'ID', nome AS 'Nome', idade AS 'Idade', " &
                "genero AS 'Genero', escolaridade AS 'Escolaridade', " &
                "num_filhos AS 'Filhos', doenca_especial AS 'Doenca Especial', " &
                "residencia AS 'Residencia', telefone AS 'Telefone' " &
                "FROM membros WHERE 1=1"

            If genero <> "Todos" Then
                sql &= " AND genero = '" & genero & "'"
            End If

            Select Case faixa
                Case "Crianca (0-12)"  : sql &= " AND idade BETWEEN 0 AND 12"
                Case "Jovem (13-17)"   : sql &= " AND idade BETWEEN 13 AND 17"
                Case "Adulto (18-59)"  : sql &= " AND idade BETWEEN 18 AND 59"
                Case "Idoso (60+)"     : sql &= " AND idade >= 60"
            End Select

            If Not String.IsNullOrWhiteSpace(pesquisa) Then
                sql &= " AND nome LIKE '%" & pesquisa.Trim() & "%'"
            End If
            sql &= " ORDER BY nome"

            Using conn = ConexaoDB.ObterConexao()
                Using da As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvMembros.DataSource = dt
                    lblTotal.Text = "Total de membros apresentados: " & dt.Rows.Count
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar dados: " & ex.Message, "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnFiltrar_Click(sender As Object, e As EventArgs) Handles btnFiltrar.Click
        CarregarDados(cmbGenero.SelectedItem.ToString(),
                      cmbFaixaEtaria.SelectedItem.ToString(),
                      txtPesquisa.Text)
    End Sub

    Private Sub btnLimparFiltro_Click(sender As Object, e As EventArgs) Handles btnLimparFiltro.Click
        cmbGenero.SelectedIndex = 0
        cmbFaixaEtaria.SelectedIndex = 0
        txtPesquisa.Clear()
        CarregarDados()
    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        If dgvMembros.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione um membro para editar.", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        End If
        Dim id As Integer = Convert.ToInt32(dgvMembros.CurrentRow.Cells("ID").Value)
        Dim frm As New FrmCadastro()
        frm.CarregarParaEdicao(id)
        frm.ShowDialog(Me)
        CarregarDados(cmbGenero.SelectedItem.ToString(),
                      cmbFaixaEtaria.SelectedItem.ToString(),
                      txtPesquisa.Text)
    End Sub

    Private Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click
        If dgvMembros.CurrentRow Is Nothing Then Return
        Dim id   = dgvMembros.CurrentRow.Cells("ID").Value
        Dim nome = dgvMembros.CurrentRow.Cells("Nome").Value

        If MessageBox.Show("Excluir o membro '" & nome.ToString() & "'?",
                           "Confirmar exclusao",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Using conn = ConexaoDB.ObterConexao()
                    Dim cmd As New MySqlCommand("DELETE FROM membros WHERE id=@id", conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Membro excluido com sucesso.", "Sucesso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                CarregarDados(cmbGenero.SelectedItem.ToString(),
                              cmbFaixaEtaria.SelectedItem.ToString(),
                              txtPesquisa.Text)
            Catch ex As Exception
                MessageBox.Show("Erro ao excluir: " & ex.Message, "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnFechar_Click(sender As Object, e As EventArgs) Handles btnFechar.Click
        Me.Close()
    End Sub

End Class
