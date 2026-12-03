<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtCliente = New TextBox()
        Me.txtValor = New TextBox()
        Me.btnCadastrar = New Button()
        dgvPedidos = New DataGridView()
        Label1 = New Label()
        Label2 = New Label()
        CType(dgvPedidos, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtCliente
        ' 
        Me.txtCliente.Location = New Point(12, 42)
        Me.txtCliente.Name = "txtCliente"
        Me.txtCliente.Size = New Size(100, 23)
        Me.txtCliente.TabIndex = 0
        ' 
        ' txtValor
        ' 
        Me.txtValor.Location = New Point(118, 42)
        Me.txtValor.Name = "txtValor"
        Me.txtValor.Size = New Size(100, 23)
        Me.txtValor.TabIndex = 1
        ' 
        ' btnCadastrar
        ' 
        Me.btnCadastrar.Location = New Point(52, 71)
        Me.btnCadastrar.Name = "btnCadastrar"
        Me.btnCadastrar.Size = New Size(113, 23)
        Me.btnCadastrar.TabIndex = 2
        Me.btnCadastrar.Text = "Cadastrar Pedido"
        Me.btnCadastrar.UseVisualStyleBackColor = True
        ' 
        ' dgvPedidos
        ' 
        dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPedidos.Location = New Point(12, 114)
        dgvPedidos.Name = "dgvPedidos"
        dgvPedidos.Size = New Size(240, 150)
        dgvPedidos.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 24)
        Label1.Name = "Label1"
        Label1.Size = New Size(44, 15)
        Label1.TabIndex = 4
        Label1.Text = "Cliente"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(118, 24)
        Label2.Name = "Label2"
        Label2.Size = New Size(33, 15)
        Label2.TabIndex = 5
        Label2.Text = "Valor"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(dgvPedidos)
        Controls.Add(Me.btnCadastrar)
        Controls.Add(Me.txtValor)
        Controls.Add(Me.txtCliente)
        Name = "Form1"
        Text = "Form1"
        CType(dgvPedidos, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtCliente As TextBox
    Friend WithEvents txtValor As TextBox
    Friend WithEvents btnCadastrar As Button
    Friend WithEvents dgvPedidos As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label

End Class
