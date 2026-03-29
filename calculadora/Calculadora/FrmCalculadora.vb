Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' Calculadora VB.net – Windows Forms
' Disciplina: Programação Visual – Universidade Licungo
' ============================================================
Public Class FrmCalculadora
    Inherits Form

    ' ── Display ──────────────────────────────────────────────
    Private lblDisplay      As New Label()   ' número actual
    Private lblHistorico    As New Label()   ' linha de histórico (ex: 5 + 3 =)

    ' ── Estado interno ───────────────────────────────────────
    Private _valorAnterior  As Double = 0    ' primeiro operando
    Private _operacao       As String = ""   ' operador pendente (+, -, ×, ÷)
    Private _novoNumero     As Boolean = True ' próximo dígito começa número novo?
    Private _resultado      As Boolean = False ' acabou de calcular com "="?

    ' ── Cores ────────────────────────────────────────────────
    Private ReadOnly CorFundo     As Color = Color.FromArgb(28, 28, 28)
    Private ReadOnly CorDisplay   As Color = Color.FromArgb(28, 28, 28)
    Private ReadOnly CorNumero    As Color = Color.FromArgb(50, 50, 50)
    Private ReadOnly CorOperador  As Color = Color.FromArgb(255, 149, 0)   ' laranja
    Private ReadOnly CorIgual     As Color = Color.FromArgb(255, 149, 0)
    Private ReadOnly CorEspecial  As Color = Color.FromArgb(80, 80, 80)    ' cinza médio
    Private ReadOnly CorTexto     As Color = Color.White

    ' ──────────────────────────────────────────────────────────
    Public Sub New()
        InicializarJanela()
        InicializarDisplay()
        InicializarBotoes()
    End Sub

    ' ══════════════════════════════════════════════════════════
    ' JANELA
    ' ══════════════════════════════════════════════════════════
    Private Sub InicializarJanela()
        Me.Text            = "Calculadora"
        Me.Size            = New Size(340, 520)
        Me.MinimumSize     = Me.Size
        Me.MaximumSize     = Me.Size
        Me.StartPosition   = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox     = False
        Me.BackColor       = CorFundo
        Me.Font            = New Font("Segoe UI", 11)
    End Sub

    ' ══════════════════════════════════════════════════════════
    ' DISPLAY
    ' ══════════════════════════════════════════════════════════
    Private Sub InicializarDisplay()
        ' Painel do display
        Dim pnl As New Panel()
        pnl.Location  = New Point(0, 0)
        pnl.Size      = New Size(340, 120)
        pnl.BackColor = CorDisplay

        ' Linha de histórico (ex: "12 + 5 =")
        lblHistorico.AutoSize  = False
        lblHistorico.Size      = New Size(320, 30)
        lblHistorico.Location  = New Point(10, 15)
        lblHistorico.ForeColor = Color.Gray
        lblHistorico.Font      = New Font("Segoe UI", 13)
        lblHistorico.TextAlign = ContentAlignment.MiddleRight
        lblHistorico.Text      = ""
        pnl.Controls.Add(lblHistorico)

        ' Número principal
        lblDisplay.AutoSize  = False
        lblDisplay.Size      = New Size(320, 60)
        lblDisplay.Location  = New Point(10, 48)
        lblDisplay.ForeColor = CorTexto
        lblDisplay.Font      = New Font("Segoe UI", 36, FontStyle.Bold)
        lblDisplay.TextAlign = ContentAlignment.MiddleRight
        lblDisplay.Text      = "0"
        pnl.Controls.Add(lblDisplay)

        Me.Controls.Add(pnl)
    End Sub

    ' ══════════════════════════════════════════════════════════
    ' BOTÕES
    ' Layout 4 colunas × 5 linhas (igual à imagem do enunciado)
    ' ══════════════════════════════════════════════════════════
    Private Sub InicializarBotoes()
        Dim margem   As Integer = 8
        Dim tamanho  As Integer = 72   ' largura = altura de cada botão
        Dim esquerda As Integer = 8    ' x inicial
        Dim topo     As Integer = 128  ' y inicial (abaixo do display)

        ' Definição: texto, linha, coluna, cor, largura em colunas
        Dim botoes(,) As Object = {
            {"CE", 0, 0, CorEspecial, 1},
            {"C",  0, 1, CorEspecial, 1},
            {"⌫",  0, 2, CorEspecial, 1},
            {"÷",  0, 3, CorOperador, 1},
            {"7",  1, 0, CorNumero,   1},
            {"8",  1, 1, CorNumero,   1},
            {"9",  1, 2, CorNumero,   1},
            {"×",  1, 3, CorOperador, 1},
            {"4",  2, 0, CorNumero,   1},
            {"5",  2, 1, CorNumero,   1},
            {"6",  2, 2, CorNumero,   1},
            {"-",  2, 3, CorOperador, 1},
            {"1",  3, 0, CorNumero,   1},
            {"2",  3, 1, CorNumero,   1},
            {"3",  3, 2, CorNumero,   1},
            {"+",  3, 3, CorOperador, 1},
            {"+/-",4, 0, CorEspecial, 1},
            {"0",  4, 1, CorNumero,   1},
            {",",  4, 2, CorNumero,   1},
            {"=",  4, 3, CorIgual,    1}
        }

        Dim passo As Integer = tamanho + margem   ' passo entre botões

        For i As Integer = 0 To botoes.GetUpperBound(0)
            Dim texto  As String  = botoes(i, 0).ToString()
            Dim linha  As Integer = CInt(botoes(i, 1))
            Dim coluna As Integer = CInt(botoes(i, 2))
            Dim cor    As Color   = CType(botoes(i, 3), Color)
            Dim ncols  As Integer = CInt(botoes(i, 4))

            Dim btn As New Button()
            btn.Text      = texto
            btn.Tag       = texto
            btn.BackColor = cor
            btn.ForeColor = CorTexto
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize      = 0
            btn.FlatAppearance.MouseOverBackColor  = DesclararCor(cor, 30)
            btn.FlatAppearance.MouseDownBackColor  = DesclararCor(cor, -20)
            btn.Font      = New Font("Segoe UI", 16, FontStyle.Bold)
            btn.Cursor    = Cursors.Hand
            btn.Size      = New Size(ncols * tamanho + (ncols - 1) * margem, tamanho)
            btn.Location  = New Point(esquerda + coluna * passo,
                                      topo     + linha  * passo)
            AddHandler btn.Click, AddressOf BotaoClick
            Me.Controls.Add(btn)
        Next
    End Sub

    ' Clareia ou escurece uma cor para efeito hover
    Private Function DesclararCor(c As Color, delta As Integer) As Color
        Return Color.FromArgb(
            Math.Max(0, Math.Min(255, c.R + delta)),
            Math.Max(0, Math.Min(255, c.G + delta)),
            Math.Max(0, Math.Min(255, c.B + delta)))
    End Function

    ' ══════════════════════════════════════════════════════════
    ' HANDLER DE CLIQUE (único para todos os botões)
    ' ══════════════════════════════════════════════════════════
    Private Sub BotaoClick(sender As Object, e As EventArgs)
        Dim tecla As String = CType(sender, Button).Tag.ToString()
        Select Case tecla
            Case "0" To "9"     : PressionarDigito(tecla)
            Case ","            : PressionarVirgula()
            Case "+", "-", "×", "÷" : PressionarOperador(tecla)
            Case "="            : Calcular()
            Case "C"            : Limpar()
            Case "CE"           : LimparEntrada()
            Case "⌫"            : Apagar()
            Case "+/-"          : InverterSinal()
        End Select
        AjustarTamanhoFonte()
    End Sub

    ' ══════════════════════════════════════════════════════════
    ' LÓGICA DA CALCULADORA
    ' ══════════════════════════════════════════════════════════

    ''' <summary>Adiciona um dígito ao display.</summary>
    Private Sub PressionarDigito(digito As String)
        If _novoNumero OrElse _resultado Then
            lblDisplay.Text = digito
            _novoNumero = False
            _resultado  = False
        Else
            ' Limita a 15 dígitos para não transbordar o display
            If lblDisplay.Text.Replace("-", "").Length < 15 Then
                If lblDisplay.Text = "0" Then
                    lblDisplay.Text = digito
                Else
                    lblDisplay.Text &= digito
                End If
            End If
        End If
    End Sub

    ''' <summary>Adiciona o separador decimal.</summary>
    Private Sub PressionarVirgula()
        If _resultado Then
            lblDisplay.Text = "0,"
            _resultado  = False
            _novoNumero = False
            Return
        End If
        If _novoNumero Then
            lblDisplay.Text = "0,"
            _novoNumero = False
            Return
        End If
        If Not lblDisplay.Text.Contains(",") Then
            lblDisplay.Text &= ","
        End If
    End Sub

    ''' <summary>Regista o operador e guarda o valor actual.</summary>
    Private Sub PressionarOperador(op As String)
        ' Se já há operação pendente, calcula antes de registar o novo operador
        If _operacao <> "" AndAlso Not _novoNumero Then
            Calcular(False)
        End If
        _valorAnterior = ObterValorDisplay()
        _operacao      = op
        _novoNumero    = True
        _resultado     = False
        lblHistorico.Text = FormatarNumero(_valorAnterior) & " " & op
    End Sub

    ''' <summary>Executa o cálculo.</summary>
    ''' <param name="mostrarHistorico">Se True, escreve o histórico completo.</param>
    Private Sub Calcular(Optional mostrarHistorico As Boolean = True)
        If _operacao = "" Then Return

        Dim valorActual As Double = ObterValorDisplay()
        Dim resultado   As Double

        ' Trata divisão por zero
        If _operacao = "÷" AndAlso valorActual = 0 Then
            lblDisplay.Text   = "Erro: div/0"
            lblHistorico.Text = ""
            _operacao      = ""
            _novoNumero    = True
            _resultado     = True
            Return
        End If

        Select Case _operacao
            Case "+" : resultado = _valorAnterior + valorActual
            Case "-" : resultado = _valorAnterior - valorActual
            Case "×" : resultado = _valorAnterior * valorActual
            Case "÷" : resultado = _valorAnterior / valorActual
            Case Else : resultado = valorActual
        End Select

        If mostrarHistorico Then
            lblHistorico.Text = FormatarNumero(_valorAnterior) & " " & _operacao &
                                " " & FormatarNumero(valorActual) & " ="
        End If

        MostrarNoDisplay(resultado)
        _valorAnterior = resultado
        _operacao      = ""
        _novoNumero    = True
        _resultado     = True
    End Sub

    ''' <summary>Limpa tudo (equivalente a Reset total).</summary>
    Private Sub Limpar()
        lblDisplay.Text   = "0"
        lblHistorico.Text = ""
        _valorAnterior    = 0
        _operacao         = ""
        _novoNumero       = True
        _resultado        = False
    End Sub

    ''' <summary>Limpa apenas a entrada actual (CE).</summary>
    Private Sub LimparEntrada()
        lblDisplay.Text = "0"
        _novoNumero     = True
    End Sub

    ''' <summary>Apaga o último dígito (⌫).</summary>
    Private Sub Apagar()
        If _resultado OrElse _novoNumero Then Return
        Dim txt As String = lblDisplay.Text
        If txt.Length <= 1 OrElse (txt.Length = 2 AndAlso txt.StartsWith("-")) Then
            lblDisplay.Text = "0"
            _novoNumero     = True
        Else
            lblDisplay.Text = txt.Substring(0, txt.Length - 1)
        End If
    End Sub

    ''' <summary>Inverte o sinal do número actual.</summary>
    Private Sub InverterSinal()
        Dim v As Double = ObterValorDisplay()
        If v <> 0 Then MostrarNoDisplay(-v)
    End Sub

    ' ══════════════════════════════════════════════════════════
    ' AUXILIARES
    ' ══════════════════════════════════════════════════════════

    ''' <summary>Lê o valor numérico do display.</summary>
    Private Function ObterValorDisplay() As Double
        Dim txt As String = lblDisplay.Text.Replace(",", ".")
        Dim v As Double
        If Double.TryParse(txt, System.Globalization.NumberStyles.Any,
                           System.Globalization.CultureInfo.InvariantCulture, v) Then
            Return v
        End If
        Return 0
    End Function

    ''' <summary>Escreve um Double no display, formatado.</summary>
    Private Sub MostrarNoDisplay(valor As Double)
        lblDisplay.Text = FormatarNumero(valor)
    End Sub

    ''' <summary>Converte Double para texto sem notação científica, com vírgula decimal.</summary>
    Private Function FormatarNumero(valor As Double) As String
        ' Se é inteiro, não mostra casas decimais
        If valor = Math.Truncate(valor) AndAlso Math.Abs(valor) < 1.0E+15 Then
            Return CStr(CLng(valor))
        End If
        ' Até 10 casas decimais significativas, sem zeros à direita
        Dim s As String = valor.ToString("G10",
                          System.Globalization.CultureInfo.InvariantCulture)
        Return s.Replace(".", ",")
    End Function

    ''' <summary>Ajusta o tamanho da fonte do display conforme o comprimento do texto.</summary>
    Private Sub AjustarTamanhoFonte()
        Dim n As Integer = lblDisplay.Text.Length
        Dim tamanho As Single
        If n <= 6 Then
            tamanho = 36
        ElseIf n <= 9 Then
            tamanho = 28
        ElseIf n <= 12 Then
            tamanho = 22
        Else
            tamanho = 17
        End If
        lblDisplay.Font = New Font("Segoe UI", tamanho, FontStyle.Bold)
    End Sub

    ' ══════════════════════════════════════════════════════════
    ' SUPORTE AO TECLADO
    ' ══════════════════════════════════════════════════════════
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message,
                                               keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.D0 To Keys.D9
                PressionarDigito(CStr(keyData - Keys.D0))
            Case Keys.NumPad0 To Keys.NumPad9
                PressionarDigito(CStr(keyData - Keys.NumPad0))
            Case Keys.Add, Keys.Oemplus When (keyData And Keys.Shift) <> 0
                PressionarOperador("+")
            Case Keys.Subtract, Keys.OemMinus
                PressionarOperador("-")
            Case Keys.Multiply
                PressionarOperador("×")
            Case Keys.Divide, Keys.OemQuestion
                PressionarOperador("÷")
            Case Keys.Enter, Keys.Return
                Calcular()
            Case Keys.Escape
                Limpar()
            Case Keys.Back
                Apagar()
            Case Keys.Decimal, Keys.OemComma, Keys.OemPeriod
                PressionarVirgula()
            Case Else
                Return MyBase.ProcessCmdKey(msg, keyData)
        End Select
        AjustarTamanhoFonte()
        Return True
    End Function

End Class
