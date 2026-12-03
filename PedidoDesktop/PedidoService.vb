Imports System.Net.Http
Imports System.Text
Imports System.Text.Json

Public Class PedidoService
    Private ReadOnly httpClient As New HttpClient()

    Private ReadOnly apiUrl As String = "https://localhost:7241/api/pedidos"

End Class
