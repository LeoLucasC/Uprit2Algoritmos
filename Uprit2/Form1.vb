Public Class Form1

    ' ================================================================
    '  COLORES DEL TEMA OSCURO
    ' ================================================================
    Private ReadOnly CLR_BG As System.Drawing.Color = System.Drawing.Color.FromArgb(15, 15, 18)
    Private ReadOnly CLR_SURFACE As System.Drawing.Color = System.Drawing.Color.FromArgb(23, 23, 28)
    Private ReadOnly CLR_SURFACE2 As System.Drawing.Color = System.Drawing.Color.FromArgb(30, 30, 38)
    Private ReadOnly CLR_SURFACE3 As System.Drawing.Color = System.Drawing.Color.FromArgb(37, 37, 47)
    Private ReadOnly CLR_BORDER As System.Drawing.Color = System.Drawing.Color.FromArgb(46, 46, 58)
    Private ReadOnly CLR_ACCENT As System.Drawing.Color = System.Drawing.Color.FromArgb(124, 106, 247)
    Private ReadOnly CLR_ACCENT2 As System.Drawing.Color = System.Drawing.Color.FromArgb(163, 149, 250)
    Private ReadOnly CLR_TEXT As System.Drawing.Color = System.Drawing.Color.FromArgb(240, 239, 248)
    Private ReadOnly CLR_TEXT2 As System.Drawing.Color = System.Drawing.Color.FromArgb(153, 152, 176)
    Private ReadOnly CLR_TEXT3 As System.Drawing.Color = System.Drawing.Color.FromArgb(95, 94, 120)
    Private ReadOnly CLR_GREEN As System.Drawing.Color = System.Drawing.Color.FromArgb(74, 222, 128)
    Private ReadOnly CLR_RED As System.Drawing.Color = System.Drawing.Color.FromArgb(248, 113, 113)
    Private ReadOnly CLR_AMBER As System.Drawing.Color = System.Drawing.Color.FromArgb(251, 191, 36)
    Private ReadOnly CLR_BLUE As System.Drawing.Color = System.Drawing.Color.FromArgb(56, 189, 248)

    ' ================================================================
    '  PLACEHOLDER MANUAL (compatible con .NET Framework 4.x)
    ' ================================================================
    Private ReadOnly PLACEHOLDER As String = "Ej: 3333, 659, 595..."
    Private esPlaceholder As Boolean = False

    Private Sub txtNumero_Enter(sender As Object, e As EventArgs) Handles txtNumero.Enter
        If esPlaceholder Then
            txtNumero.Text = ""
            txtNumero.ForeColor = CLR_TEXT
            esPlaceholder = False
        End If
    End Sub

    Private Sub txtNumero_Leave(sender As Object, e As EventArgs) Handles txtNumero.Leave
        If txtNumero.Text.Trim() = "" Then
            txtNumero.Text = PLACEHOLDER
            txtNumero.ForeColor = CLR_TEXT3
            esPlaceholder = True
        End If
    End Sub

    ' ================================================================
    '  CARGA DEL FORMULARIO
    ' ================================================================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Aplicar bordes redondeados a los paneles (requiere .NET 5+ / WinForms modern)
        ' Si usas .NET Framework 4.x, comenta las 4 líneas siguientes
        AplicarBordePanel(pnlHeader, 10)
        AplicarBordePanel(pnlInput, 10)
        AplicarBordePanel(pnlOps, 10)
        AplicarBordePanel(pnlResult, 10)

        ' Separadores visuales entre radio buttons
        DibujarSeparadores()

        pnlResult.Visible = False
        btnEjecutar.Enabled = False
    End Sub

    ' ================================================================
    '  BORDES REDONDEADOS (solo .NET 5+ / VS2022 con target moderno)
    ' ================================================================
    Private Sub AplicarBordePanel(pnl As System.Windows.Forms.Panel, radio As Integer)
        Dim path As New System.Drawing.Drawing2D.GraphicsPath()
        path.AddArc(0, 0, radio * 2, radio * 2, 180, 90)
        path.AddArc(pnl.Width - radio * 2, 0, radio * 2, radio * 2, 270, 90)
        path.AddArc(pnl.Width - radio * 2, pnl.Height - radio * 2, radio * 2, radio * 2, 0, 90)
        path.AddArc(0, pnl.Height - radio * 2, radio * 2, radio * 2, 90, 90)
        path.CloseFigure()
        pnl.Region = New System.Drawing.Region(path)
    End Sub

    ' ================================================================
    '  SEPARADORES ENTRE RADIO BUTTONS
    ' ================================================================
    Private Sub DibujarSeparadores()
        AddHandler pnlOps.Paint, Sub(s, ev)
                                     Using pen As New System.Drawing.Pen(CLR_BORDER, 1)
                                         ' Línea antes del botón ejecutar
                                         ev.Graphics.DrawLine(pen, 16, 258, 416, 258)
                                     End Using
                                 End Sub
    End Sub

    ' ================================================================
    '  HOVER SOBRE RADIO BUTTONS — resaltar fila activa
    ' ================================================================
    Private Sub rb_MouseEnter(sender As Object, e As EventArgs) _
        Handles rbDigitosIguales.MouseEnter, rbSumaDigitos.MouseEnter,
                rbDigitoMayor.MouseEnter, rbNumeroInvertido.MouseEnter, rbCapicua.MouseEnter
        Dim rb = CType(sender, System.Windows.Forms.RadioButton)
        If Not rb.Checked Then
            rb.BackColor = System.Drawing.Color.FromArgb(40, 40, 52)
        End If
    End Sub

    Private Sub rb_MouseLeave(sender As Object, e As EventArgs) _
        Handles rbDigitosIguales.MouseLeave, rbSumaDigitos.MouseLeave,
                rbDigitoMayor.MouseLeave, rbNumeroInvertido.MouseLeave, rbCapicua.MouseLeave
        Dim rb = CType(sender, System.Windows.Forms.RadioButton)
        If Not rb.Checked Then
            rb.BackColor = CLR_SURFACE2
        End If
    End Sub

    Private Sub rb_CheckedChanged(sender As Object, e As EventArgs) _
        Handles rbDigitosIguales.CheckedChanged, rbSumaDigitos.CheckedChanged,
                rbDigitoMayor.CheckedChanged, rbNumeroInvertido.CheckedChanged, rbCapicua.CheckedChanged
        ' Resetear todos
        For Each rb As System.Windows.Forms.RadioButton In {rbDigitosIguales, rbSumaDigitos, rbDigitoMayor, rbNumeroInvertido, rbCapicua}
            rb.BackColor = CLR_SURFACE2
            rb.ForeColor = CLR_TEXT2
        Next
        ' Resaltar el seleccionado
        Dim sel = CType(sender, System.Windows.Forms.RadioButton)
        If sel.Checked Then
            sel.BackColor = System.Drawing.Color.FromArgb(35, 124, 106, 247) ' accent tenue
            sel.ForeColor = CLR_TEXT
        End If
        ActualizarBoton()
    End Sub

    ' ================================================================
    '  INPUT — validar solo números
    ' ================================================================
    Private Sub txtNumero_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) _
        Handles txtNumero.KeyPress
        ' Solo dígitos y teclas de control (backspace, etc.)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtNumero_TextChanged(sender As Object, e As EventArgs) Handles txtNumero.TextChanged
        If Not esPlaceholder Then
            ActualizarBoton()
            pnlResult.Visible = False
        End If
    End Sub

    Private Sub txtNumero_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtNumero.KeyDown
        ' Ejecutar con Enter
        If e.KeyCode = Keys.Enter AndAlso btnEjecutar.Enabled Then
            EjecutarOperacion()
        End If
    End Sub

    ' ================================================================
    '  BOTÓN LIMPIAR
    ' ================================================================
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        txtNumero.Clear()
        txtNumero.Focus()
        pnlResult.Visible = False
        btnEjecutar.Enabled = False
    End Sub

    ' ================================================================
    '  HABILITAR/DESHABILITAR BOTÓN EJECUTAR
    ' ================================================================
    Private Sub ActualizarBoton()
        Dim hayNumero As Boolean = txtNumero.Text.Trim().Length > 0 AndAlso Not esPlaceholder
        Dim hayOpcion As Boolean = rbDigitosIguales.Checked OrElse rbSumaDigitos.Checked OrElse
                                   rbDigitoMayor.Checked OrElse rbNumeroInvertido.Checked OrElse rbCapicua.Checked
        btnEjecutar.Enabled = hayNumero AndAlso hayOpcion
        If btnEjecutar.Enabled Then
            btnEjecutar.BackColor = CLR_ACCENT
            btnEjecutar.ForeColor = System.Drawing.Color.White
        Else
            btnEjecutar.BackColor = CLR_SURFACE3
            btnEjecutar.ForeColor = CLR_TEXT3
        End If
    End Sub

    ' ================================================================
    '  BOTÓN EJECUTAR
    ' ================================================================
    Private Sub btnEjecutar_Click(sender As Object, e As EventArgs) Handles btnEjecutar.Click
        EjecutarOperacion()
    End Sub

    Private Sub EjecutarOperacion()
        If esPlaceholder Then Return
        Dim texto As String = txtNumero.Text.Trim()
        Dim numero As Long

        If Not Long.TryParse(texto, numero) Then
            MostrarResultado("Error", "Ingresa un número entero válido.", CLR_RED)
            Return
        End If

        If rbDigitosIguales.Checked Then
            OperacionDigitosIguales(numero)
        ElseIf rbSumaDigitos.Checked Then
            OperacionSumaDigitos(numero)
        ElseIf rbDigitoMayor.Checked Then
            OperacionDigitoMayor(numero)
        ElseIf rbNumeroInvertido.Checked Then
            OperacionNumeroInvertido(numero)
        ElseIf rbCapicua.Checked Then
            OperacionCapicua(numero)
        End If
    End Sub

    ' ================================================================
    '  OPERACIÓN A: Ver si tiene dígitos iguales
    ' ================================================================
    Private Sub OperacionDigitosIguales(numero As Long)
        Dim cadena As String = numero.ToString()
        Dim primero As Char = cadena(0)
        Dim todosIguales As Boolean = True

        For i As Integer = 1 To cadena.Length - 1
            If cadena(i) <> primero Then
                todosIguales = False
                Exit For
            End If
        Next

        Dim digitos As String = String.Join(" · ", cadena.ToCharArray())

        If todosIguales Then
            MostrarResultado("✓  Dígitos iguales",
                             $"[{digitos}]  →  Todos los dígitos son iguales.",
                             CLR_GREEN)
        Else
            MostrarResultado("✗  Dígitos diferentes",
                             $"[{digitos}]  →  El número tiene dígitos diferentes.",
                             CLR_RED)
        End If
    End Sub

    ' ================================================================
    '  OPERACIÓN B: Calcular la suma de sus dígitos
    ' ================================================================
    Private Sub OperacionSumaDigitos(numero As Long)
        Dim cadena As String = numero.ToString()
        Dim suma As Integer = 0
        Dim partes As New System.Collections.Generic.List(Of String)

        For Each c As Char In cadena
            Dim d As Integer = Integer.Parse(c.ToString())
            suma += d
            partes.Add(d.ToString())
        Next

        Dim ecuacion As String = String.Join(" + ", partes) & " = " & suma.ToString()
        MostrarResultado($"Σ  {suma}", ecuacion, CLR_ACCENT2)
    End Sub

    ' ================================================================
    '  OPERACIÓN C: Obtener el dígito mayor
    ' ================================================================
    Private Sub OperacionDigitoMayor(numero As Long)
        Dim cadena As String = numero.ToString()
        Dim digMayor As Integer = 0

        For Each c As Char In cadena
            Dim d As Integer = Integer.Parse(c.ToString())
            If d > digMayor Then
                digMayor = d
            End If
        Next

        ' Mostrar dígitos con el mayor resaltado entre [ ]
        Dim partes As New System.Collections.Generic.List(Of String)
        Dim yaResaltado As Boolean = False
        For Each c As Char In cadena
            If c.ToString() = digMayor.ToString() AndAlso Not yaResaltado Then
                partes.Add($"[{c}]")
                yaResaltado = True
            Else
                partes.Add(c.ToString())
            End If
        Next

        Dim detalle As String = String.Join(" · ", partes)
        MostrarResultado($"↑  {digMayor}", $"Dígitos: {detalle}  →  Mayor = {digMayor}", CLR_AMBER)
    End Sub

    ' ================================================================
    '  OPERACIÓN D: Obtener el número invertido
    ' ================================================================
    Private Sub OperacionNumeroInvertido(numero As Long)
        Dim cadena As String = numero.ToString()
        Dim invertido As Long = 0

        ' Algoritmo con la fórmula del enunciado: Invertido = Dígito + Invertido * 10
        For Each c As Char In cadena
            Dim d As Integer = Integer.Parse(c.ToString())
            invertido = d + invertido * 10
        Next

        MostrarResultado($"⇄  {invertido}",
                         $"Original: {numero}  →  Invertido: {invertido}",
                         CLR_BLUE)
    End Sub

    ' ================================================================
    '  OPERACIÓN E: Ver si es número capicúa
    ' ================================================================
    Private Sub OperacionCapicua(numero As Long)
        Dim cadena As String = numero.ToString()
        Dim invertido As Long = 0

        For Each c As Char In cadena
            Dim d As Integer = Integer.Parse(c.ToString())
            invertido = d + invertido * 10
        Next

        Dim esCap As Boolean = (numero = invertido)

        If esCap Then
            MostrarResultado("✓  Es capicúa",
                             $"{numero} invertido = {invertido}  →  ¡El número SÍ es capicúa!",
                             CLR_GREEN)
        Else
            MostrarResultado("✗  No es capicúa",
                             $"{numero} invertido = {invertido}  →  El número NO es capicúa.",
                             CLR_RED)
        End If
    End Sub

    ' ================================================================
    '  MOSTRAR RESULTADO EN EL PANEL
    ' ================================================================
    Private Sub MostrarResultado(valor As String, mensaje As String, color As System.Drawing.Color)
        lblResultValue.Text = valor
        lblResultValue.ForeColor = color
        lblResultMsg.Text = mensaje
        pnlResult.Visible = True
    End Sub

End Class