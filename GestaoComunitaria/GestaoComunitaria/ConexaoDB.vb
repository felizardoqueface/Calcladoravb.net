Imports MySql.Data.MySqlClient

' ============================================================
' Modulo: ConexaoDB.vb
' Descricao: Gere a ligacao a base de dados MySQL
' ============================================================
Public Module ConexaoDB

    ' ---- Altere aqui as suas credenciais MySQL ----
    Private Const SERVIDOR   As String = "localhost"
    Private Const PORTA      As String = "3306"
    Private Const BASE_DADOS As String = "gestao_comunitaria"
    Private Const UTILIZADOR As String = "root"
    Private Const PASSWORD   As String = ""
    ' -----------------------------------------------

    Private connStr As String =
        "Server=" & SERVIDOR & ";Port=" & PORTA &
        ";Database=" & BASE_DADOS &
        ";Uid=" & UTILIZADOR & ";Pwd=" & PASSWORD & ";CharSet=utf8mb4;"

    Public Function ObterConexao() As MySqlConnection
        Dim conn As New MySqlConnection(connStr)
        conn.Open()
        Return conn
    End Function

    Public Function TestarConexao() As Boolean
        Try
            Using conn = ObterConexao()
                Return conn.State = ConnectionState.Open
            End Using
        Catch
            Return False
        End Try
    End Function

End Module
