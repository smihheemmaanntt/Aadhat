Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Security.Cryptography
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports System.Management
Imports System.Linq

'=====================================================
' MODELS
'=====================================================
Public Class LicenseData
    Public Property firm_name As String
    Public Property address As String
    Public Property city As String
    Public Property state As String
    Public Property mobile1 As String
    Public Property mobile2 As String
    Public Property email As String
    Public Property license_key As String
    Public Property product_id As Integer
    Public Property pc_name As String
    Public Property board_id As String
    Public Property board_ids As String
    Public Property bios_id As String
End Class

Public Class CustomerActivationResponse
    Public Property status As String
    Public Property code As String
    Public Property message As String
    Public Property customer_code As String

    Public Property firm_name As String
    Public Property city As String
    Public Property state As String
    Public Property mobile1 As String
    Public Property mobile2 As String
    Public Property email As String
    Public Property address As String

    Public Property activation_date As String
    Public Property license_effective_from As String

    ' 🔥 EXACT NAMES AS API
    Public Property license_expiry_date As String
    Public Property license_expiry As String
    Public Property expires_on As String

    Public Property license_type As String
    Public Property lan_supported As String
    Public Property user_limit As Integer
    Public Property board_ids As String
    Public Property board_bindings As List(Of LicenseBoardBinding)
End Class

Public Class LicenseBoardBinding
    Public Property board_id As String
    Public Property bios_id As String
End Class


Public Class AmcActivationResponse
    Public Property status As String
    Public Property message As String
    Public Property activation_date As String
    Public Property amc_start_date As String
    Public Property amc_end_date As String
    Public Property amc_days As Integer
End Class

Public Class AmcData
    Public Property customer_code As String
    Public Property license_key As String
    Public Property product_id As Integer
    Public Property board_id As String
    Public Property bios_id As String
    Public Property email As String
    Public Property firm_name As String
    Public Property address As String
    Public Property city As String
    Public Property state As String
    Public Property mobile1 As String
    Public Property mobile2 As String
    Public Property pc_name As String
    Public Property activation_date As String
    Public Property amc_start As String
    Public Property amc_end As String
    Public Property amc_days As Integer
    Public Property status As String
End Class

Public Class ResponseData
    Public Property status As String
    Public Property message As String
    Public Property customer_code As String
    Public Property activation_date As String
    Public Property license_effective_from As String
    Public Property license_expiry_date As String
    Public Property license_expiry As String
    Public Property expires_on As String
    Public Property license_type As String
    Public Property lan_supported As String
    Public Property user_limit As Integer
    Public Property license_mode As String
    Public Property board_ids As String
    Public Property board_bindings As List(Of LicenseBoardBinding)
End Class

Public Class FinalStore
    Public Property license_data As LicenseData
    Public Property response_data As ResponseData
    Public Property amc As List(Of AmcData)
    Public Property is_blocked As Boolean
End Class

Public Class LicenseReleaseResponse
    Public Property status As String
    Public Property message As String
    Public Property affected_rows As Integer
    Public Property remaining_board_ids As List(Of String)
    Public Property remaining_board_bindings As List(Of LicenseBoardBinding)
End Class

'=====================================================
' MAIN HELPER
'=====================================================
Public Class AccentStorageHelper

    Private Shared storePath As String = Path.Combine(Application.StartupPath, "coreaccess.smx")
    Private Shared AES_KEY As String = "12345678901234567890123456789012"
    Private Shared AES_IV As String = "1234567890123456"
    Public Shared LastLicenseError As String = ""

    Private Const TLS12 As Integer = 3072
    Private Const TLS11 As Integer = 768

    Public Shared Function IsWindows7() As Boolean
        Try
            Dim v As Version = Environment.OSVersion.Version
            Return v.Major = 6 AndAlso v.Minor = 1
        Catch
            Return False
        End Try
    End Function

    Public Shared Function UseLegacyHttpMode() As Boolean
        Try
            If IsWindows7() Then Return True
            Return File.Exists(Path.Combine(Application.StartupPath, "force_win7_http.txt"))
        Catch
            Return False
        End Try
    End Function

    Public Shared Sub ConfigureSecureConnection()
        Try
            If Not UseLegacyHttpMode() Then Exit Sub
            ServicePointManager.Expect100Continue = False
            ServicePointManager.DefaultConnectionLimit = 20
            ServicePointManager.SecurityProtocol =
                CType(TLS12 Or TLS11, SecurityProtocolType) Or SecurityProtocolType.Tls
        Catch
        End Try
    End Sub

    Private Shared Function GetWindows7FallbackUrl(ByVal url As String) As String
        If Not UseLegacyHttpMode() Then Return url
        If url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
            Return "http://" & url.Substring(8)
        End If
        Return url
    End Function

    '=====================================================
    ' INTERNET CHECK (PING / HTTP)
    '=====================================================
    Public Shared Function IsInternetAvailable() As Boolean
        Try
            ConfigureSecureConnection()
            Dim pingUrl As String = BASE_URL.Trim().Replace("/api/", "/ping.txt")
            pingUrl = GetWindows7FallbackUrl(pingUrl)
            Return WinHttpHelper.IsUrlResponding(pingUrl, True)
        Catch
            Return False
        End Try
    End Function


    '=====================================================
    ' SERVER BLOCK STATUS
    '=====================================================
    Public Shared Function CheckOnlineBlock(customerCode As String) As Boolean?
        Dim responseStatus As Integer = 0
        Try
            If String.IsNullOrEmpty(customerCode) OrElse customerCode.Trim() = "" Then Return Nothing
            ConfigureSecureConnection()

            Dim url As String = GetWindows7FallbackUrl(BlockStatusUrl) & _
                "?customer_code=" & Uri.EscapeDataString(customerCode) & _
                "&board_id=" & Uri.EscapeDataString(GetLicenseBoardID()) & _
                "&bios_id=" & Uri.EscapeDataString(GetBiosID())

            ' A network failure uses the cached local flag; CRM replies are authoritative.
            ' The bounded timeout lets the BIOS-aware endpoint finish before offline fallback.
            Dim json As String = WinHttpHelper.GetData(url, responseStatus, True)
            If String.IsNullOrEmpty(json) Then
                Dim crmReachable As Boolean = responseStatus > 0 OrElse IsInternetAvailable()
                WriteBlockCheckDiagnostic("No block API response; httpStatus=" & responseStatus.ToString() &
                                           "; crmReachable=" & crmReachable.ToString() &
                                           "; cachedBlocked=" & IsLocallyBlocked().ToString())
                If crmReachable Then LastLicenseError = "verification_error"
                Return Nothing
            End If
            If responseStatus < 200 OrElse responseStatus >= 300 Then
                LastLicenseError = "verification_error"
                WriteBlockCheckDiagnostic("Block API returned HTTP " & responseStatus.ToString() & "; login must not use offline fallback.")
                Return Nothing
            End If

            ' Parse the nested response as JSON tokens. The top-level is_blocked
            ' field is legacy-compatible and is true for released/inactive seats
            ' too, so it must never by itself trigger the actual-block message.
            Dim obj As JObject = JObject.Parse(json)

            If obj Is Nothing OrElse obj("status") Is Nothing OrElse
               Convert.ToString(obj("status")).Trim().ToLowerInvariant() <> "success" Then
                LastLicenseError = "verification_error"
                WriteBlockCheckDiagnostic("CRM responded, but block API status was not success.")
                Return Nothing
            End If

            Dim blockReason As String = Convert.ToString(obj("block_reason")).Trim().ToLowerInvariant()
            Dim boardStatus As String = ""
            Dim specificBoard As JObject = TryCast(obj("specific_board"), JObject)
            Dim boardExplicitlyBlocked As Boolean = False
            If specificBoard IsNot Nothing Then
                If specificBoard("status") IsNot Nothing Then
                    boardStatus = Convert.ToString(specificBoard("status")).Trim().ToLowerInvariant()
                End If
                If specificBoard("is_blocked") IsNot Nothing Then
                    boardExplicitlyBlocked = JsonTokenIsTrue(specificBoard("is_blocked"))
                End If
            End If

            ' The current CRM endpoint defines top-level is_blocked as an actual
            ' customer/seat block. Keep nested fields for backward compatibility.
            Dim responseExplicitlyBlocked As Boolean = JsonTokenIsTrue(obj("is_blocked"))
            Dim customerExplicitlyBlocked As Boolean = False
            Dim customerBlockedToken As JToken = obj.SelectToken("block_status.customer_blocked")
            If customerBlockedToken IsNot Nothing Then
                customerExplicitlyBlocked = JsonTokenIsTrue(customerBlockedToken)
            End If

            Dim boardUnauthorized As Boolean = False
            If obj("board_authorized") IsNot Nothing Then
                boardUnauthorized = Not JsonTokenIsTrue(obj("board_authorized"))
            End If
            Dim licenseUnavailable As Boolean = False
            If obj("can_use_license") IsNot Nothing Then
                licenseUnavailable = Not JsonTokenIsTrue(obj("can_use_license"))
            End If

            Dim explicitlyBlocked As Boolean = responseExplicitlyBlocked OrElse
                                               customerExplicitlyBlocked OrElse
                                               boardExplicitlyBlocked OrElse
                                               boardStatus = "blocked" OrElse
                                               blockReason = "customer is blocked" OrElse
                                               blockReason = "board is blocked"
            Dim releasedSeat As Boolean = boardStatus = "inactive" OrElse
                                          boardStatus = "not_found" OrElse
                                          blockReason.Contains("inactive") OrElse
                                          blockReason.Contains("released") OrElse
                                          blockReason.Contains("not_found") OrElse
                                          blockReason.Contains("not found")
            Dim apiBlocked As Boolean = explicitlyBlocked OrElse
                                        releasedSeat OrElse
                                        boardUnauthorized OrElse licenseUnavailable

            If apiBlocked Then
                If explicitlyBlocked Then
                    LastLicenseError = "blocked"
                ElseIf releasedSeat Then
                    LastLicenseError = "released"
                Else
                    LastLicenseError = "not_authorized"
                End If
            End If

            ' Persist only actual blocks. CRM is authoritative for release state:
            ' remove stale local binding whenever it reports this board released.
            Dim cacheSaved As Boolean = SetLocalBlock(explicitlyBlocked)
            WriteBlockCheckDiagnostic("CRM HTTP " & responseStatus.ToString() &
                                       "; customerBlocked=" & customerExplicitlyBlocked.ToString() &
                                       "; responseBlocked=" & responseExplicitlyBlocked.ToString() &
                                       "; boardStatus=" & boardStatus &
                                       "; decision=" & If(apiBlocked, "BLOCK", "ALLOW") &
                                       "; cachedFlagSaved=" & cacheSaved.ToString())
            If releasedSeat AndAlso Not explicitlyBlocked Then
                RemoveReleasedBoardFromLocalStore(GetLicenseBoardID(), GetBiosID())
            End If
            Return apiBlocked
        Catch ex As Exception
            If responseStatus > 0 Then LastLicenseError = "verification_error"
            WriteBlockCheckDiagnostic("Block check exception; httpStatus=" & responseStatus.ToString() &
                                       "; message=" & ex.Message)
            Return Nothing
        End Try
    End Function

    Private Shared Function JsonTokenIsTrue(ByVal token As JToken) As Boolean
        If token Is Nothing Then Return False
        Select Case token.Type
            Case JTokenType.Boolean
                Return token.Value(Of Boolean)()
            Case JTokenType.Integer, JTokenType.Float
                Return Convert.ToDouble(token.ToString(), System.Globalization.CultureInfo.InvariantCulture) <> 0
            Case JTokenType.String
                Dim textValue As String = token.ToString().Trim()
                Return String.Equals(textValue, "true", StringComparison.OrdinalIgnoreCase) OrElse
                       textValue = "1" OrElse
                       String.Equals(textValue, "yes", StringComparison.OrdinalIgnoreCase)
            Case Else
                Return False
        End Select
    End Function
    '=====================================================
    ' SET LOCAL BLOCK
    '=====================================================
    Public Shared Function SetLocalBlock(status As Boolean) As Boolean
        Try
            Dim store = LoadStore()
            If store Is Nothing OrElse store.license_data Is Nothing OrElse store.response_data Is Nothing Then Return False
            store.is_blocked = status
            SaveStore(store)
            Dim verifiedStore As FinalStore = LoadStore()
            Return verifiedStore IsNot Nothing AndAlso
                   verifiedStore.license_data IsNot Nothing AndAlso
                   verifiedStore.response_data IsNot Nothing AndAlso
                   verifiedStore.is_blocked = status
        Catch ex As Exception
            WriteBlockCheckDiagnostic("Could not save cached block flag; message=" & ex.Message)
            Return False
        End Try
    End Function

    ' Login gate diagnostic. This records which executable directory and
    ' coreaccess file the running copy is actually using, without logging IDs.
    Public Shared Sub LogLoginLicenseGate(ByVal coreAccessPath As String,
                                          ByVal licenseUsable As Boolean,
                                          ByVal cachedBlocked As Boolean,
                                          ByVal licenseError As String)
        Try
            Dim fileState As String = "missing"
            If File.Exists(coreAccessPath) Then
                Dim info As New FileInfo(coreAccessPath)
                fileState = "present; bytes=" & info.Length.ToString() &
                            "; modified=" & info.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")
            End If
            WriteBlockCheckDiagnostic("Login gate; startupPath=" & Application.StartupPath &
                                       "; coreaccess=" & fileState &
                                       "; usable=" & licenseUsable.ToString() &
                                       "; cachedBlocked=" & cachedBlocked.ToString() &
                                       "; result=" & If(licenseError, ""))
        Catch
        End Try
    End Sub

    Private Shared Sub WriteBlockCheckDiagnostic(ByVal message As String)
        Try
            Dim logDirectory As String = Path.Combine(Application.StartupPath, "Errors")
            If Not Directory.Exists(logDirectory) Then Directory.CreateDirectory(logDirectory)
            Dim logPath As String = Path.Combine(logDirectory, "license_block_check.log")
            File.AppendAllText(logPath,
                               DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & " | " & message & Environment.NewLine,
                               New UTF8Encoding(False))
        Catch
        End Try
    End Sub

    Private Shared Sub RemoveReleasedBoardFromLocalStore(ByVal boardId As String, ByVal biosId As String)
        Try
            Dim normalizedBoardId As String = NormalizeBoardId(boardId)
            Dim normalizedBiosId As String = NormalizeBoardId(biosId)
            If normalizedBoardId = "" AndAlso normalizedBiosId = "" Then Return

            Dim store As FinalStore = LoadStore()
            If store Is Nothing Then Return

            store.is_blocked = False
            Dim remainingBoards As String = ""
            If store.response_data IsNot Nothing Then
                remainingBoards = JoinBoardIdsExcluding(store.response_data.board_ids, normalizedBoardId)
                store.response_data.board_ids = remainingBoards
                If store.response_data.board_bindings IsNot Nothing Then
                    Dim retainedBindings As New List(Of LicenseBoardBinding)
                    For Each binding As LicenseBoardBinding In store.response_data.board_bindings
                        If Not MatchesBinding(binding, normalizedBoardId, normalizedBiosId) Then retainedBindings.Add(binding)
                    Next
                    store.response_data.board_bindings = retainedBindings
                End If
            End If

            If store.license_data IsNot Nothing Then
                If (normalizedBoardId <> "" AndAlso NormalizeBoardId(store.license_data.board_id) = normalizedBoardId) OrElse
                   (normalizedBiosId <> "" AndAlso NormalizeBoardId(store.license_data.bios_id) = normalizedBiosId) Then
                    store.license_data.board_id = ""
                    store.license_data.bios_id = ""
                    store.license_data.pc_name = ""
                End If
                If remainingBoards = "" Then
                    remainingBoards = JoinBoardIdsExcluding(store.license_data.board_ids, normalizedBoardId)
                End If
                store.license_data.board_ids = remainingBoards
            End If

            SaveStore(store)
        Catch
        End Try
    End Sub

    Public Shared Function IsLocallyBlocked() As Boolean
        Try
            Dim store = LoadStore()
            If store Is Nothing Then Return False
            Return store.is_blocked
        Catch
            Return False
        End Try
    End Function

    '=====================================================
    ' AES ENCRYPT / DECRYPT
    '=====================================================
    Private Shared Function Encrypt(plain As String) As String
        Using aes As New AesManaged()
            aes.Key = Encoding.ASCII.GetBytes(AES_KEY)
            aes.IV = Encoding.ASCII.GetBytes(AES_IV)
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7
            Dim enc = aes.CreateEncryptor()
            Dim b = Encoding.UTF8.GetBytes(plain)
            Return Convert.ToBase64String(enc.TransformFinalBlock(b, 0, b.Length))
        End Using
    End Function

    Private Shared Function Decrypt(cipher As String) As String
        Try
            Using aes As New AesManaged()
                aes.Key = Encoding.ASCII.GetBytes(AES_KEY)
                aes.IV = Encoding.ASCII.GetBytes(AES_IV)
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                Dim dec = aes.CreateDecryptor()
                Dim b = Convert.FromBase64String(cipher)
                Return Encoding.UTF8.GetString(dec.TransformFinalBlock(b, 0, b.Length))
            End Using
        Catch
            Return ""
        End Try
    End Function

    '=====================================================
    ' LOAD / SAVE STORE
    '=====================================================
    Public Shared Function LoadStore() As FinalStore
        If Not File.Exists(storePath) Then
            Return New FinalStore With {.amc = New List(Of AmcData)}
        End If
        Dim json = Decrypt(File.ReadAllText(storePath))
        If json = "" Then Return New FinalStore With {.amc = New List(Of AmcData)}
        Return DeserializeStore(json)
    End Function

    Public Shared Sub SaveStore(store As FinalStore)
        File.WriteAllText(storePath, Encrypt(JsonConvert.SerializeObject(store, Formatting.Indented)))
    End Sub

    Private Shared Function IsValidStoreFile(ByVal filePath As String) As Boolean
        Try
            If Not File.Exists(filePath) Then Return False
            Dim fi As New FileInfo(filePath)
            If fi.Length < 50 Then Return False

            Dim json As String = Decrypt(File.ReadAllText(filePath))
            If json = "" Then Return False

            Dim store = DeserializeStore(json)
            Return store IsNot Nothing AndAlso store.license_data IsNot Nothing AndAlso store.response_data IsNot Nothing
        Catch
            Return False
        End Try
    End Function

    ' Older coreaccess.smx files store board_ids as comma-separated text.
    ' Some CRM endpoints now return a JSON array. Normalize both shapes before
    ' mapping to the legacy String properties so old and new files remain readable.
    Private Shared Function DeserializeStore(ByVal json As String) As FinalStore
        Dim root As JObject = JObject.Parse(json)
        NormalizeBoardIdsToken(root, "license_data")
        NormalizeBoardIdsToken(root, "response_data")
        Return root.ToObject(Of FinalStore)()
    End Function

    Private Shared Sub NormalizeBoardIdsToken(ByVal root As JObject, ByVal objectName As String)
        Dim data As JObject = TryCast(root(objectName), JObject)
        If data Is Nothing Then Return

        Dim boardIds As JToken = data("board_ids")
        If boardIds Is Nothing OrElse boardIds.Type <> JTokenType.Array Then Return

        Dim values As New List(Of String)
        For Each item As JToken In DirectCast(boardIds, JArray)
            Dim value As String = Convert.ToString(item).Trim()
            If value <> "" Then values.Add(value)
        Next
        data("board_ids") = String.Join(",", values.ToArray())
    End Sub

    ' Read and validate the encrypted coreaccess.smx before deciding whether
    ' the fresh/offline activation option should be available.
    Public Shared Function HasValidLicenseFile() As Boolean
        If Not IsValidStoreFile(storePath) Then Return False
        Try
            Dim store As FinalStore = LoadStore()
            Return store IsNot Nothing AndAlso
                   store.license_data IsNot Nothing AndAlso
                   store.response_data IsNot Nothing AndAlso
                   String.Equals(store.response_data.status, "success", StringComparison.OrdinalIgnoreCase)
        Catch
            Return False
        End Try
    End Function

    ' Offline request contains customer/PC details only. CRM assigns the customer
    ' code and license key after the service provider reviews the imported request.
    Public Shared Function SaveOfflineActivationRequest(ByVal data As LicenseData, ByVal filePath As String) As Boolean
        Try
            If data Is Nothing OrElse String.IsNullOrEmpty(filePath) OrElse filePath.Trim() = "" Then Return False
            Dim request As JObject = JObject.FromObject(New With {
                .format = "AADHAT_OFFLINE_ACTIVATION_REQUEST",
                .version = 2,
                .board_id = data.board_id,
                .bios_id = data.bios_id,
                .pc_name = data.pc_name,
                .firm_name = data.firm_name,
                .address = data.address,
                .city = data.city,
                .state = data.state,
                .mobile1 = data.mobile1,
                .mobile2 = data.mobile2,
                .email = data.email
            })
            ' CRM will assign the customer code and license key after review.
            ' Keep the AES/Base64 envelope compatible with coreaccess.smx.
            File.WriteAllText(filePath, Encrypt(request.ToString(Formatting.Indented)), New UTF8Encoding(False))
            Return True
        Catch ex As Exception
            LastLicenseError = ex.Message
            Return False
        End Try
    End Function

    Public Shared Function ImportOfflineLicenseFile(ByVal filePath As String) As Boolean
        Try
            If Not File.Exists(filePath) Then
                LastLicenseError = "License file was not found."
                Return False
            End If

            Dim plainText As String = Decrypt(File.ReadAllText(filePath, Encoding.UTF8).Trim())
            If String.IsNullOrEmpty(plainText) OrElse plainText.Trim() = "" Then
                LastLicenseError = "The selected file is not a valid Aadhat license file."
                Return False
            End If

            Dim newStore As FinalStore = DeserializeStore(plainText)
            If newStore Is Nothing OrElse newStore.license_data Is Nothing OrElse newStore.response_data Is Nothing Then
                LastLicenseError = "The selected file does not contain complete license data."
                Return False
            End If
            If Not String.Equals(newStore.response_data.status, "success", StringComparison.OrdinalIgnoreCase) Then
                LastLicenseError = "The license file is not activated."
                Return False
            End If
            If newStore.is_blocked Then
                LastLicenseError = "This license is blocked. Contact your service provider."
                Return False
            End If

            Dim currentBoard As String = GetLicenseBoardID().Trim()
            Dim currentBios As String = GetBiosID().Trim()
            Dim storedBoard As String = Convert.ToString(newStore.license_data.board_id).Trim()
            Dim storedBios As String = Convert.ToString(newStore.license_data.bios_id).Trim()
            If Not ((currentBoard <> "" AndAlso String.Equals(currentBoard, storedBoard, StringComparison.OrdinalIgnoreCase)) OrElse
                    (currentBios <> "" AndAlso storedBios <> "" AndAlso String.Equals(currentBios, storedBios, StringComparison.OrdinalIgnoreCase))) Then
                LastLicenseError = "This license file was generated for a different PC."
                Return False
            End If

            If Not String.IsNullOrEmpty(newStore.license_data.pc_name) AndAlso newStore.license_data.pc_name.Trim() <> "" AndAlso
               Not String.Equals(Environment.MachineName.Trim(), newStore.license_data.pc_name.Trim(), StringComparison.OrdinalIgnoreCase) Then
                LastLicenseError = "This license file was generated for a different PC name."
                Return False
            End If

            newStore.amc = If(newStore.amc, New List(Of AmcData))
            Dim previousFile As Byte() = Nothing
            If File.Exists(storePath) Then previousFile = File.ReadAllBytes(storePath)
            SaveStore(newStore)
            If Not IsLicenseUsable() Then
                Dim validationError As String = LastLicenseError
                If previousFile Is Nothing Then
                    File.Delete(storePath)
                Else
                    File.WriteAllBytes(storePath, previousFile)
                End If
                LastLicenseError = validationError
                Return False
            End If
            LastLicenseError = ""
            Return True
        Catch ex As Exception
            LastLicenseError = ex.Message
            Return False
        End Try
    End Function

    Private Shared Function ReadRetrieveError(ByVal responseText As String) As String
        Try
            If String.IsNullOrEmpty(responseText) OrElse responseText.Trim() = "" Then Return ""
            Dim response As JObject = JObject.Parse(responseText)
            Dim responseCode As String = Convert.ToString(response("code")).Trim().ToUpperInvariant()
            Dim message As String = Convert.ToString(response("message")).Trim()
            If message <> "" Then Return message
            Return responseText
        Catch
            Return ""
        End Try
    End Function


    Public Shared Event LicenceStatusChanged(ByVal IsExpired As Boolean)

    Public Shared Function CheckLicence() As Boolean
        Dim IsExpired As Boolean = False
        Try

            Dim count As Integer = clsFun.ExecScalarInt("Select OpenTime from Licence")
            Dim todayDate As Date = CDate(clsFun.GetServerDate)

            If count > 30 Then
                IsExpired = True

            Else
                If count = 0 Then
                    clsFun.ExecNonQuery("Delete From Licence; Insert into Licence(OpenTime,InstallDate) values(1,'" & todayDate.ToString("yyyy-MM-dd") & "')")
                    IsExpired = False

                Else
                    Dim installText As String = clsFun.ExecScalarStr("Select InstallDate from Licence")
                    Dim instDate As Date
                    If Date.TryParse(installText, instDate) = False OrElse instDate = Date.MinValue Then
                        instDate = todayDate
                        clsFun.ExecNonQuery("Update Licence set InstallDate='" & instDate.ToString("yyyy-MM-dd") & "'")
                    End If

                    Dim runningDays As TimeSpan = todayDate.Date.Subtract(instDate.Date)
                    If runningDays.TotalDays >= 7 Then IsExpired = True

                    Dim ledgerDateText As String = clsFun.ExecScalarStr("Select Max(entrydate) from ledger")
                    Dim ledgerMaxDate As Date
                    If Date.TryParse(ledgerDateText, ledgerMaxDate) Then
                        If ledgerMaxDate.Date > instDate.Date.AddMonths(1) Then
                            IsExpired = True
                        End If
                    End If

                    clsFun.ExecNonQuery("Update Licence set OpenTime = OpenTime + 1")
                End If
            End If
        Catch
            IsExpired = False
        End Try

        RaiseEvent LicenceStatusChanged(IsExpired)

        Return IsExpired
    End Function

    '=====================================================
    ' POST JSON
    '=====================================================
    Public Shared Function PostJson(url As String, obj As Object) As String
        ConfigureSecureConnection()

        If UseLegacyHttpMode() Then
            Dim legacyUrl As String = GetWindows7FallbackUrl(url)
            Dim legacyResponse As String = WinHttpHelper.PostJson(legacyUrl, obj)
            If Not String.IsNullOrEmpty(legacyResponse) Then Return legacyResponse
        End If

        Try
            Using wc As New WebClient()
                wc.Headers(HttpRequestHeader.ContentType) = "application/json"
                wc.Headers(HttpRequestHeader.UserAgent) = "Aadhat"
                Return wc.UploadString(url, "POST", JsonConvert.SerializeObject(obj))
            End Using
        Catch ex As Exception
            If UseLegacyHttpMode() Then
                Dim fallbackResponse As String = WinHttpHelper.PostJson(url, obj)
                If Not String.IsNullOrEmpty(fallbackResponse) AndAlso Not fallbackResponse.Contains("secure channel") Then Return fallbackResponse

                Dim fallbackUrl As String = GetWindows7FallbackUrl(url)
                If fallbackUrl <> url Then
                    fallbackResponse = WinHttpHelper.PostJson(fallbackUrl, obj)
                    If Not String.IsNullOrEmpty(fallbackResponse) Then Return fallbackResponse
                End If
            End If

            Return JsonConvert.SerializeObject(New With {
                .status = "error",
                .message = "Server se secure connection nahi ban pa raha. Windows 7 me TLS 1.2/SSL setting enable karke dubara try karein. Details: " & ex.Message
            })
        End Try
    End Function

    '    Public Shared Function PostJson(
    '    url As String,
    '    obj As Object
    ') As String

    '        Return WinHttpHelper.PostJson(url, obj)

    '    End Function

    '=====================================================
    ' SAVE LICENSE (FRESH + RESPONSE DRIVEN STORE)
    '=====================================================
    Public Shared Function SaveLicense(data As LicenseData) As String

        ' BIOS is optional so older clients can keep sending board_id only.
        Dim requestPayload = New With {
            .firm_name = data.firm_name,
            .address = data.address,
            .city = data.city,
            .state = data.state,
            .mobile1 = data.mobile1,
            .mobile2 = data.mobile2,
            .email = data.email,
            .license_key = data.license_key,
            .product_id = data.product_id,
            .pc_name = data.pc_name,
            .board_id = data.board_id,
            .bios_id = data.bios_id,
            .board_ids = data.board_ids
        }
        Dim res = PostJson(ValidateLicenseUrl, requestPayload)
        Dim resp As CustomerActivationResponse = Nothing

        Try
            resp = JsonConvert.DeserializeObject(Of CustomerActivationResponse)(res)
        Catch
            Return JsonConvert.SerializeObject(New With {
                .status = "error",
                .message = "License server se valid response nahi mila."
            })
        End Try

        If resp Is Nothing OrElse resp.status <> "success" Then
            Return res
        End If

        Dim store = LoadStore()

        ' 🔒 MINIMUM MACHINE BINDING (NO BOARDS HERE)
        Dim storedBoardId As String = If(String.IsNullOrEmpty(If(data.board_id, "").Trim()), GetLicenseBoardID(), data.board_id)
        Dim storedBiosId As String = If(String.IsNullOrEmpty(If(data.bios_id, "").Trim()), GetBiosID(), data.bios_id)
        store.license_data = New LicenseData With {
            .license_key = data.license_key,
            .product_id = data.product_id,
            .pc_name = data.pc_name,
            .board_id = storedBoardId,
            .bios_id = storedBiosId
        }

        ' 🔥 CUSTOMER PROFILE – SERVER AUTHORITY
        store.license_data.firm_name = resp.firm_name
        store.license_data.address = resp.address
        store.license_data.city = resp.city
        store.license_data.state = resp.state
        store.license_data.mobile1 = resp.mobile1
        store.license_data.mobile2 = resp.mobile2
        store.license_data.email = resp.email

        ' 🔥 BOARD LIST – SERVER ONLY
        store.license_data.board_ids = resp.board_ids

        ' 🔥 RESPONSE MASTER DATA
        store.response_data = New ResponseData With {
            .status = resp.status,
            .message = resp.message,
            .customer_code = resp.customer_code,
            .activation_date = resp.activation_date,
            .license_effective_from = If(String.IsNullOrEmpty(resp.license_effective_from), resp.activation_date, resp.license_effective_from),
            .license_expiry_date = resp.license_expiry_date,
            .license_expiry = resp.license_expiry,
            .expires_on = resp.expires_on,
            .license_type = resp.license_type,
            .lan_supported = resp.lan_supported,
            .user_limit = resp.user_limit,
            .license_mode = If(resp.user_limit > 1, "Multi User", "Single User"),
            .board_ids = resp.board_ids,
            .board_bindings = resp.board_bindings
        }

        ' Older API deployments may not return the pair array yet. Preserve
        ' this machine's binding while keeping the server seat list authoritative.
        If store.response_data.board_bindings Is Nothing OrElse store.response_data.board_bindings.Count = 0 Then
            store.response_data.board_bindings = New List(Of LicenseBoardBinding) From {
                New LicenseBoardBinding With {.board_id = storedBoardId, .bios_id = storedBiosId}
            }
        End If

        SaveStore(store)
        Return res
    End Function


    '=====================================================
    ' SAVE AMC
    '=====================================================
    Public Shared Function SaveAmc(data As AmcData) As String
        Dim res = PostJson(ActivateAmcUrl, data)
        Dim resp As AmcActivationResponse = Nothing

        Try
            resp = JsonConvert.DeserializeObject(Of AmcActivationResponse)(res)
        Catch
            Return JsonConvert.SerializeObject(New With {
                .status = "error",
                .message = "AMC server se valid response nahi mila."
            })
        End Try

        If resp Is Nothing Then Return res
        If resp.status <> "success" Then Return res

        Dim store = LoadStore()
        If store Is Nothing OrElse store.license_data Is Nothing OrElse store.response_data Is Nothing Then
            LastLicenseError = "Local license data is missing after AMC activation."
            Return JsonConvert.SerializeObject(New With {.status = "error", .message = LastLicenseError})
        End If
        store.response_data.expires_on = resp.amc_end_date
        store.license_data.email = If(data.email, "").Trim()
        If Not String.IsNullOrEmpty(If(data.firm_name, "").Trim()) Then store.license_data.firm_name = data.firm_name.Trim()
        If Not String.IsNullOrEmpty(If(data.address, "").Trim()) Then store.license_data.address = data.address.Trim()
        If Not String.IsNullOrEmpty(If(data.city, "").Trim()) Then store.license_data.city = data.city.Trim()
        If Not String.IsNullOrEmpty(If(data.state, "").Trim()) Then store.license_data.state = data.state.Trim()
        If Not String.IsNullOrEmpty(If(data.mobile1, "").Trim()) Then store.license_data.mobile1 = data.mobile1.Trim()
        If Not String.IsNullOrEmpty(If(data.mobile2, "").Trim()) Then store.license_data.mobile2 = data.mobile2.Trim()
        If Not String.IsNullOrEmpty(If(data.board_id, "").Trim()) Then store.license_data.board_id = data.board_id.Trim()
        If Not String.IsNullOrEmpty(If(data.bios_id, "").Trim()) Then store.license_data.bios_id = data.bios_id.Trim()
        If Not String.IsNullOrEmpty(If(data.pc_name, "").Trim()) Then store.license_data.pc_name = data.pc_name.Trim()
        If store.amc Is Nothing Then store.amc = New List(Of AmcData)
        If store.response_data.board_bindings Is Nothing Then store.response_data.board_bindings = New List(Of LicenseBoardBinding)
        Dim requestedBoardId As String = NormalizeBoardId(data.board_id)
        Dim requestedBiosId As String = NormalizeBoardId(data.bios_id)
        Dim localBinding As LicenseBoardBinding = Nothing
        For Each binding As LicenseBoardBinding In store.response_data.board_bindings
            If binding Is Nothing Then Continue For
            If (requestedBoardId <> "" AndAlso NormalizeBoardId(binding.board_id) = requestedBoardId) OrElse
               (requestedBiosId <> "" AndAlso NormalizeBoardId(binding.bios_id) = requestedBiosId) Then
                localBinding = binding
                Exit For
            End If
        Next
        If localBinding Is Nothing Then
            localBinding = New LicenseBoardBinding With {.board_id = data.board_id, .bios_id = data.bios_id}
            store.response_data.board_bindings.Add(localBinding)
        ElseIf Not String.IsNullOrEmpty(If(data.bios_id, "").Trim()) Then
            localBinding.bios_id = data.bios_id.Trim()
        End If
        Dim refreshedAmc As New AmcData With {
            .customer_code = store.response_data.customer_code,
            .product_id = data.product_id,
            .license_key = data.license_key,
            .activation_date = resp.activation_date,
            .amc_start = resp.amc_start_date,
            .amc_end = resp.amc_end_date,
            .amc_days = resp.amc_days,
            .board_id = data.board_id,
            .bios_id = data.bios_id,
            .status = "AMC Activated"
        }
        Dim existingAmcIndex As Integer = -1
        For i As Integer = 0 To store.amc.Count - 1
            If store.amc(i) IsNot Nothing AndAlso String.Equals(If(store.amc(i).license_key, "").Trim(), If(data.license_key, "").Trim(), StringComparison.OrdinalIgnoreCase) Then
                existingAmcIndex = i
                Exit For
            End If
        Next
        If existingAmcIndex >= 0 Then
            store.amc(existingAmcIndex) = refreshedAmc
        Else
            store.amc.Add(refreshedAmc)
        End If
        SaveStore(store)
        Return res
    End Function

    '=====================================================
    ' RELEASE BOARD ONLY
    '=====================================================
    Public Shared Function ReleaseBoardOnly() As Boolean
        Try
            Dim store = LoadStore()
            If store Is Nothing OrElse store.response_data Is Nothing OrElse store.license_data Is Nothing Then
                LastLicenseError = "Local license data is missing."
                Return False
            End If

            Dim boardId As String = GetLicenseBoardID()
            If String.IsNullOrEmpty(boardId) Then
                LastLicenseError = "Unable to read this PC's motherboard ID."
                Return False
            End If

            Dim payload = New With {
                .customer_code = store.response_data.customer_code,
                .license_key = store.license_data.license_key,
                .board_id = boardId,
                .bios_id = GetBiosID(),
                .action = "revoke_board",
                .reason = "Released from VB app"
            }
            Dim res = PostJson(ReleaseLicenseUrl, payload)
            Dim response As LicenseReleaseResponse = Nothing
            Try
                response = JsonConvert.DeserializeObject(Of LicenseReleaseResponse)(res)
            Catch
            End Try

            If response Is Nothing OrElse response.status <> "success" OrElse response.affected_rows <> 1 Then
                LastLicenseError = If(response Is Nothing OrElse String.IsNullOrEmpty(response.message),
                                      "CRM did not confirm that this PC's license was released.",
                                      response.message)
                Return False
            End If

            ' CRM has confirmed release. Remove this PC from the local
            ' authorization list without marking the license as blocked.
            store.is_blocked = False
            ' Remove this machine binding from the local encrypted store so the
            ' old PC returns to the license/apply screen after a successful
            ' release. Other LAN seats remain listed and usable.
            If store.license_data IsNot Nothing Then
                store.license_data.board_id = ""
                store.license_data.bios_id = ""
                store.license_data.pc_name = ""
            End If
            Dim activeBoards As String = ""
            If response.remaining_board_ids IsNot Nothing Then
                activeBoards = String.Join(",", response.remaining_board_ids.ToArray())
            ElseIf store.response_data IsNot Nothing Then
                activeBoards = String.Join(",", SplitBoardIds(store.response_data.board_ids).
                    Where(Function(id) id <> NormalizeBoardId(boardId)).ToArray())
            End If
            If store.response_data IsNot Nothing Then store.response_data.board_ids = activeBoards
            If store.response_data IsNot Nothing AndAlso response.remaining_board_bindings IsNot Nothing Then
                store.response_data.board_bindings = response.remaining_board_bindings
            End If
            If store.license_data IsNot Nothing Then store.license_data.board_ids = activeBoards
            SaveStore(store)
            LastLicenseError = ""
            Return True
        Catch
            LastLicenseError = "Could not contact CRM to release this PC's license."
            Return False
        End Try
    End Function

    '=====================================================
    ' RETRIEVE LICENSE
    '=====================================================
    ' Backward-compatible overloads for existing callers. Calls that do not
    ' provide an email are stopped by RetrieveLicenseWithEmail's guard.
    Public Shared Function RetrieveLicense(customerCode As String, Optional confirmTransfer As Boolean = False) As Boolean
        Return RetrieveLicenseWithEmail(customerCode, "", confirmTransfer)
    End Function

    Public Shared Function RetrieveLicense(customerCode As String, confirmTransfer As Boolean, email As String) As Boolean
        Return RetrieveLicenseWithEmail(customerCode, email, confirmTransfer)
    End Function

    Public Shared Function RetrieveLicense(customerCode As String, email As String, confirmTransfer As Boolean) As Boolean
        Return RetrieveLicenseWithEmail(customerCode, email, confirmTransfer)
    End Function

    Public Shared Function RetrieveLicenseWithEmail(customerCode As String, email As String, confirmTransfer As Boolean,
                                                    Optional firmName As String = "", Optional address As String = "",
                                                    Optional city As String = "", Optional state As String = "",
                                                    Optional mobile1 As String = "", Optional mobile2 As String = "") As Boolean
        LastLicenseError = ""
        Try
            If String.IsNullOrEmpty(If(email, "").Trim()) Then
                LastLicenseError = "A valid email address is required to retrieve the license."
                Return False
            End If

            If Not IsInternetAvailable() AndAlso Not UseLegacyHttpMode() Then
                LastLicenseError = "Internet connection is unavailable."
                Return False
            End If
            ConfigureSecureConnection()

            Dim currentStore As FinalStore = LoadStore()
            Dim currentLicenseKey As String = ""
            If currentStore IsNot Nothing AndAlso currentStore.license_data IsNot Nothing Then
                currentLicenseKey = currentStore.license_data.license_key
            End If

            Dim url As String = GetWindows7FallbackUrl(RetrieveLicenseUrl) & _
                "?customer_code=" & Uri.EscapeDataString(customerCode) & _
                "&license_key=" & Uri.EscapeDataString(If(currentLicenseKey, "")) & _
                "&email=" & Uri.EscapeDataString(If(email, "").Trim()) & _
                "&firm_name=" & Uri.EscapeDataString(If(firmName, "").Trim()) & _
                "&address=" & Uri.EscapeDataString(If(address, "").Trim()) & _
                "&city=" & Uri.EscapeDataString(If(city, "").Trim()) & _
                "&state=" & Uri.EscapeDataString(If(state, "").Trim()) & _
                "&mobile1=" & Uri.EscapeDataString(If(mobile1, "").Trim()) & _
                "&mobile2=" & Uri.EscapeDataString(If(mobile2, "").Trim()) & _
                "&board_id=" & Uri.EscapeDataString(AccentStorageHelper.GetLicenseBoardID()) & _
                "&bios_id=" & Uri.EscapeDataString(AccentStorageHelper.GetBiosID()) & _
                "&pc_name=" & Uri.EscapeDataString(Environment.MachineName) & _
                If(confirmTransfer, "&confirm_transfer=1", "")

            Dim tempPath As String = storePath & ".tmp"
            If File.Exists(tempPath) Then File.Delete(tempPath)

            If UseLegacyHttpMode() Then
                If Not WinHttpHelper.DownloadFile(url, tempPath) Then
                    LastLicenseError = ReadRetrieveError(WinHttpHelper.GetData(url, False))
                    If LastLicenseError = "" Then LastLicenseError = "Legacy HTTP download failed. Check the CRM endpoint and server response."
                    Return False
                End If
            Else
                Using wc As New WebClient()
                    wc.Headers(HttpRequestHeader.ContentType) = "application/octet-stream"
                    Dim data = wc.DownloadData(url)
                    If data Is Nothing OrElse data.Length < 50 Then
                        LastLicenseError = "CRM returned an empty or incomplete license file."
                        Return False
                    End If
                    File.WriteAllBytes(tempPath, data)
                End Using
            End If

            If Not IsValidStoreFile(tempPath) Then
                If File.Exists(tempPath) Then File.Delete(tempPath)
                LastLicenseError = "CRM response was downloaded but could not be decrypted as a valid license file."
                Return False
            End If

            If File.Exists(storePath) Then File.Delete(storePath)
            File.Move(tempPath, storePath)
            LastLicenseError = ""
            Return True
        Catch ex As Exception
            LastLicenseError = ex.Message
            Dim webEx As WebException = TryCast(ex, WebException)
            If webEx IsNot Nothing AndAlso webEx.Response IsNot Nothing Then
                Try
                    Using responseStream As Stream = webEx.Response.GetResponseStream()
                        If responseStream IsNot Nothing Then
                            Using reader As New StreamReader(responseStream)
                                Dim responseText As String = reader.ReadToEnd()
                                If Not String.IsNullOrEmpty(responseText) Then
                                    LastLicenseError = ReadRetrieveError(responseText)
                                    If LastLicenseError = "" Then LastLicenseError = responseText
                                End If
                            End Using
                        End If
                    End Using
                Catch
                End Try
            End If

            If UseLegacyHttpMode() Then
                Try
                    Dim currentStore As FinalStore = LoadStore()
                    Dim currentLicenseKey As String = ""
                    If currentStore IsNot Nothing AndAlso currentStore.license_data IsNot Nothing Then
                        currentLicenseKey = currentStore.license_data.license_key
                    End If

                    Dim url As String = GetWindows7FallbackUrl(RetrieveLicenseUrl) & _
                        "?customer_code=" & Uri.EscapeDataString(customerCode) & _
                        "&license_key=" & Uri.EscapeDataString(If(currentLicenseKey, "")) & _
                        "&email=" & Uri.EscapeDataString(If(email, "").Trim()) & _
                        "&firm_name=" & Uri.EscapeDataString(If(firmName, "").Trim()) & _
                        "&address=" & Uri.EscapeDataString(If(address, "").Trim()) & _
                        "&city=" & Uri.EscapeDataString(If(city, "").Trim()) & _
                        "&state=" & Uri.EscapeDataString(If(state, "").Trim()) & _
                        "&mobile1=" & Uri.EscapeDataString(If(mobile1, "").Trim()) & _
                        "&mobile2=" & Uri.EscapeDataString(If(mobile2, "").Trim()) & _
                        "&board_id=" & Uri.EscapeDataString(AccentStorageHelper.GetLicenseBoardID()) & _
                        "&bios_id=" & Uri.EscapeDataString(AccentStorageHelper.GetBiosID()) & _
                        "&pc_name=" & Uri.EscapeDataString(Environment.MachineName) & _
                        If(confirmTransfer, "&confirm_transfer=1", "")

                    Dim tempPath As String = storePath & ".tmp"
                    If File.Exists(tempPath) Then File.Delete(tempPath)

                    If WinHttpHelper.DownloadFile(url, tempPath) AndAlso IsValidStoreFile(tempPath) Then
                        If File.Exists(storePath) Then File.Delete(storePath)
                        File.Move(tempPath, storePath)
                        LastLicenseError = ""
                        Return True
                    End If

                    If File.Exists(tempPath) Then File.Delete(tempPath)
                    Dim retryError As String = ReadRetrieveError(WinHttpHelper.GetData(url, False))
                    If retryError <> "" Then
                        LastLicenseError = retryError
                    Else
                        LastLicenseError = "Legacy HTTP retry failed. " & LastLicenseError
                    End If
                Catch legacyEx As Exception
                    LastLicenseError = "Legacy HTTP retry failed: " & legacyEx.Message
                End Try
            End If
            Return False
        End Try
    End Function

    '=====================================================
    ' CHECK LICENSE
    '=====================================================
    Public Shared Function CheckLicense() As Boolean
        Dim store = LoadStore()
        If store Is Nothing OrElse store.license_data Is Nothing OrElse store.response_data Is Nothing Then Return False
        If store.is_blocked Then Return False

        Dim finalExpiry As Date = GetFinalExpiryDate(store)
        If finalExpiry = Date.MinValue Then Return True

        If finalExpiry <> Date.MinValue AndAlso finalExpiry < Date.Today Then
            Return False
        End If

        Return True
    End Function

    Private Shared Function GetFinalExpiryDate(ByVal store As FinalStore) As Date
        Dim finalExpiry As Date = Date.MinValue
        If store Is Nothing OrElse store.response_data Is Nothing Then Return finalExpiry

        If store.amc IsNot Nothing AndAlso store.amc.Count > 0 Then
            ' Preserve legacy behavior: the most recently appended AMC row is
            ' authoritative, and its end date takes precedence over base expiry.
            Date.TryParse(store.amc(store.amc.Count - 1).amc_end, finalExpiry)
        Else
            Date.TryParse(store.response_data.expires_on, finalExpiry)
        End If
        Return finalExpiry
    End Function

    Public Shared Function IsTrialMode() As Boolean
        Try
            Dim store = LoadStore()
            If store Is Nothing OrElse store.license_data Is Nothing OrElse store.response_data Is Nothing Then Return True
            If store.is_blocked OrElse IsLocallyBlocked() Then Return False
            Return GetFinalExpiryDate(store) = Date.MinValue
        Catch
            Return True
        End Try
    End Function

    Public Shared Function IsOfficialApiAllowed() As Boolean
        Try
            If IsTrialMode() Then Return False
            Return IsLicenseUsable()
        Catch
            Return False
        End Try
    End Function


    '=====================================================
    ' MOTHERBOARD ID
    '=====================================================
    Public Shared Function GetMotherboardID() As String
        Try
            For Each mo As ManagementObject In
                New ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard").Get()
                Return ValidHardwareId(If(mo("SerialNumber"), ""))
            Next
        Catch
        End Try
        Return ""
    End Function

    Public Shared Function GetBiosID() As String
        Try
            Using searcher As New ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BIOS")
                For Each bios As ManagementObject In searcher.Get()
                    If bios("SerialNumber") IsNot Nothing Then Return ValidHardwareId(bios("SerialNumber"))
                Next
            End Using
        Catch
        End Try
        Return ""
    End Function

    ' board_id remains the seat's legacy primary key. BIOS is sent separately;
    ' if the board serial is unavailable, use a namespaced BIOS value as board_id
    ' so older clients/CRM versions can still treat it as one seat.
    Public Shared Function GetLicenseBoardID() As String
        Dim boardId As String = GetMotherboardID()
        If boardId <> "" Then Return boardId
        Dim biosId As String = GetBiosID()
        If biosId <> "" Then Return "BIOS:" & biosId

        ' Some PCs report only generic OEM values (NA / To Be Filled by OEM).
        ' Use Windows' stable per-installation identifier as a last-resort seat
        ' ID so those machines can register without treating the placeholder as
        ' a real, shared motherboard or BIOS serial.
        Dim machineGuid As String = GetWindowsMachineGuid()
        If machineGuid <> "" Then Return "MACHINEGUID:" & machineGuid

        ' Last-resort fallback for locked-down Windows installs where MachineGuid
        ' cannot be read. This is only reached when both hardware serials are absent.
        Dim machineName As String = If(Environment.MachineName, "").Trim().ToUpperInvariant()
        If machineName <> "" Then Return "PCNAME:" & machineName
        Return ""
    End Function

    Private Shared Function GetWindowsMachineGuid() As String
        Try
            Using machineKey As Microsoft.Win32.RegistryKey =
                Microsoft.Win32.Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Cryptography", False)
                If machineKey IsNot Nothing Then
                    Dim value As String = Convert.ToString(machineKey.GetValue("MachineGuid", "")).Trim()
                    If value <> "" AndAlso Not String.Equals(value, "00000000-0000-0000-0000-000000000000", StringComparison.OrdinalIgnoreCase) Then
                        Return value.ToUpperInvariant()
                    End If
                End If
            End Using
        Catch
        End Try
        Return ""
    End Function

    Private Shared Function ValidHardwareId(value As Object) As String
        If value Is Nothing Then Return ""
        Dim id As String = Convert.ToString(value).Trim().ToUpperInvariant()
        If id = "" Then Return ""
        Dim invalidValues As String() = {"NONE", "UNKNOWN", "DEFAULT STRING", "TO BE FILLED BY O.E.M.",
                                         "TO BE FILLED BY OEM", "SYSTEM SERIAL NUMBER", "N/A", "NA",
                                         "NOT APPLICABLE", "NOT SPECIFIED", "NOT SET", "0", "00000000",
                                         "0000000000000000", "FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF"}
        If invalidValues.Contains(id) Then Return ""
        Return id
    End Function

    Private Shared Function NormalizeBoardId(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Trim().ToUpperInvariant()
    End Function

    Private Shared Function MatchesBinding(binding As LicenseBoardBinding, boardId As String, biosId As String) As Boolean
        If binding Is Nothing Then Return False
        Dim storedBoardId As String = NormalizeBoardId(binding.board_id)
        Dim storedBiosId As String = NormalizeBoardId(binding.bios_id)
        Return (boardId <> "" AndAlso storedBoardId = boardId) OrElse
               (biosId <> "" AndAlso (storedBiosId = biosId OrElse storedBoardId = "BIOS:" & biosId))
    End Function

    Private Shared Function SplitBoardIds(boardIds As String) As List(Of String)
        If String.IsNullOrEmpty(boardIds) Then Return New List(Of String)

        Dim normalizedIds As New List(Of String)
        For Each rawId As String In boardIds.Split(","c)
            Dim normalizedId As String = NormalizeBoardId(rawId)
            If normalizedId <> "" AndAlso Not normalizedIds.Contains(normalizedId) Then normalizedIds.Add(normalizedId)
        Next
        Return normalizedIds
    End Function

    Private Shared Function JoinBoardIdsExcluding(boardIds As String, excludedBoardId As String) As String
        Dim retainedIds As New List(Of String)
        For Each boardId As String In SplitBoardIds(boardIds)
            If boardId <> excludedBoardId Then retainedIds.Add(boardId)
        Next
        Return String.Join(",", retainedIds.ToArray())
    End Function

    '=====================================================
    ' CHECK CURRENT BOARD AUTHORIZATION (MULTI BOARD SAFE)
    '=====================================================
    Public Shared Function EnsureBoardAuthorized() As Boolean
        Dim store = LoadStore()
        If store Is Nothing OrElse store.response_data Is Nothing Then Return False

        Dim currentBoard As String = NormalizeBoardId(GetLicenseBoardID())
        Dim currentBios As String = NormalizeBoardId(GetBiosID())
        If currentBoard = "" AndAlso currentBios = "" Then Return False

        Dim bindings As List(Of LicenseBoardBinding) = store.response_data.board_bindings
        If bindings IsNot Nothing AndAlso bindings.Count > 0 Then
            For Each binding As LicenseBoardBinding In bindings
                If MatchesBinding(binding, currentBoard, currentBios) Then Return True
            Next
            Return False
        End If

        Dim boardIds As String = store.response_data.board_ids
        If String.IsNullOrEmpty(boardIds) AndAlso store.license_data IsNot Nothing Then
            boardIds = store.license_data.board_ids
        End If

        If String.IsNullOrEmpty(boardIds) AndAlso store.license_data IsNot Nothing Then
            boardIds = store.license_data.board_id
        End If

        If String.IsNullOrEmpty(boardIds) Then Return False

        Dim boards = SplitBoardIds(boardIds)
        Return (currentBoard <> "" AndAlso ContainsBoardId(boards, currentBoard)) OrElse
               (currentBios <> "" AndAlso ContainsBoardId(boards, currentBios))
        'Return boards.Contains("123")
    End Function

    Private Shared Function ContainsBoardId(boardIds As List(Of String), value As String) As Boolean
        If boardIds Is Nothing OrElse value = "" Then Return False
        For Each boardId As String In boardIds
            If String.Equals(boardId, value, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function
    '=====================================================
    ' COMPLETE LICENSE GATE CHECK (LOGIN SAFE)
    '=====================================================
    Public Shared Function IsLicenseUsable() As Boolean

        LastLicenseError = ""

        ' License file + structure
        Dim store = LoadStore()
        If store Is Nothing OrElse store.license_data Is Nothing OrElse store.response_data Is Nothing Then
            ' A genuinely absent license file is the legacy trial path. A file
            ' that exists but cannot be read must fail closed; otherwise a
            ' corrupt/foreign coreaccess.smx can bypass the server block check.
            If File.Exists(storePath) Then
                LastLicenseError = "invalid_license"
                WriteBlockCheckDiagnostic("License gate denied: coreaccess.smx exists but has no readable license/response data.")
                Return False
            End If
            LastLicenseError = "trial"
            Return True
        End If

        ' Check the CRM whenever it is reachable. If the server is unavailable,
        ' retain the existing local-license/offline behavior.
        Dim onlineBlock As Boolean? = CheckOnlineBlock(store.response_data.customer_code)
        If Not onlineBlock.HasValue AndAlso LastLicenseError = "verification_error" Then
            Return False
        End If
        If Not onlineBlock.HasValue AndAlso IsLocallyBlocked() Then
            LastLicenseError = "blocked"
            Return False
        End If
        If onlineBlock.HasValue AndAlso onlineBlock.Value Then
            If LastLicenseError = "" Then LastLicenseError = "not_authorized"
            Return False
        End If

        ' Keep the local board list check as an additional consistency guard.
        If Not EnsureBoardAuthorized() Then
            If LastLicenseError = "" Then LastLicenseError = "not_authorized"
            Return False
        End If

        ' Final expiry check (license / AMC)
        If Not CheckLicense() Then
            If GetFinalExpiryDate(store) = Date.MinValue Then
                LastLicenseError = "trial"
                Return True
            End If
            If LastLicenseError = "" Then LastLicenseError = "expired"
            Return False
        End If

        LastLicenseError = ""
        Return True
    End Function
    '=====================================================
    ' GET REMAINING LICENSE / AMC DAYS
    '=====================================================
    Public Shared Function GetRemainingDays() As Integer
        Try
            Dim store = LoadStore()
            If store Is Nothing OrElse store.response_data Is Nothing Then Return 0

            Dim finalExpiry As Date = Date.MinValue

            If store.amc IsNot Nothing AndAlso store.amc.Count > 0 Then
                For Each a In store.amc
                    Dim d As Date
                    If Date.TryParse(a.amc_end, d) AndAlso d > finalExpiry Then
                        finalExpiry = d
                    End If
                Next
            End If

            If finalExpiry = Date.MinValue Then
                Date.TryParse(store.response_data.expires_on, finalExpiry)
            End If

            If finalExpiry = Date.MinValue Then Return 0

            Dim days = CInt((finalExpiry - Date.Today).TotalDays)
            If days < 0 Then days = 0
            Return days

        Catch
            Return 0
        End Try
    End Function

End Class
