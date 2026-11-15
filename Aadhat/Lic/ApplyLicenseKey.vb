Imports System.IO
Imports System.ComponentModel
Imports System.Linq

Public Class ApplyLicenseKey

    Private offlineActivationButton As Button

    Private Sub ApplyLicenseKey_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return
        AddOfflineActivationButton()
        Me.Top = 130
        Me.Left = 84
        Me.FormBorderStyle = FormBorderStyle.None
        Me.KeyPreview = True
        Dim filePath As String = Path.Combine(Application.StartupPath, "coreaccess.smx")
        ' ======================================
        ' AMC MODE
        ' ======================================
        If File.Exists(filePath) Then
            lblMode.Text = "AMC Activation Mode"
            btnReleaseKey.Visible = True
            Dim store = AccentStorageHelper.LoadStore()
            If store IsNot Nothing Then
                Dim releasedSeat As Boolean = store.license_data IsNot Nothing AndAlso
                    (String.IsNullOrEmpty(store.license_data.board_id) OrElse store.license_data.board_id.Trim() = "")

                ' A released local seat requires the customer to re-enter the
                ' customer code; active seats keep their server-issued code locked.
                If store.response_data IsNot Nothing Then
                    txtCustomerID.Text = If(releasedSeat, "", store.response_data.customer_code)
                End If

                ' 🔹 Fill details from coreaccess.smx
                If store.license_data IsNot Nothing Then
                    txtFrimName.Text = store.license_data.firm_name
                    txtfullAddress.Text = store.license_data.address
                    txtcity.Text = store.license_data.city
                    txtState.Text = store.license_data.state
                    txtMobile1.Text = store.license_data.mobile1
                    txtMobile2.Text = store.license_data.mobile2
                    txtEmail.Text = store.license_data.email
                End If
            End If

            ' 🔒 Disable ALL info fields
            Dim seatReleased As Boolean = store IsNot Nothing AndAlso store.license_data IsNot Nothing AndAlso
                (String.IsNullOrEmpty(store.license_data.board_id) OrElse store.license_data.board_id.Trim() = "")
            txtCustomerID.Enabled = seatReleased
            txtFrimName.Enabled = False
            txtfullAddress.Enabled = False
            txtcity.Enabled = False
            txtState.Enabled = False
            txtMobile1.Enabled = False
            txtMobile2.Enabled = False
            txtEmail.Enabled = False

            ' 🔓 License / AMC key always enabled
            txtLicKey.Enabled = True

        Else
            ' ======================================
            ' FRESH LICENSE MODE
            ' ======================================
            lblMode.Text = "Fresh License Activation"
            btnReleaseKey.Visible = False
            txtCustomerID.Visible = False
            txtFrimName.Enabled = True
            txtfullAddress.Enabled = True
            txtcity.Enabled = True
            txtState.Enabled = True
            txtMobile1.Enabled = True
            txtMobile2.Enabled = True
            txtEmail.Enabled = True
            txtLicKey.Enabled = True
            ' 🔹 Auto-fill from system
            txtFrimName.Text = compname
            txtfullAddress.Text = Address
            txtcity.Text = City
            txtState.Text = State
            txtMobile1.Text = Mob1
            txtMobile2.Text = Mob2
            txtEmail.Text = Email
        End If
    End Sub

    Private Sub AddOfflineActivationButton()
        If offlineActivationButton IsNot Nothing Then Return
        offlineActivationButton = New Button With {
            .Name = "btnOfflineActivation",
            .Text = "Offline Activation",
            .Location = New Point(100, 286),
            .Size = New Size(180, 30),
            .BackColor = Color.SteelBlue,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Times New Roman", 10.0!, FontStyle.Regular),
            .UseVisualStyleBackColor = False,
            .TabIndex = 40224
        }
        offlineActivationButton.FlatAppearance.BorderSize = 0
        'AddHandler offlineActivationButton.Click, AddressOf OfflineActivationButton_Click
        Panel5.Controls.Add(offlineActivationButton)
    End Sub

   

    Private Sub GenerateOfflineActivationRequest()
        Dim requiredFields As String() = {
            txtFrimName.Text.Trim(), txtfullAddress.Text.Trim(), txtcity.Text.Trim(), txtState.Text.Trim(),
            txtMobile1.Text.Trim(), txtMobile2.Text.Trim(), txtEmail.Text.Trim()
        }
        If requiredFields.Any(Function(value) String.IsNullOrEmpty(value) OrElse value.Trim() = "") Then
            For Each field As TextBox In New TextBox() {txtFrimName, txtfullAddress, txtcity, txtState, txtMobile1, txtMobile2, txtEmail}
                If String.IsNullOrEmpty(field.Text) OrElse field.Text.Trim() = "" Then field.Enabled = True
            Next
            MsgBox("Firm Name, Address, City, State, both Mobile fields, and Email are required for offline activation.", vbExclamation, "Details Required")
            Return
        End If

        Dim validEmail As Boolean = False
        Try
            Dim emailAddress As New System.Net.Mail.MailAddress(txtEmail.Text.Trim())
            validEmail = String.Equals(emailAddress.Address, txtEmail.Text.Trim(), StringComparison.OrdinalIgnoreCase)
        Catch
            validEmail = False
        End Try
        If Not validEmail Then
            txtEmail.Enabled = True
            MsgBox("Enter a valid Email address before creating the offline request.", vbExclamation, "Invalid Email")
            txtEmail.Focus()
            Return
        End If

        Dim boardId As String = AccentStorageHelper.GetMotherboardID().Trim()
        If boardId = "" OrElse String.IsNullOrEmpty(Environment.MachineName) OrElse Environment.MachineName.Trim() = "" Then
            MsgBox("Aadhat could not read this PC's Board ID or PC Name. The request file was not created.", vbCritical, "PC Details Missing")
            Return
        End If

        Dim requestData As New LicenseData With {
            .board_id = boardId,
            .pc_name = Environment.MachineName,
            .firm_name = txtFrimName.Text.Trim(),
            .address = txtfullAddress.Text.Trim(),
            .city = txtcity.Text.Trim(),
            .state = txtState.Text.Trim(),
            .mobile1 = txtMobile1.Text.Trim(),
            .mobile2 = txtMobile2.Text.Trim(),
            .email = txtEmail.Text.Trim()
        }

        Using dialog As New SaveFileDialog()
            dialog.Title = "Save Aadhat Offline Activation Request"
            dialog.Filter = "License request (*.req)|*.req"
            dialog.FileName = "Lic.req"
            dialog.AddExtension = True
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            If AccentStorageHelper.SaveOfflineActivationRequest(requestData, dialog.FileName) Then
                MsgBox("The activation request file has been generated successfully. Please share it with your service provider.", vbInformation, "Request Generated")
            Else
                MsgBox("Could not create the request file." & vbCrLf & AccentStorageHelper.LastLicenseError, vbCritical, "Offline Activation")
            End If
        End Using
    End Sub

    Private Sub ImportOfflineLicenseFile()
        Using dialog As New OpenFileDialog()
            dialog.Title = "Select the License File returned by CRM"
            dialog.Filter = "Aadhat license file (*.smx)|*.smx|All files (*.*)|*.*"
            dialog.CheckFileExists = True
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            If AccentStorageHelper.ImportOfflineLicenseFile(dialog.FileName) Then
                MsgBox("License file imported and activated on this PC. Restart Aadhat to continue.", vbInformation, "Offline Activation Complete")
                Application.Restart()
            Else
                MsgBox("License file could not be imported." & vbCrLf & AccentStorageHelper.LastLicenseError, vbCritical, "Offline Activation Failed")
            End If
        End Using
    End Sub

    ' Keep the activation overlay at its original designed size and position.
    Public Sub PrepareGridOverlay()
        Me.FormBorderStyle = FormBorderStyle.None
        Me.ControlBox = False
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.Manual
        Me.Top = 130
        Me.Left = 84
    End Sub

    Private Function IsCustomerCode(input As String) As Boolean
        Return System.Text.RegularExpressions.Regex.IsMatch(input, "^\d{6}$")
    End Function

    Private Function IsLicenseOrAmcKey(input As String) As Boolean
        Return System.Text.RegularExpressions.Regex.IsMatch(
            input,
            "^[A-Z0-9]{6}(-[A-Z0-9]{6}){3}$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
        )
    End Function

    Private Function ActivateBaseLicenseWithConfirmation(ByVal data As LicenseData) As CustomerActivationResponse
        Dim rawResponse As String = AccentStorageHelper.SaveLicense(data)
        Dim response As CustomerActivationResponse = Nothing
        Try
            response = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CustomerActivationResponse)(rawResponse)
        Catch
        End Try

        If response IsNot Nothing AndAlso response.status = "confirmation_required" AndAlso
           response.code = "RELEASED_SEAT_AVAILABLE" Then
            Dim choice As MsgBoxResult = MsgBox(
                "A released license seat is available. Do you want to activate this PC using the same license key?",
                MsgBoxStyle.Question Or MsgBoxStyle.YesNo,
                "License Seat Transfer"
            )
            If choice <> MsgBoxResult.Yes Then
                Return response
            End If

            rawResponse = AccentStorageHelper.SaveLicense(data, True)
            Try
                response = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CustomerActivationResponse)(rawResponse)
            Catch
                response = Nothing
            End Try
        End If

        Return response
    End Function

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

        Dim inputKey As String = txtLicKey.Text.Trim()

        If inputKey = "" Then
            MsgBox("Please enter License / AMC Key or Customer Code!", vbExclamation)
            Exit Sub
        End If

        Dim store = AccentStorageHelper.LoadStore()
        Dim filePath As String = Application.StartupPath & "\coreaccess.smx"

        '==============================================================
        ' SMART DECISION BASED ON INPUT FORMAT
        '==============================================================

        '-------------------------------
        ' CASE A : CUSTOMER CODE (6 DIGIT)
        '-------------------------------
        If IsCustomerCode(inputKey) Then

            Dim retrieved As Boolean = AccentStorageHelper.RetrieveLicense(inputKey)
            If Not retrieved AndAlso AccentStorageHelper.LastLicenseError = "transfer_confirmation_required" Then
                Dim choice As MsgBoxResult = MsgBox(
                    "A released license seat is available. Do you want to activate this PC using the same license key?",
                    MsgBoxStyle.Question Or MsgBoxStyle.YesNo,
                    "License Seat Transfer"
                )
                If choice = MsgBoxResult.Yes Then
                    retrieved = AccentStorageHelper.RetrieveLicense(inputKey, True)
                Else
                    AccentStorageHelper.LastLicenseError = "Transfer canceled. No license seat was changed."
                End If
            End If

            If retrieved Then
                If AccentStorageHelper.IsLicenseUsable() Then
                    MsgBox("License retrieved and activated on this PC.", vbInformation)
                    Me.Close()
                ElseIf AccentStorageHelper.LastLicenseError = "blocked" Then
                    MsgBox("Licence is blocked.", vbCritical, "Access Denied")
                Else
                    MsgBox("Unable to activate the retrieved license on this PC." & vbCrLf &
                           AccentStorageHelper.LastLicenseError,
                           vbCritical,
                           "License activation failed")
                End If
            Else
                MsgBox("Unable to retrieve license." & vbCrLf &
                       AccentStorageHelper.LastLicenseError,
                       vbCritical,
                       "License retrieval failed")
            End If

            Exit Sub
        End If

        '-------------------------------
        ' CASE B : LICENSE / AMC KEY FORMAT
        '-------------------------------
        If Not IsLicenseOrAmcKey(inputKey) Then
            MsgBox("Invalid License / AMC Key format!", vbCritical)
            Exit Sub
        End If

        ' A released PC must re-enter its customer code to retrieve its seat.
        ' Do not let the cached base key silently reactivate it from this form.
        If store IsNot Nothing AndAlso store.license_data IsNot Nothing AndAlso
           String.Equals(inputKey, store.license_data.license_key, StringComparison.OrdinalIgnoreCase) Then
            If String.IsNullOrEmpty(store.license_data.board_id) OrElse store.license_data.board_id.Trim() = "" Then
                MsgBox("This PC's license seat was released. Enter the 6-digit customer code to retrieve it.",
                       vbInformation,
                       "Customer code required")
                txtLicKey.Clear()
                txtLicKey.Focus()
                Exit Sub
            End If
        End If

        '==============================================================
        ' CASE 1 : FRESH LICENSE (NO coreaccess.smx)
        '==============================================================
        If Not File.Exists(filePath) Then

            Dim boardId As String = AccentStorageHelper.GetMotherboardID()

            If boardId = "" Then
                MsgBox("Unable to read Motherboard ID. License cannot be activated.", vbCritical)
                Exit Sub
            End If

            Dim data As New LicenseData With {
                .license_key = inputKey,
                .product_id = 1,
                .board_id = boardId,
                .pc_name = Environment.MachineName,
                .firm_name = txtFrimName.Text,
                .address = txtfullAddress.Text,
                .city = txtcity.Text,
                .state = txtState.Text,
                .mobile1 = txtMobile1.Text,
                .mobile2 = txtMobile2.Text,
                .email = txtEmail.Text
            }

            Dim respObj As CustomerActivationResponse = ActivateBaseLicenseWithConfirmation(data)

            If respObj Is Nothing Then
                MsgBox("License server se valid response nahi mila. Internet/TLS setting check karke dubara try karein.", vbCritical)
                Exit Sub
            End If

            MsgBox(respObj.message, If(respObj.status = "success", vbInformation, vbCritical))

            If respObj.status = "success" Then Me.Close()
            Exit Sub
        End If

        '==============================================================
        ' CASE 2 : AMC ACTIVATION (coreaccess.smx exists)
        '==============================================================
        If store Is Nothing OrElse store.response_data Is Nothing Then
            MsgBox("Base License Missing! Cannot Apply AMC.", vbCritical)
            Exit Sub
        End If

        Dim amcData As New AmcData With {
             .license_key = inputKey,
             .product_id = 1,
             .customer_code = store.response_data.customer_code,
             .board_id = AccentStorageHelper.GetMotherboardID()
        }

        Dim AMCresponse = AccentStorageHelper.SaveAmc(amcData)
        Dim amcRespObj As AmcActivationResponse = Nothing

        Try
            amcRespObj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AmcActivationResponse)(AMCresponse)
        Catch
        End Try

        If amcRespObj Is Nothing Then
            MsgBox("AMC server se valid response nahi mila. Internet/TLS setting check karke dubara try karein.", vbCritical)
            Exit Sub
        End If

        MsgBox(amcRespObj.message, If(amcRespObj.status = "success", vbInformation, vbCritical))

        If amcRespObj.status = "success" Then Me.Close()
        Dim daysLeft As Integer = AccentStorageHelper.GetRemainingDays()
        MainScreenForm.lblARC.Text =
            If(daysLeft > 0, "ARC Expire In Next " & daysLeft & " Days", "")
    End Sub

    'Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

    '    If txtLicKey.Text.Trim = "" Then
    '        MsgBox("Please enter License / AMC Key!", vbExclamation)
    '        Exit Sub
    '    End If
    '    Dim filePath As String = Application.StartupPath & "\coreaccess.smx"
    '    '==============================================================
    '    '   CASE 1 : FRESH LICENSE
    '    '==============================================================
    '    If Not File.Exists(filePath) Then
    '        Dim data As New LicenseData With {
    '            .license_key = txtLicKey.Text.Trim,
    '            .product_id = 1,
    '            .board_id = AccentStorageHelper.GetMotherboardID(),
    '            .pc_name = Environment.MachineName,
    '            .firm_name = compname,
    '            .address = Address,
    '            .city = City,
    '            .state = State,
    '            .mobile1 = Mob1,
    '            .mobile2 = Mob2,
    '            .email = Email
    '        }
    '        Dim response = AccentStorageHelper.SaveLicense(data)
    '        MsgBox(response)
    '        Dim respObj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CustomerActivationResponse)(response)
    '        ' 🔥 EXACT API MESSAGE SHOW HERE
    '        MsgBox(respObj.message, IIf(respObj.status = "success", vbInformation, vbCritical))
    '        If respObj.status = "success" Then Me.Close()
    '        Exit Sub
    '    End If
    '    '==============================================================
    '    '   CASE 2 : AMC ACTIVATION
    '    '==============================================================
    '    Dim store = AccentStorageHelper.LoadStore()
    '    If store Is Nothing OrElse store.response_data Is Nothing Then
    '        MsgBox("Base License Missing! Cannot Apply AMC.", vbCritical)
    '        Exit Sub
    '    End If
    '    Dim custID As String = store.response_data.customer_code
    '    Dim amcData As New AmcData With {
    '        .customer_id = custID,
    '        .license_key = txtLicKey.Text.Trim,
    '        .product_id = 1,
    '        .board_id = AccentStorageHelper.GetMotherboardID()
    '         }

    '    Dim AMCresponse = AccentStorageHelper.SaveAmc(amcData)
    '    Dim amcRespObj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AmcActivationResponse)(AMCresponse)

    '    ' 🔥 EXACT AMC API MESSAGE SHOW HERE
    '    MsgBox(amcRespObj.message, IIf(amcRespObj.status = "success", vbInformation, vbCritical))

    '    If amcRespObj.status = "success" Then Me.Close()

    'End Sub



    Private Sub ApplyLicenseKey_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub btnReleaseKey_Click(sender As Object, e As EventArgs) Handles btnReleaseKey.Click
        Dim confirm = MsgBox(
            "Save and close your work before continuing." & vbCrLf &
            "This will release the license from this PC and close Aadhat." & vbCrLf &
            "You can activate it on another PC." & vbCrLf & vbCrLf &
            "Continue?",
            MsgBoxStyle.Question Or MsgBoxStyle.YesNo,
            "Transfer License"
        )

        If confirm <> MsgBoxResult.Yes Then Exit Sub

        If AccentStorageHelper.ReleaseBoardOnly() Then
            MsgBox("License released successfully." & vbCrLf &
                   "Aadhat will now close. Enter your customer code on the other PC to retrieve the license.",
                   MsgBoxStyle.Information)
            Application.Exit()
        Else
            MsgBox("License was not released." & vbCrLf &
                   AccentStorageHelper.LastLicenseError,
                   MsgBoxStyle.Exclamation,
                   "Transfer not completed")
        End If


    End Sub

    Private Sub GenericResponsiveFormScaler_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return
        GenericResponsiveFormScaler.Bind(Me)
    End Sub

    Private Sub btnOfflineActivation_Click(sender As Object, e As EventArgs) Handles btnOfflineActivation.Click
        Dim choice As MsgBoxResult = MsgBox(
          "Yes: create an activation request file." & vbCrLf &
          "No: import the license file provided by your service provider.",
          MsgBoxStyle.Question Or MsgBoxStyle.YesNoCancel,
          "Offline Activation"
      )

        If choice = MsgBoxResult.Yes Then
            GenerateOfflineActivationRequest()
        ElseIf choice = MsgBoxResult.No Then
            ImportOfflineLicenseFile()
        End If
    End Sub
End Class
