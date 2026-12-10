Public Class SystemInfo
    Dim ClsCommon As CommonClass = New CommonClass()

    Private Sub SystemInfo_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub
    Private Sub SystemInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Top = 130 : Me.Left = 84
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.BackColor = Color.GhostWhite : Me.KeyPreview = True


        txtMacAddress.Text = SafeRead(Function() ClsCommon.GetMacAddress())
        ' MsgBox("A")
        txtHostName.Text = SafeRead(Function() ClsCommon.GetHostName())
        'MsgBox("B")
        ' txtIPAddress.Text = ClsCommon.GetIPAddress()
        'MsgBox("C")
        txtOSName.Text = SafeRead(Function() ClsCommon.GetOSName())
        'MsgBox("D")
        txtInternetCheck.Text = SafeRead(Function() Convert.ToString(ClsCommon.IsInternetConnect()))
        'MsgBox("E")
        txtMotherBoard.Text = SafeRead(Function() ClsCommon.MotherboardSerialNumber())
        'MsgBox("F")
        txtBiosSerial.Text = SafeRead(Function() ClsCommon.BiosSerialNumber())
        txtHardDiskSerial.Text = SafeRead(Function() ClsCommon.HardDiskSerialNumber())
        'MsgBox("G")
    End Sub

    Private Function SafeRead(reader As Func(Of String)) As String
        Try
            Return If(reader(), String.Empty)
        Catch
            Return String.Empty
        End Try
    End Function

    Private Sub GenericResponsiveFormScaler_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        GenericResponsiveFormScaler.Bind(Me)
    End Sub
End Class
