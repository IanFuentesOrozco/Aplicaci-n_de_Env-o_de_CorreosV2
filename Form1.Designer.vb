<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEnviarCorreo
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
        txtPara = New TextBox()
        lblPara = New Label()
        lblCOO = New Label()
        lblAsunto = New Label()
        lblCuerpo = New Label()
        lblAdjuntos = New Label()
        txtCCO = New TextBox()
        txtAsunto = New TextBox()
        txtCuerpo = New TextBox()
        lstAdjuntos = New ListBox()
        btnAgregarAdjunto = New Button()
        btnQuitarAdjunto = New Button()
        ofdAdjuntos = New OpenFileDialog()
        lblEstado = New Label()
        btnEnviar = New Button()
        btnCerrar = New Button()
        pbEnvio = New ProgressBar()
        SuspendLayout()
        ' 
        ' txtPara
        ' 
        txtPara.Location = New Point(181, 25)
        txtPara.Name = "txtPara"
        txtPara.Size = New Size(607, 31)
        txtPara.TabIndex = 0
        ' 
        ' lblPara
        ' 
        lblPara.AutoSize = True
        lblPara.Location = New Point(12, 28)
        lblPara.Name = "lblPara"
        lblPara.Size = New Size(77, 25)
        lblPara.TabIndex = 1
        lblPara.Text = "Enviar a:"
        ' 
        ' lblCOO
        ' 
        lblCOO.AutoSize = True
        lblCOO.Location = New Point(12, 66)
        lblCOO.Name = "lblCOO"
        lblCOO.Size = New Size(163, 25)
        lblCOO.TabIndex = 2
        lblCOO.Text = "CCO (copia oculta):"
        ' 
        ' lblAsunto
        ' 
        lblAsunto.AutoSize = True
        lblAsunto.Location = New Point(12, 104)
        lblAsunto.Name = "lblAsunto"
        lblAsunto.Size = New Size(73, 25)
        lblAsunto.TabIndex = 3
        lblAsunto.Text = "Asunto:"
        ' 
        ' lblCuerpo
        ' 
        lblCuerpo.AutoSize = True
        lblCuerpo.Location = New Point(12, 141)
        lblCuerpo.Name = "lblCuerpo"
        lblCuerpo.Size = New Size(159, 25)
        lblCuerpo.TabIndex = 4
        lblCuerpo.Text = "Cuerpo del correo:"
        ' 
        ' lblAdjuntos
        ' 
        lblAdjuntos.AutoSize = True
        lblAdjuntos.Location = New Point(12, 242)
        lblAdjuntos.Name = "lblAdjuntos"
        lblAdjuntos.Size = New Size(158, 25)
        lblAdjuntos.TabIndex = 5
        lblAdjuntos.Text = "Archivos adjuntos:"
        ' 
        ' txtCCO
        ' 
        txtCCO.Location = New Point(181, 66)
        txtCCO.Name = "txtCCO"
        txtCCO.Size = New Size(607, 31)
        txtCCO.TabIndex = 6
        ' 
        ' txtAsunto
        ' 
        txtAsunto.Location = New Point(181, 104)
        txtAsunto.Name = "txtAsunto"
        txtAsunto.Size = New Size(607, 31)
        txtAsunto.TabIndex = 7
        ' 
        ' txtCuerpo
        ' 
        txtCuerpo.Location = New Point(181, 141)
        txtCuerpo.Multiline = True
        txtCuerpo.Name = "txtCuerpo"
        txtCuerpo.ScrollBars = ScrollBars.Vertical
        txtCuerpo.Size = New Size(607, 95)
        txtCuerpo.TabIndex = 8
        ' 
        ' lstAdjuntos
        ' 
        lstAdjuntos.FormattingEnabled = True
        lstAdjuntos.Location = New Point(181, 242)
        lstAdjuntos.Name = "lstAdjuntos"
        lstAdjuntos.Size = New Size(489, 129)
        lstAdjuntos.TabIndex = 9
        ' 
        ' btnAgregarAdjunto
        ' 
        btnAgregarAdjunto.Location = New Point(676, 242)
        btnAgregarAdjunto.Name = "btnAgregarAdjunto"
        btnAgregarAdjunto.Size = New Size(112, 34)
        btnAgregarAdjunto.TabIndex = 10
        btnAgregarAdjunto.Text = "Agregar..."
        btnAgregarAdjunto.UseVisualStyleBackColor = True
        ' 
        ' btnQuitarAdjunto
        ' 
        btnQuitarAdjunto.Location = New Point(676, 282)
        btnQuitarAdjunto.Name = "btnQuitarAdjunto"
        btnQuitarAdjunto.Size = New Size(112, 34)
        btnQuitarAdjunto.TabIndex = 11
        btnQuitarAdjunto.Text = "Quitar"
        btnQuitarAdjunto.UseVisualStyleBackColor = True
        ' 
        ' ofdAdjuntos
        ' 
        ofdAdjuntos.FileName = "OpenFileDialog1"
        ofdAdjuntos.Multiselect = True
        ' 
        ' lblEstado
        ' 
        lblEstado.AutoSize = True
        lblEstado.ForeColor = Color.DarkBlue
        lblEstado.Location = New Point(12, 414)
        lblEstado.Name = "lblEstado"
        lblEstado.Size = New Size(293, 25)
        lblEstado.TabIndex = 15
        lblEstado.Text = "Enviando correo, por favor espere..."
        ' 
        ' btnEnviar
        ' 
        btnEnviar.BackColor = Color.LightGreen
        btnEnviar.Location = New Point(558, 404)
        btnEnviar.Name = "btnEnviar"
        btnEnviar.Size = New Size(112, 34)
        btnEnviar.TabIndex = 16
        btnEnviar.Text = "Enviar"
        btnEnviar.UseVisualStyleBackColor = False
        ' 
        ' btnCerrar
        ' 
        btnCerrar.Location = New Point(676, 404)
        btnCerrar.Name = "btnCerrar"
        btnCerrar.Size = New Size(112, 34)
        btnCerrar.TabIndex = 17
        btnCerrar.Text = "Cerrar"
        btnCerrar.UseVisualStyleBackColor = True
        ' 
        ' pbEnvio
        ' 
        pbEnvio.Location = New Point(12, 377)
        pbEnvio.Name = "pbEnvio"
        pbEnvio.Size = New Size(776, 21)
        pbEnvio.Style = ProgressBarStyle.Marquee
        pbEnvio.TabIndex = 18
        pbEnvio.Visible = False
        ' 
        ' frmEnviarCorreo
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(pbEnvio)
        Controls.Add(btnCerrar)
        Controls.Add(btnEnviar)
        Controls.Add(lblEstado)
        Controls.Add(btnQuitarAdjunto)
        Controls.Add(btnAgregarAdjunto)
        Controls.Add(lstAdjuntos)
        Controls.Add(txtCuerpo)
        Controls.Add(txtAsunto)
        Controls.Add(txtCCO)
        Controls.Add(lblAdjuntos)
        Controls.Add(lblCuerpo)
        Controls.Add(lblAsunto)
        Controls.Add(lblCOO)
        Controls.Add(lblPara)
        Controls.Add(txtPara)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmEnviarCorreo"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Enviar Correo - MailKit"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtPara As TextBox
    Friend WithEvents lblPara As Label
    Friend WithEvents lblCOO As Label
    Friend WithEvents lblAsunto As Label
    Friend WithEvents lblCuerpo As Label
    Friend WithEvents lblAdjuntos As Label
    Friend WithEvents txtCCO As TextBox
    Friend WithEvents txtAsunto As TextBox
    Friend WithEvents txtCuerpo As TextBox
    Friend WithEvents lstAdjuntos As ListBox
    Friend WithEvents btnAgregarAdjunto As Button
    Friend WithEvents btnQuitarAdjunto As Button
    Friend WithEvents ofdAdjuntos As OpenFileDialog
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblEstado As Label
    Friend WithEvents btnEnviar As Button
    Friend WithEvents btnCerrar As Button
    Friend WithEvents pbEnvio As ProgressBar

End Class