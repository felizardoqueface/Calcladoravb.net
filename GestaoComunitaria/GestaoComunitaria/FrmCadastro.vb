Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

' ============================================================
' Formulario de Cadastro e Edicao de Membros
' ============================================================
Public Class FrmCadastro
    Inherits Form

    Private WithEvents txtNome         As New TextBox()
    Private WithEvents txtIdade        As New TextBox()
    Private WithEvents txtFilhos       As New TextBox()
    Private WithEvents txtResidencia   As New TextBox()
    Private WithEvents txtTelefone     As New TextBox()
    Private WithEvents txtDoenca       As New TextBox()
    Private WithEvents cmbGenero       As New ComboBox()
    Private WithEvents cmbEscolaridade As New ComboBox()
    Private WithEvents chkDoenca       As New CheckBox()
    Private WithEvents btnSalvar       As New Button()
    Private WithEvents btnLimpar       As New Button()
    Private WithEvents btnFechar       As New Button()
    Private pnlHeader As New Panel()
    Private lblTitulo As New Label()

    Private _idEdicao As Integer = -1

    Public Sub New()
        MyBase.New()
        InicializarComponentes()
    End Sub

    Public Sub CarregarParaEdicao(id As Integer)
        _idEdicao           = id
        lblTitulo.Text      = "EDITAR MEMBRO"
        pnlHeader.BackColor = Color.FromArgb(0, 102, 153)
        btnSalvar.Text      = "ACTUALIZAR"
        Try
            Using conn = ConexaoDB.ObterConexao()
                Using cmd As New MySqlCommand("SELECT * FROM membros WHERE id=@id", conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using dr = cmd.ExecuteReader()
                        If dr.Read() Then
                            txtNome.Text         = dr("nome").ToString()
                            txtIdade.Text        = dr("idade").ToString()
                            txtFilhos.Text       = dr("num_filhos").ToString()
                            txtResidencia.Text   = dr("residencia").ToString()
                            txtTelefone.Text     = dr("telefone").ToString()
                            cmbGenero.Text       = dr("genero").ToString()
                            cmbEscolaridade.Text = dr("escolaridade").ToString()
                            Dim doenca = dr("doenca_especial").ToString()
                            If doenca <> "Nenhuma" Then
                                chkDoenca.Checked = True
                                txtDoenca.Text    = doenca
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar: " & ex.Message, "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InicializarComponentes()
        Me.Text            = "Registar Membro da Comunidade"
        Me.Size            = New Size(560, 620)
        Me.StartPosition   = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox     = False
        Me.BackColor       = Color.WhiteSmoke

        pnlHeader.Dock      = DockStyle.Top
        pnlHeader.Height    = 60
        pnlHeader.BackColor = Color.FromArgb(0, 153, 76)
        lblTitulo.Text      = "REGISTAR NOVO MEMBRO"
        lblTitulo.Font      = New Font("Segoe UI", 14, FontStyle.Bold)
        lblTitulo.ForeColor = Color.White
        lblTitulo.Dock      = DockStyle.Fill
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        pnlHeader.Controls.Add(lblTitulo)
        Me.Controls.Add(pnlHeader)

        Dim y As Integer = 80

        AddLabel("Nome completo: *", 10, y)
        SetupTextBox(txtNome, 200, y, 330) : y += 42

        AddLabel("Idade (anos): *", 10, y)
        SetupTextBox(txtIdade, 200, y, 100) : y += 42

        AddLabel("Genero: *", 10, y)
        cmbGenero.Items.AddRange({"Masculino", "Feminino"})
        cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGenero.Location = New Point(200, y)
        cmbGenero.Size     = New Size(150, 28)
        cmbGenero.Font     = New Font("Segoe UI", 10)
        Me.Controls.Add(cmbGenero) : y += 42

        AddLabel("Escolaridade: *", 10, y)
        cmbEscolaridade.Items.AddRange({"Sem Escolaridade", "Ensino Primario",
                                        "Ensino Secundario", "Licenciatura",
                                        "Mestrado", "Doutoramento"})
        cmbEscolaridade.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEscolaridade.Location = New Point(200, y)
        cmbEscolaridade.Size     = New Size(200, 28)
        cmbEscolaridade.Font     = New Font("Segoe UI", 10)
        Me.Controls.Add(cmbEscolaridade) : y += 42

        AddLabel("Num. de filhos: *", 10, y)
        SetupTextBox(txtFilhos, 200, y, 80) : y += 42

        AddLabel("Residencia: *", 10, y)
        SetupTextBox(txtResidencia, 200, y, 330) : y += 42

        AddLabel("Telefone:", 10, y)
        SetupTextBox(txtTelefone, 200, y, 150) : y += 42

        chkDoenca.Text     = "Possui doenca especial?"
        chkDoenca.Location = New Point(10, y)
        chkDoenca.Size     = New Size(210, 26)
        chkDoenca.Font     = New Font("Segoe UI", 10)
        Me.Controls.Add(chkDoenca)

        txtDoenca.PlaceholderText = "Descreva a doenca..."
        SetupTextBox(txtDoenca, 230, y, 300)
        txtDoenca.Enabled = False : y += 48

        SetupBotao(btnSalvar, "SALVAR",   Color.FromArgb(0, 153, 76),   10,  y)
        SetupBotao(btnLimpar, "LIMPAR",   Color.FromArgb(153, 102, 0),  185, y)
        SetupBotao(btnFechar, "FECHAR",   Color.FromArgb(180, 0, 0),    360, y)
    End Sub

    Private Sub AddLabel(texto As String, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = texto : lbl.Location = New Point(x, y + 4)
        lbl.Size = New Size(185, 22) : lbl.Font = New Font("Segoe UI", 10)
        lbl.ForeColor = Color.DimGray
        Me.Controls.Add(lbl)
    End Sub

    Private Sub SetupTextBox(txt As TextBox, x As Integer, y As Integer, w As Integer)
        txt.Location = New Point(x, y) : txt.Size = New Size(w, 28)
        txt.Font = New Font("Segoe UI", 10)
        Me.Controls.Add(txt)
    End Sub

    Private Sub SetupBotao(btn As Button, texto As String,
                            cor As Color, x As Integer, y As Integer)
        btn.Text = texto : btn.Location = New Point(x, y)
        btn.Size = New Size(160, 44)
        btn.BackColor = cor : btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        Me.Controls.Add(btn)
    End Sub

    Private Sub chkDoenca_CheckedChanged(sender As Object, e As EventArgs) Handles chkDoenca.CheckedChanged
        txtDoenca.Enabled = chkDoenca.Checked
        If Not chkDoenca.Checked Then txtDoenca.Clear()
    End Sub

    Private Sub btnSalvar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click
        If String.IsNullOrWhiteSpace(txtNome.Text) OrElse
           String.IsNullOrWhiteSpace(txtIdade.Text) OrElse
           cmbGenero.SelectedIndex = -1 OrElse
           cmbEscolaridade.SelectedIndex = -1 OrElse
           String.IsNullOrWhiteSpace(txtFilhos.Text) OrElse
           String.IsNullOrWhiteSpace(txtResidencia.Text) Then
            MessageBox.Show("Preencha todos os campos obrigatorios (*).",
                            "Campos em falta", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idade, filhos As Integer
        If Not Integer.TryParse(txtIdade.Text, idade) OrElse idade < 0 OrElse idade > 120 Then
            MessageBox.Show("Idade invalida (0-120).", "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        End If
        If Not Integer.TryParse(txtFilhos.Text, filhos) OrElse filhos < 0 Then
            MessageBox.Show("Numero de filhos invalido.", "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        End If

        Dim doenca As String = If(chkDoenca.Checked AndAlso
                                  Not String.IsNullOrWhiteSpace(txtDoenca.Text),
                                  txtDoenca.Text.Trim(), "Nenhuma")
        Try
            Using conn = ConexaoDB.ObterConexao()
                Dim sql As String
                If _idEdicao = -1 Then
                    sql = "INSERT INTO membros (nome,idade,genero,escolaridade," &
                          "num_filhos,doenca_especial,residencia,telefone) " &
                          "VALUES (@nome,@idade,@genero,@escol,@filhos,@doenca,@res,@tel)"
                Else
                    sql = "UPDATE membros SET nome=@nome,idade=@idade,genero=@genero," &
                          "escolaridade=@escol,num_filhos=@filhos,doenca_especial=@doenca," &
                          "residencia=@res,telefone=@tel WHERE id=@id"
                End If
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nome",   txtNome.Text.Trim())
                    cmd.Parameters.AddWithValue("@idade",  idade)
                    cmd.Parameters.AddWithValue("@genero", cmbGenero.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@escol",  cmbEscolaridade.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@filhos", filhos)
                    cmd.Parameters.AddWithValue("@doenca", doenca)
                    cmd.Parameters.AddWithValue("@res",    txtResidencia.Text.Trim())
                    cmd.Parameters.AddWithValue("@tel",    txtTelefone.Text.Trim())
                    If _idEdicao > -1 Then
                        cmd.Parameters.AddWithValue("@id", _idEdicao)
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show(If(_idEdicao = -1, "Membro registado com sucesso!",
                                               "Membro actualizado com sucesso!"),
                            "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            If _idEdicao > -1 Then
                Me.Close()
            Else
                LimparCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao salvar: " & ex.Message, "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLimpar_Click(sender As Object, e As EventArgs) Handles btnLimpar.Click
        LimparCampos()
    End Sub

    Private Sub btnFechar_Click(sender As Object, e As EventArgs) Handles btnFechar.Click
        Me.Close()
    End Sub

    Private Sub LimparCampos()
        txtNome.Clear() : txtIdade.Clear() : txtFilhos.Clear()
        txtResidencia.Clear() : txtTelefone.Clear() : txtDoenca.Clear()
        cmbGenero.SelectedIndex = -1
        cmbEscolaridade.SelectedIndex = -1
        chkDoenca.Checked = False
        txtNome.Focus()
    End Sub

End Class
