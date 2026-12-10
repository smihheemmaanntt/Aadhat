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
                    String.IsNullOrEmpty(If(store.license_data.board_id, "").Trim()) AndAlso String.IsNullOrEmpty(If(store.license_data.bios_id, "").Trim())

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

            ' Keep existing profile values read-only, but allow missing values to
            ' be entered so AMC and reactivation can complete the CRM profile.
            Dim seatReleased As Boolean = store IsNot Nothing AndAlso store.license_data IsNot Nothing AndAlso
                String.IsNullOrEmpty(If(store.license_data.board_id, "").Trim()) AndAlso String.IsNullOrEmpty(If(store.license_data.bios_id, "").Trim())
            txtCustomerID.Enabled = seatReleased
            txtFrimName.Enabled = IsMissingProfileValue(txtFrimName.Text)
            txtfullAddress.Enabled = IsMissingProfileValue(txtfullAddress.Text)
            txtcity.Enabled = IsMissingProfileValue(txtcity.Text)
            txtState.Enabled = IsMissingProfileValue(txtState.Text)
            txtMobile1.Enabled = IsMissingProfileValue(txtMobile1.Text)
            txtMobile2.Enabled = IsMissingProfileValue(txtMobile2.Text)
            ' A released seat must be able to submit a new contact email.
            ' Also allow filling the field on an older license that has no email yet.
            txtEmail.Enabled = seatReleased OrElse String.IsNullOrEmpty(If(txtEmail.Text, "").Trim())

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
        If Not RequireActivationDetails() Then Return

        Dim boardId As String = AccentStorageHelper.GetLicenseBoardID().Trim()
        Dim biosId As String = AccentStorageHelper.GetBiosID().Trim()
        If boardId = "" OrElse String.IsNullOrEmpty(Environment.MachineName) OrElse Environment.MachineName.Trim() = "" Then
            MsgBox("Aadhat could not read a valid motherboard or BIOS ID, or PC Name. The request file was not created.", vbCritical, "PC Details Missing")
            Return
        End If

        Dim requestData As New LicenseData With {
            .board_id = boardId,
            .bios_id = biosId,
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
        If Not RequireValidEmail() Then Return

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

    Private Function IsValidEmailAddress(value As String) As Boolean
        Dim normalizedEmail As String = If(value, "").Trim()
        If normalizedEmail = "" Then Return False

        Try
            Dim emailAddress As New System.Net.Mail.MailAddress(normalizedEmail)
            Return String.Equals(emailAddress.Address, normalizedEmail, StringComparison.OrdinalIgnoreCase)
        Catch
            Return False
        End Try
    End Function

    Private Function RequireValidEmail() As Boolean
        Return RequireValidEmail(txtEmail.Text)
    End Function

    Private Function RequireValidEmail(ByVal value As String) As Boolean
        If IsValidEmailAddress(value) Then Return True

        txtEmail.Enabled = True
        MsgBox("Enter a valid Email address before activating or importing a license.", vbExclamation, "Invalid Email")
        txtEmail.Focus()
        txtEmail.SelectAll()
        Return False
    End Function

    Private Function RequireActivationDetails() As Boolean
        Dim fields As TextBox() = {txtFrimName, txtfullAddress, txtcity, txtState, txtMobile1, txtMobile2}
        Dim labels As String() = {"Company Name", "Full Address", "City", "State", "Mobile 1", "Mobile 2"}

        For index As Integer = 0 To fields.Length - 1
            If IsMissingProfileValue(fields(index).Text) Then
                fields(index).Enabled = True
                MsgBox("Please enter " & labels(index) & " before continuing.", vbExclamation, "Required Details")
                fields(index).Focus()
                fields(index).SelectAll()
                Return False
            End If
        Next

        Return RequireValidEmail(txtEmail.Text)
    End Function

    Private Function IsMissingProfileValue(ByVal value As String) As Boolean
        Dim normalizedValue As String = If(value, "").Trim()
        Return normalizedValue = "" OrElse String.Equals(normalizedValue, "Not Set", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function ActivateBaseLicense(ByVal data As LicenseData) As CustomerActivationResponse
        Dim rawResponse As String = AccentStorageHelper.SaveLicense(data)
        Dim response As CustomerActivationResponse = Nothing
        Try
            response = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CustomerActivationResponse)(rawResponse)
        Catch
        End Try
        Return response
    End Function

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

        Dim inputKey As String = txtLicKey.Text.Trim()
        Dim activationEmail As String = If(txtEmail.Text, "").Trim()

        If inputKey = "" Then
            MsgBox("Please enter License / AMC Key or Customer Code!", vbExclamation)
            Exit Sub
        End If

        If Not RequireActivationDetails() Then Exit Sub

        Dim store = AccentStorageHelper.LoadStore()
        Dim filePath As String = Application.StartupPath & "\coreaccess.smx"

        '==============================================================
        ' SMART DECISION BASED ON INPUT FORMAT
        '==============================================================

        '-------------------------------
        ' CASE A : CUSTOMER CODE (6 DIGIT)
        '-------------------------------
        If IsCustomerCode(inputKey) Then

            Dim retrieved As Boolean = AccentStorageHelper.RetrieveLicenseWithEmail(
                inputKey,
                activationEmail,
                False,
                txtFrimName.Text.Trim(),
                txtfullAddress.Text.Trim(),
                txtcity.Text.Trim(),
                txtState.Text.Trim(),
                txtMobile1.Text.Trim(),
                txtMobile2.Text.Trim())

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
            If String.IsNullOrEmpty(If(store.license_data.board_id, "").Trim()) AndAlso String.IsNullOrEmpty(If(store.license_data.bios_id, "").Trim()) Then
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

            Dim boardId As String = AccentStorageHelper.GetLicenseBoardID()

            If boardId = "" Then
                MsgBox("Unable to read Motherboard ID. License cannot be activated.", vbCritical)
                Exit Sub
            End If

            Dim data As New LicenseData With {
                .license_key = inputKey,
                .product_id = 1,
                .board_id = boardId,
                .bios_id = AccentStorageHelper.GetBiosID(),
                .pc_name = Environment.MachineName,
                .firm_name = txtFrimName.Text,
                .address = txtfullAddress.Text,
                .city = txtcity.Text,
                .state = txtState.Text,
                .mobile1 = txtMobile1.Text,
                .mobile2 = txtMobile2.Text,
                .email = txtEmail.Text.Trim()
            }

            Dim respObj As CustomerActivationResponse = ActivateBaseLicense(data)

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
             .board_id = AccentStorageHelper.GetLicenseBoardID(),
             .bios_id = AccentStorageHelper.GetBiosID(),
             .email = txtEmail.Text.Trim(),
             .firm_name = txtFrimName.Text.Trim(),
             .address = txtfullAddress.Text.Trim(),
             .city = txtcity.Text.Trim(),
             .state = txtState.Text.Trim(),
             .mobile1 = txtMobile1.Text.Trim(),
             .mobile2 = txtMobile2.Text.Trim(),
             .pc_name = Environment.MachineName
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
