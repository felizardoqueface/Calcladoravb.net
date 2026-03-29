Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' Formulario Principal - Menu de navegacao
' ============================================================
Public Class FrmPrincipal
    Inherits Form

    Private WithEvents btnCadastrar    As New Button()
    Private WithEvents btnLista        As New Button()
    Private WithEvents btnEstatisticas As New Button()
    Private WithEvents btnSair         As New Button()
    Private lblTitulo    As New Label()
    Private lblSubtitulo As New Label()
    Private lblStatus    As New Label()
    Private pnlHeader    As New Panel()
    Private pnlBotoes    As New Panel()

    Public Sub New()
        MyBase.New()
        InicializarComponentes()
    End Sub

    Private Sub InicializarComponentes()
        Me.Text            = "Sistema de Gestao Comunitaria"
        Me.Size            = New Size(520, 520)
        Me.StartPosition   = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox     = False
        Me.BackColor       = Color.WhiteSmoke

        ' Cabecalho
        pnlHeader.Dock      = DockStyle.Top
        pnlHeader.Height    = 130
        pnlHeader.BackColor = Color.FromArgb(0, 102, 153)

        lblTitulo.Text      = "Sistema de Gestao Comunitaria"
        lblTitulo.Font      = New Font("Segoe UI", 17, FontStyle.Bold)
        lblTitulo.ForeColor = Color.White
        lblTitulo.AutoSize  = False
        lblTitulo.Size      = New Size(500, 50)
        lblTitulo.Location  = New Point(10, 18)
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter

        lblSubtitulo.Text      = "Secretaria Comunitaria"
        lblSubtitulo.Font      = New Font("Segoe UI", 11, FontStyle.Italic)
        lblSubtitulo.ForeColor = Color.LightCyan
        lblSubtitulo.AutoSize  = False
        lblSubtitulo.Size      = New Size(500, 30)
        lblSubtitulo.Location  = New Point(10, 72)
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter

        pnlHeader.Controls.Add(lblTitulo)
        pnlHeader.Controls.Add(lblSubtitulo)

        ' Painel de botoes
        pnlBotoes.Location  = New Point(80, 160)
        pnlBotoes.Size      = New Size(340, 300)
        pnlBotoes.BackColor = Color.Transparent

        CriarBotao(btnCadastrar,    "REGISTAR MEMBRO",   Color.FromArgb(0, 153, 76),   0)
        CriarBotao(btnLista,        "LISTA DE MEMBROS",  Color.FromArgb(0, 102, 153),  75)
        CriarBotao(btnEstatisticas, "ESTATISTICAS",      Color.FromArgb(153, 76, 0),   150)
        CriarBotao(btnSair,         "SAIR",              Color.FromArgb(180, 0, 0),    225)

        ' Barra de estado
        lblStatus.Dock      = DockStyle.Bottom
        lblStatus.Height    = 28
        lblStatus.BackColor = Color.FromArgb(220, 220, 220)
        lblStatus.ForeColor = Color.DimGray
        lblStatus.Font      = New Font("Segoe UI", 9)
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        lblStatus.Padding   = New Padding(8, 0, 0, 0)

        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlBotoes)
        Me.Controls.Add(lblStatus)
    End Sub

    Private Sub CriarBotao(btn As Button, texto As String,
                            cor As Color, topo As Integer)
        btn.Text      = texto
        btn.Size      = New Size(340, 58)
        btn.Location  = New Point(0, topo)
        btn.BackColor = cor
        btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font      = New Font("Segoe UI", 12, FontStyle.Bold)
        btn.Cursor    = Cursors.Hand
        pnlBotoes.Controls.Add(btn)
    End Sub

    Private Sub FrmPrincipal_Load(sender As Object, e As EventArgs) Handles Me.Load
        If ConexaoDB.TestarConexao() Then
            lblStatus.Text      = "  Base de dados ligada com sucesso."
            lblStatus.ForeColor = Color.DarkGreen
        Else
            lblStatus.Text      = "  ERRO: Nao foi possivel ligar a base de dados. Verifique ConexaoDB.vb"
            lblStatus.ForeColor = Color.DarkRed
        End If
    End Sub

    Private Sub btnCadastrar_Click(sender As Object, e As EventArgs) Handles btnCadastrar.Click
        Dim frm As New FrmCadastro()
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnLista_Click(sender As Object, e As EventArgs) Handles btnLista.Click
        Dim frm As New FrmLista()
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnEstatisticas_Click(sender As Object, e As EventArgs) Handles btnEstatisticas.Click
        Dim frm As New FrmEstatisticas()
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles btnSair.Click
        If MessageBox.Show("Tem a certeza que deseja sair?", "Confirmar",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

End Class
