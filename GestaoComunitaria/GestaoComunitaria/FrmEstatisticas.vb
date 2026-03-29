Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

' ============================================================
' Formulario de Estatisticas Comunitarias em Tempo Real
' ============================================================
Public Class FrmEstatisticas
    Inherits Form

    Private pnlHeader   As New Panel()
    Private lblTitulo   As New Label()
    Private pnlConteudo As New Panel()
    Private WithEvents btnAtualizar As New Button()
    Private WithEvents btnFechar    As New Button()
    Private WithEvents tmrAuto      As New Timer()
    Private lblUltAtualizacao       As New Label()

    ' Labels de valores dos cartoes
    Private lblPopTotal    As New Label()
    Private lblMediaDom    As New Label()
    Private lblComEscol    As New Label()
    Private lblResidencias As New Label()
    Private lblMasc        As New Label()
    Private lblFem         As New Label()
    Private lblCriancas    As New Label()
    Private lblJovens      As New Label()
    Private lblAdultos     As New Label()
    Private lblIdosos      As New Label()
    Private lblMediaFilhos As New Label()
    Private lblDoencas     As New Label()

    Public Sub New()
        MyBase.New()
        InicializarComponentes()
    End Sub

    Private Sub InicializarComponentes()
        Me.Text            = "Estatisticas Comunitarias"
        Me.Size            = New Size(680, 660)
        Me.StartPosition   = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox     = False
        Me.BackColor       = Color.WhiteSmoke

        ' Cabecalho
        pnlHeader.Dock      = DockStyle.Top
        pnlHeader.Height    = 55
        pnlHeader.BackColor = Color.FromArgb(153, 76, 0)
        lblTitulo.Text      = "ESTATISTICAS COMUNITARIAS EM TEMPO REAL"
        lblTitulo.Font      = New Font("Segoe UI", 12, FontStyle.Bold)
        lblTitulo.ForeColor = Color.White
        lblTitulo.Dock      = DockStyle.Fill
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        pnlHeader.Controls.Add(lblTitulo)
        Me.Controls.Add(pnlHeader)

        ' Painel scrollavel
        pnlConteudo.Location   = New Point(10, 65)
        pnlConteudo.Size       = New Size(648, 530)
        pnlConteudo.AutoScroll = True
        pnlConteudo.BackColor  = Color.White
        pnlConteudo.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(pnlConteudo)

        Dim y As Integer = 15

        ' Seccao dados gerais
        AddSecao("DADOS GERAIS DA POPULACAO", y, pnlConteudo) : y += 38
        AddCartao("Total da Populacao Registada",   lblPopTotal,    10,  y, Color.FromArgb(0, 102, 153),   pnlConteudo)
        AddCartao("Media de Pessoas por Domicilio", lblMediaDom,    334, y, Color.FromArgb(0, 153, 76),    pnlConteudo) : y += 85
        AddCartao("Total com Escolaridade",         lblComEscol,    10,  y, Color.FromArgb(102, 0, 153),   pnlConteudo)
        AddCartao("Total de Residencias",           lblResidencias, 334, y, Color.FromArgb(153, 102, 0),   pnlConteudo) : y += 85

        ' Seccao genero
        AddSecao("DISTRIBUICAO POR GENERO", y, pnlConteudo) : y += 38
        AddCartao("Masculino",  lblMasc, 10,  y, Color.FromArgb(0, 119, 190),  pnlConteudo)
        AddCartao("Feminino",   lblFem,  334, y, Color.FromArgb(200, 0, 100),  pnlConteudo) : y += 85

        ' Seccao faixa etaria
        AddSecao("DISTRIBUICAO POR FAIXA ETARIA", y, pnlConteudo) : y += 38
        AddCartao("Criancas (0-12 anos)",  lblCriancas, 10,  y, Color.FromArgb(0, 160, 120),  pnlConteudo)
        AddCartao("Jovens (13-17 anos)",   lblJovens,   334, y, Color.FromArgb(200, 130, 0),  pnlConteudo) : y += 85
        AddCartao("Adultos (18-59 anos)",  lblAdultos,  10,  y, Color.FromArgb(80, 80, 160),  pnlConteudo)
        AddCartao("Idosos (60+ anos)",     lblIdosos,   334, y, Color.FromArgb(120, 60, 0),   pnlConteudo) : y += 85

        ' Seccao familia e saude
        AddSecao("FAMILIA E SAUDE", y, pnlConteudo) : y += 38
        AddCartao("Media de Filhos por Familia",     lblMediaFilhos, 10,  y, Color.FromArgb(0, 130, 80),   pnlConteudo)
        AddCartao("Pessoas com Doencas Especiais",   lblDoencas,     334, y, Color.FromArgb(180, 30, 30),  pnlConteudo) : y += 85

        ' Ultima actualizacao
        lblUltAtualizacao.Location  = New Point(10, y + 5)
        lblUltAtualizacao.Size      = New Size(620, 20)
        lblUltAtualizacao.Font      = New Font("Segoe UI", 8, FontStyle.Italic)
        lblUltAtualizacao.ForeColor = Color.Gray
        pnlConteudo.Controls.Add(lblUltAtualizacao)

        ' Botoes de rodape
        SetupBotao(btnAtualizar, "ATUALIZAR", Color.FromArgb(0, 153, 76),   10,  600)
        SetupBotao(btnFechar,    "FECHAR",    Color.FromArgb(180, 0, 0),    535, 600)

        ' Timer automatico (30 segundos)
        tmrAuto.Interval = 30000
        tmrAuto.Start()
    End Sub

    Private Sub AddSecao(titulo As String, y As Integer, pai As Control)
        Dim lbl As New Label()
        lbl.Text = titulo : lbl.Location = New Point(10, y)
        lbl.Size = New Size(620, 28) : lbl.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lbl.ForeColor = Color.FromArgb(50, 50, 50)
        lbl.BackColor = Color.FromArgb(230, 235, 245)
        lbl.TextAlign = ContentAlignment.MiddleLeft
        lbl.Padding   = New Padding(6, 0, 0, 0)
        pai.Controls.Add(lbl)
    End Sub

    Private Sub AddCartao(titulo As String, lblValor As Label,
                           x As Integer, y As Integer,
                           cor As Color, pai As Control)
        Dim pnl As New Panel()
        pnl.Location  = New Point(x, y)
        pnl.Size      = New Size(304, 74)
        pnl.BackColor = cor

        Dim lblTit As New Label()
        lblTit.Text      = titulo
        lblTit.Font      = New Font("Segoe UI", 9)
        lblTit.ForeColor = Color.FromArgb(220, 255, 220)
        lblTit.Location  = New Point(8, 6)
        lblTit.Size      = New Size(288, 20)
        pnl.Controls.Add(lblTit)

        lblValor.Text      = "..."
        lblValor.Font      = New Font("Segoe UI", 22, FontStyle.Bold)
        lblValor.ForeColor = Color.White
        lblValor.Location  = New Point(8, 28)
        lblValor.Size      = New Size(288, 38)
        pnl.Controls.Add(lblValor)

        pai.Controls.Add(pnl)
    End Sub

    Private Sub SetupBotao(btn As Button, texto As String,
                            cor As Color, x As Integer, y As Integer)
        btn.Text = texto : btn.Location = New Point(x, y) : btn.Size = New Size(130, 38)
        btn.BackColor = cor : btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat : btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold) : btn.Cursor = Cursors.Hand
        Me.Controls.Add(btn)
    End Sub

    Private Sub CarregarEstatisticas()
        Try
            Using conn = ConexaoDB.ObterConexao()
                lblPopTotal.Text    = Escalar("SELECT COUNT(*) FROM membros", conn)
                lblResidencias.Text = Escalar("SELECT COUNT(DISTINCT residencia) FROM membros", conn)

                Dim pop As Double = CDbl(Escalar("SELECT COUNT(*) FROM membros", conn))
                Dim res As Double = CDbl(Escalar("SELECT COUNT(DISTINCT residencia) FROM membros", conn))
                lblMediaDom.Text = If(res > 0, Math.Round(pop / res, 1).ToString("F1"), "0")

                lblComEscol.Text = Escalar(
                    "SELECT COUNT(*) FROM membros WHERE escolaridade <> 'Sem Escolaridade'", conn)

                lblMasc.Text = Escalar("SELECT COUNT(*) FROM membros WHERE genero='Masculino'", conn)
                lblFem.Text  = Escalar("SELECT COUNT(*) FROM membros WHERE genero='Feminino'", conn)

                Dim mf As Double = CDbl(Escalar("SELECT IFNULL(AVG(num_filhos),0) FROM membros", conn))
                lblMediaFilhos.Text = Math.Round(mf, 1).ToString("F1")

                lblDoencas.Text  = Escalar("SELECT COUNT(*) FROM membros WHERE doenca_especial <> 'Nenhuma'", conn)
                lblCriancas.Text = Escalar("SELECT COUNT(*) FROM membros WHERE idade BETWEEN 0  AND 12", conn)
                lblJovens.Text   = Escalar("SELECT COUNT(*) FROM membros WHERE idade BETWEEN 13 AND 17", conn)
                lblAdultos.Text  = Escalar("SELECT COUNT(*) FROM membros WHERE idade BETWEEN 18 AND 59", conn)
                lblIdosos.Text   = Escalar("SELECT COUNT(*) FROM membros WHERE idade >= 60",              conn)
            End Using
            lblUltAtualizacao.Text = "Ultima actualizacao: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar estatisticas: " & ex.Message, "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function Escalar(sql As String, conn As MySqlConnection) As String
        Using cmd As New MySqlCommand(sql, conn)
            Dim resultado = cmd.ExecuteScalar()
            Return If(resultado IsNot Nothing, resultado.ToString(), "0")
        End Using
    End Function

    Private Sub FrmEstatisticas_Load(sender As Object, e As EventArgs) Handles Me.Load
        CarregarEstatisticas()
    End Sub

    Private Sub tmrAuto_Tick(sender As Object, e As EventArgs) Handles tmrAuto.Tick
        CarregarEstatisticas()
    End Sub

    Private Sub btnAtualizar_Click(sender As Object, e As EventArgs) Handles btnAtualizar.Click
        CarregarEstatisticas()
    End Sub

    Private Sub btnFechar_Click(sender As Object, e As EventArgs) Handles btnFechar.Click
        tmrAuto.Stop()
        Me.Close()
    End Sub

End Class
