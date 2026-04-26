<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.pnlInput = New System.Windows.Forms.Panel()
        Me.lblInputLabel = New System.Windows.Forms.Label()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.pnlOps = New System.Windows.Forms.Panel()
        Me.lblOpsTitle = New System.Windows.Forms.Label()
        Me.rbDigitosIguales = New System.Windows.Forms.RadioButton()
        Me.rbSumaDigitos = New System.Windows.Forms.RadioButton()
        Me.rbDigitoMayor = New System.Windows.Forms.RadioButton()
        Me.rbNumeroInvertido = New System.Windows.Forms.RadioButton()
        Me.rbCapicua = New System.Windows.Forms.RadioButton()
        Me.btnEjecutar = New System.Windows.Forms.Button()
        Me.pnlResult = New System.Windows.Forms.Panel()
        Me.lblResultTitle = New System.Windows.Forms.Label()
        Me.lblResultValue = New System.Windows.Forms.Label()
        Me.lblResultMsg = New System.Windows.Forms.Label()
        Me.pnlMain.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlInput.SuspendLayout()
        Me.pnlOps.SuspendLayout()
        Me.pnlResult.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlMain
        '
        Me.pnlMain.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlMain.Controls.Add(Me.pnlHeader)
        Me.pnlMain.Controls.Add(Me.pnlInput)
        Me.pnlMain.Controls.Add(Me.pnlOps)
        Me.pnlMain.Controls.Add(Me.pnlResult)
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(0, 0)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Padding = New System.Windows.Forms.Padding(24, 20, 24, 20)
        Me.pnlMain.Size = New System.Drawing.Size(480, 640)
        Me.pnlMain.TabIndex = 0
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.Location = New System.Drawing.Point(24, 20)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Padding = New System.Windows.Forms.Padding(16, 14, 16, 14)
        Me.pnlHeader.Size = New System.Drawing.Size(432, 72)
        Me.pnlHeader.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(16, 12)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(400, 26)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Operaciones Aritméticas"
        '
        'lblSubtitle
        '
        Me.lblSubtitle.Font = New System.Drawing.Font("Consolas", 8.5!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblSubtitle.Location = New System.Drawing.Point(16, 42)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(400, 18)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "EC-01  ·  Algoritmos  ·  Grupo : LUCAS,GIMENA,SARAI"
        '
        'pnlInput
        '
        Me.pnlInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pnlInput.Controls.Add(Me.lblInputLabel)
        Me.pnlInput.Controls.Add(Me.txtNumero)
        Me.pnlInput.Controls.Add(Me.btnLimpiar)
        Me.pnlInput.Location = New System.Drawing.Point(24, 108)
        Me.pnlInput.Name = "pnlInput"
        Me.pnlInput.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
        Me.pnlInput.Size = New System.Drawing.Size(432, 76)
        Me.pnlInput.TabIndex = 1
        '
        'lblInputLabel
        '
        Me.lblInputLabel.Font = New System.Drawing.Font("Consolas", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblInputLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblInputLabel.Location = New System.Drawing.Point(16, 10)
        Me.lblInputLabel.Name = "lblInputLabel"
        Me.lblInputLabel.Size = New System.Drawing.Size(200, 16)
        Me.lblInputLabel.TabIndex = 0
        Me.lblInputLabel.Text = "REGISTRAR NÚMERO"
        '
        'txtNumero
        '
        Me.txtNumero.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.txtNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNumero.Font = New System.Drawing.Font("Consolas", 14.0!)
        Me.txtNumero.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtNumero.Location = New System.Drawing.Point(16, 34)
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(356, 29)
        Me.txtNumero.TabIndex = 1
        Me.txtNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnLimpiar
        '
        Me.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnLimpiar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.btnLimpiar.Location = New System.Drawing.Point(380, 34)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(36, 30)
        Me.btnLimpiar.TabIndex = 2
        Me.btnLimpiar.Text = "✕"
        Me.btnLimpiar.UseVisualStyleBackColor = False
        '
        'pnlOps
        '
        Me.pnlOps.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pnlOps.Controls.Add(Me.lblOpsTitle)
        Me.pnlOps.Controls.Add(Me.rbDigitosIguales)
        Me.pnlOps.Controls.Add(Me.rbSumaDigitos)
        Me.pnlOps.Controls.Add(Me.rbDigitoMayor)
        Me.pnlOps.Controls.Add(Me.rbNumeroInvertido)
        Me.pnlOps.Controls.Add(Me.rbCapicua)
        Me.pnlOps.Controls.Add(Me.btnEjecutar)
        Me.pnlOps.Location = New System.Drawing.Point(24, 200)
        Me.pnlOps.Name = "pnlOps"
        Me.pnlOps.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlOps.Size = New System.Drawing.Size(432, 310)
        Me.pnlOps.TabIndex = 2
        '
        'lblOpsTitle
        '
        Me.lblOpsTitle.Font = New System.Drawing.Font("Consolas", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblOpsTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblOpsTitle.Location = New System.Drawing.Point(16, 10)
        Me.lblOpsTitle.Name = "lblOpsTitle"
        Me.lblOpsTitle.Size = New System.Drawing.Size(300, 16)
        Me.lblOpsTitle.TabIndex = 0
        Me.lblOpsTitle.Text = "SELECCIONAR OPERACIÓN"
        '
        'rbDigitosIguales
        '
        Me.rbDigitosIguales.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.rbDigitosIguales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbDigitosIguales.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.rbDigitosIguales.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rbDigitosIguales.Location = New System.Drawing.Point(16, 34)
        Me.rbDigitosIguales.Name = "rbDigitosIguales"
        Me.rbDigitosIguales.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.rbDigitosIguales.Size = New System.Drawing.Size(400, 40)
        Me.rbDigitosIguales.TabIndex = 0
        Me.rbDigitosIguales.Text = "  Ver si tiene dígitos iguales"
        Me.rbDigitosIguales.UseVisualStyleBackColor = False
        '
        'rbSumaDigitos
        '
        Me.rbSumaDigitos.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.rbSumaDigitos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbSumaDigitos.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.rbSumaDigitos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rbSumaDigitos.Location = New System.Drawing.Point(16, 80)
        Me.rbSumaDigitos.Name = "rbSumaDigitos"
        Me.rbSumaDigitos.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.rbSumaDigitos.Size = New System.Drawing.Size(400, 40)
        Me.rbSumaDigitos.TabIndex = 1
        Me.rbSumaDigitos.Text = "  Calcular la suma de sus dígitos"
        Me.rbSumaDigitos.UseVisualStyleBackColor = False
        '
        'rbDigitoMayor
        '
        Me.rbDigitoMayor.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.rbDigitoMayor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbDigitoMayor.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.rbDigitoMayor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rbDigitoMayor.Location = New System.Drawing.Point(16, 126)
        Me.rbDigitoMayor.Name = "rbDigitoMayor"
        Me.rbDigitoMayor.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.rbDigitoMayor.Size = New System.Drawing.Size(400, 40)
        Me.rbDigitoMayor.TabIndex = 2
        Me.rbDigitoMayor.Text = "  Obtener el dígito mayor"
        Me.rbDigitoMayor.UseVisualStyleBackColor = False
        '
        'rbNumeroInvertido
        '
        Me.rbNumeroInvertido.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.rbNumeroInvertido.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbNumeroInvertido.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.rbNumeroInvertido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rbNumeroInvertido.Location = New System.Drawing.Point(16, 172)
        Me.rbNumeroInvertido.Name = "rbNumeroInvertido"
        Me.rbNumeroInvertido.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.rbNumeroInvertido.Size = New System.Drawing.Size(400, 40)
        Me.rbNumeroInvertido.TabIndex = 3
        Me.rbNumeroInvertido.Text = "  Obtener el número invertido"
        Me.rbNumeroInvertido.UseVisualStyleBackColor = False
        '
        'rbCapicua
        '
        Me.rbCapicua.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.rbCapicua.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbCapicua.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.rbCapicua.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rbCapicua.Location = New System.Drawing.Point(16, 218)
        Me.rbCapicua.Name = "rbCapicua"
        Me.rbCapicua.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.rbCapicua.Size = New System.Drawing.Size(400, 40)
        Me.rbCapicua.TabIndex = 4
        Me.rbCapicua.Text = "  Ver si es un número capicúa"
        Me.rbCapicua.UseVisualStyleBackColor = False
        '
        'btnEjecutar
        '
        Me.btnEjecutar.BackColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.btnEjecutar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEjecutar.FlatAppearance.BorderSize = 0
        Me.btnEjecutar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnEjecutar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEjecutar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnEjecutar.ForeColor = System.Drawing.Color.White
        Me.btnEjecutar.Location = New System.Drawing.Point(16, 266)
        Me.btnEjecutar.Name = "btnEjecutar"
        Me.btnEjecutar.Size = New System.Drawing.Size(400, 38)
        Me.btnEjecutar.TabIndex = 5
        Me.btnEjecutar.Text = "▶   Ejecutar operación"
        Me.btnEjecutar.UseVisualStyleBackColor = False
        '
        'pnlResult
        '
        Me.pnlResult.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pnlResult.Controls.Add(Me.lblResultTitle)
        Me.pnlResult.Controls.Add(Me.lblResultValue)
        Me.pnlResult.Controls.Add(Me.lblResultMsg)
        Me.pnlResult.Location = New System.Drawing.Point(24, 526)
        Me.pnlResult.Name = "pnlResult"
        Me.pnlResult.Size = New System.Drawing.Size(432, 90)
        Me.pnlResult.TabIndex = 3
        Me.pnlResult.Visible = False
        '
        'lblResultTitle
        '
        Me.lblResultTitle.Font = New System.Drawing.Font("Consolas", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblResultTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblResultTitle.Location = New System.Drawing.Point(16, 10)
        Me.lblResultTitle.Name = "lblResultTitle"
        Me.lblResultTitle.Size = New System.Drawing.Size(200, 16)
        Me.lblResultTitle.TabIndex = 0
        Me.lblResultTitle.Text = "● RESULTADO"
        '
        'lblResultValue
        '
        Me.lblResultValue.Font = New System.Drawing.Font("Consolas", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblResultValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblResultValue.Location = New System.Drawing.Point(16, 30)
        Me.lblResultValue.Name = "lblResultValue"
        Me.lblResultValue.Size = New System.Drawing.Size(400, 30)
        Me.lblResultValue.TabIndex = 1
        '
        'lblResultMsg
        '
        Me.lblResultMsg.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblResultMsg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblResultMsg.Location = New System.Drawing.Point(16, 60)
        Me.lblResultMsg.Name = "lblResultMsg"
        Me.lblResultMsg.Size = New System.Drawing.Size(400, 22)
        Me.lblResultMsg.TabIndex = 2
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(480, 640)
        Me.Controls.Add(Me.pnlMain)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EC 1: Operaciones Aritméticas"
        Me.pnlMain.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlInput.ResumeLayout(False)
        Me.pnlInput.PerformLayout()
        Me.pnlOps.ResumeLayout(False)
        Me.pnlResult.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents pnlInput As System.Windows.Forms.Panel
    Friend WithEvents lblInputLabel As System.Windows.Forms.Label
    Friend WithEvents txtNumero As System.Windows.Forms.TextBox
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents pnlOps As System.Windows.Forms.Panel
    Friend WithEvents lblOpsTitle As System.Windows.Forms.Label
    Friend WithEvents rbDigitosIguales As System.Windows.Forms.RadioButton
    Friend WithEvents rbSumaDigitos As System.Windows.Forms.RadioButton
    Friend WithEvents rbDigitoMayor As System.Windows.Forms.RadioButton
    Friend WithEvents rbNumeroInvertido As System.Windows.Forms.RadioButton
    Friend WithEvents rbCapicua As System.Windows.Forms.RadioButton
    Friend WithEvents btnEjecutar As System.Windows.Forms.Button
    Friend WithEvents pnlResult As System.Windows.Forms.Panel
    Friend WithEvents lblResultTitle As System.Windows.Forms.Label
    Friend WithEvents lblResultValue As System.Windows.Forms.Label
    Friend WithEvents lblResultMsg As System.Windows.Forms.Label

End Class