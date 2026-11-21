Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Net
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports System.Text
Imports System.Threading
Imports System.Data
Imports System.Data.SQLite
Imports System.Collections.Generic
Imports System.Text.RegularExpressions

Public Class Ledger
    Dim rs As New Resizer
    Dim strSDate As String : Dim strEDate As String
    Dim dDate As DateTime : Dim mskstartDate As String
    Dim mskenddate As String
    Dim whatsappSender As New WhatsAppSender()
    Private WithEvents bgWorker As New System.ComponentModel.BackgroundWorker
    Private isBackgroundWorkerRunning As Boolean = False
    Private Const MobileSendingMethod As String = "From Mobile"

    Private Class OfficialTemplateItem
        Public TemplateCode As String
        Public TemplateName As String
        Public LanguageCode As String
        Public ParameterFields As String
        Public BodyText As String

        Public Overrides Function ToString() As String
            If TemplateCode Is Nothing OrElse TemplateCode.Trim() = "" Then Return TemplateName
            Return TemplateName & " (" & TemplateCode & " / " & LanguageCode & ")"
        End Function
    End Class

    Public Sub New()
        InitializeComponent()
        ConfigureOfficialTemplateSelector()
        clsFun.DoubleBuffered(dg1, True)
        bgWorker.WorkerSupportsCancellation = True
        AddHandler bgWorker.DoWork, AddressOf bgWorker_DoWork
        AddHandler bgWorker.RunWorkerCompleted, AddressOf bgWorker_RunWorkerCompleted
    End Sub
    '  Private opbal As Decimal = 0.0
    Private Sub TxtFromDate_KeyDown(sender As Object, e As KeyEventArgs) Handles cbAccountName.KeyDown, txtFromDate.KeyDown, txttoDate.KeyDown
        If cbAccountName.Focused Then
            If e.KeyCode = Keys.F3 Then
                CreateAccount.MdiParent = MainScreenForm
                CreateAccount.Show()
                clsFun.FillDropDownList(CreateAccount.cbGroup, "Select ID,GroupName FROM AccountGroup Where ID=32 ", "GroupName", "ID", "")
                If Not CreateAccount Is Nothing Then
                    CreateAccount.BringToFront()
                End If
            End If
        End If
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
            e.SuppressKeyPress = True
            'SendKeys.Send("{TAB}")
        End If
        Select Case e.KeyCode
            Case Keys.End
                e.Handled = True
                btnShow.Focus()
        End Select

    End Sub
    Private Sub txtToDate_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txttoDate.Validating
        txttoDate.Text = SmartDate(txttoDate.Text, True, 2)
    End Sub

    Private Sub Ledger_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If isBackgroundWorkerRunning Then
            e.Cancel = True
            Me.Hide()
            ' MessageBox.Show("The process is still running. The form will be hidden instead of closed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Top = 0 : Me.Left = 0
        End If
    End Sub
    Private Sub Ledger_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then If pnlWahtsappNo.Visible = True Then pnlWahtsappNo.Visible = False : Exit Sub
        If e.KeyCode = Keys.Escape Then
            If isBackgroundWorkerRunning Then
                Me.Hide() : Me.Top = 0 : Me.Left = 0
            Else
                Dim msgRslt As MsgBoxResult = MsgBox("Are you Sure Want to Close Entry?", MsgBoxStyle.YesNo, "Aadhat")
                If msgRslt = MsgBoxResult.Yes Then
                    Me.Close() : Exit Sub
                ElseIf msgRslt = MsgBoxResult.No Then
                End If
            End If
        End If

    End Sub

    Private Sub TxtFromDate_GotFocus(sender As Object, e As EventArgs) Handles txtFromDate.GotFocus
        txtFromDate.SelectAll()
    End Sub
    Private Sub txtToDate_GotFocus(sender As Object, e As EventArgs) Handles txttoDate.GotFocus
        txttoDate.SelectAll()
    End Sub
    Public Sub PerformButtonClick()
        btnShow.PerformClick()
    End Sub
    Private Sub Ledger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Top = 0 : Me.Left = 0
        Me.BackColor = Color.FromArgb(247, 220, 111)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True
        clsFun.FillDropDownList(cbAccountName, "Select * From Account_AcGrp", "AccountName", "Id", "")
        Dim mindate = String.Empty : Dim maxdate As String = String.Empty
        TxtFromDate.Text = IIf(mindate <> "", mindate, Date.Today.ToString("dd-MM-yyy"))
        txtToDate.Text = IIf(maxdate <> "", maxdate, Date.Today.ToString("dd-MM-yyy"))
        rowColums()
    End Sub
    Private Sub rowColums()
        dg1.ColumnCount = 10
        dg1.Columns(0).Name = "ID" : dg1.Columns(0).Visible = False
        dg1.Columns(1).Name = "Date" : dg1.Columns(1).Width = 130
        dg1.Columns(2).Name = "Type" : dg1.Columns(2).Width = 150
        dg1.Columns(3).Name = "Account Name" : dg1.Columns(3).Visible = False
        dg1.Columns(4).Name = "Description" : dg1.Columns(4).Width = 545
        dg1.Columns(5).Name = "Debit" : dg1.Columns(5).Width = 100
        dg1.Columns(6).Name = "Credit" : dg1.Columns(6).Width = 100
        dg1.Columns(7).Name = "Balance" : dg1.Columns(7).Width = 150
        dg1.Columns(8).Name = "HindiName" : dg1.Columns(8).Width = 100
        dg1.Columns(9).Name = "HindiItem" : dg1.Columns(9).Width = 100
    End Sub

    Private Sub CrateMarka()
        lblCrate.Text = ""
        lblCrateDetails.Text = ""
        lblCrateDetails.Visible = False
        lblCrate.Visible = False
        Dim cratebal As String = String.Empty
        Dim CrateQty As String = String.Empty

        Dim sql As String = "Select  ((Select ifnull(Sum(Qty),0) From CrateVoucher Where AccountID=Accounts.ID and CrateType='Crate In' and CrateVoucher.Entrydate <='" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "' and AccountID='" & Val(cbAccountName.SelectedValue) & "')" &
      "-(Select ifnull(Sum(Qty),0) From CrateVoucher Where AccountID=Accounts.ID and CrateType='Crate Out' and CrateVoucher.Entrydate <='" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "' and AccountID='" & Val(cbAccountName.SelectedValue) & "')) as  Restbal from Accounts   where Restbal<>0  order by AccountName ;"
        Dim crateTotbal As String = clsFun.ExecScalarStr(sql)

        'lblCrate.Visible = True
        If Val(crateTotbal) <> 0 Then lblCrate.Visible = True
        If Val(crateTotbal) < 0 Then
            lblCrate.Text = "Total Crate : " & Math.Abs(Val(crateTotbal)) & " Out"
        Else
            lblCrate.Text = "Total Crate : " & Math.Abs(Val(crateTotbal)) & " In"
        End If
        dt = clsFun.ExecDataTable("Select CrateID,CrateName FROM CrateVoucher Where EntryDate <= '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "' and AccountID='" & Val(cbAccountName.SelectedValue) & "'  Group by CrateName,AccountID   order by AccountID ")
        Try
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    If Application.OpenForms().OfType(Of Ledger).Any = False Then Exit Sub
                    Application.DoEvents()
                    Dim tmpamtdr1 As String = clsFun.ExecScalarStr("Select sum(Qty) as tot from CrateVoucher where CrateType ='Crate In' and accountID=" & Val(cbAccountName.SelectedValue) & " and CrateID=" & Val(dt.Rows(i)("CrateID").ToString()) & "  and EntryDate <= '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'")
                    Dim tmpamtcr1 As String = clsFun.ExecScalarStr("Select sum(Qty) as tot from CrateVoucher where CrateType ='Crate Out'  and accountID=" & Val(cbAccountName.SelectedValue) & " and CrateID=" & Val(dt.Rows(i)("CrateID").ToString()) & "  and EntryDate <= '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'")
                    tmpamt1 = Val(tmpamtdr1) - Val(tmpamtcr1) '- Val(opbal)
                    Dim tmpamtdr As String = clsFun.ExecScalarStr("Select sum(Qty) as tot from CrateVoucher where CrateType ='Crate In' and accountID=" & Val(cbAccountName.SelectedValue) & " and CrateID=" & Val(dt.Rows(i)("CrateID").ToString()) & " and EntryDate <= '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'")
                    Dim tmpamtcr As String = clsFun.ExecScalarStr("Select sum(Qty) as tot from CrateVoucher where CrateType ='Crate Out'  and accountID=" & Val(cbAccountName.SelectedValue) & " and CrateID=" & Val(dt.Rows(i)("CrateID").ToString()) & " and EntryDate <= '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'")
                    Dim tmpamt As Integer = IIf(Val(tmpamtdr) > Val(tmpamtcr), Val(tmpamtdr) - Val(tmpamtcr), Val(tmpamtcr) - Val(tmpamtdr)) '- Val(opbal)
                    If Val(tmpamtcr) > Val(tmpamtdr) Then
                        cratebal = dt.Rows(i)("Cratename").ToString() & " = " & Math.Abs(Val(tmpamt)) & " Out"
                        CrateQty = CrateQty & " , " & cratebal
                    ElseIf Val(tmpamtcr) < Val(tmpamtdr) Then
                        cratebal = dt.Rows(i)("Cratename").ToString() & " = " & Math.Abs(Val(tmpamt)) & " In"
                        CrateQty = CrateQty & " , " & cratebal
                    End If
                Next
                CrateQty = CrateQty.Trim().TrimStart(",")
                If CrateQty <> "" Then lblCrateDetails.Visible = True
                lblCrateDetails.Text = CrateQty
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Sub ButtonControl()
        For Each b As Button In Me.Controls.OfType(Of Button)()
            If b.Enabled = True Then
                b.Enabled = False
            Else
                b.Enabled = True
            End If
        Next
    End Sub
    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        ButtonControl()
        'RetriveGroupLedger()
        If ckMerge.Checked = True Then
            RetriveMerge() : CrateMarka()
        ElseIf ckWithoutCrate.Checked = True Then
            RetriveWithoutBardana() : CrateMarka()
        Else
            Retrive() : CrateMarka()
        End If
        pnlWahtsappNo.Visible = False
        ButtonControl()
    End Sub
    Private Sub RetriveWithoutBardana()
        Application.DoEvents()
        dg1.Rows.Clear()
        txtOpBal.Text = ""
        Dim ssql As String = String.Empty
        Dim dt As New DataTable : Dim dr As Decimal = 0
        Dim cr As Decimal = 0 : Dim tot As Decimal = 0
        Dim opbal As String = "" : Dim tmpamtdr As String = ""
        Dim tmpamtcr As String = ""
        opbal = clsFun.ExecScalarStr(" Select Round(OpBal,2) FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
        ssql = "Select VourchersID,Entrydate, TransType,AccountName,Remark,RemarkHindi,Narration,round(Amount,2) as Dr,'0' as Cr from Ledger where DC ='D' " & IIf(cbAccountName.SelectedValue > 0, "and AccountID=" & Val(cbAccountName.SelectedValue) & "", "") & " and EntryDate Between '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "' And '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "' and TransType not in ('Crate In','Crate Out')   union all" & _
            " Select VourchersID,Entrydate,  TransType,AccountName,Remark,RemarkHindi,Narration,'0' as Dr,round(Amount,2) as Cr  from Ledger where Dc='C' " & IIf(cbAccountName.SelectedValue > 0, "and AccountID=" & Val(cbAccountName.SelectedValue) & "", "") & " and EntryDate Between '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "' And '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'  and TransType not in ('Crate In','Crate Out')    "
        tmpamtdr = clsFun.ExecScalarStr("Select round(sum(Amount),2) as tot from Ledger where Dc='D' and accountID=" & Val(cbAccountName.SelectedValue) & " and EntryDate < '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "'")
        tmpamtcr = clsFun.ExecScalarStr("Select round(sum(Amount),2) as tot from Ledger where Dc='C' and accountID=" & Val(cbAccountName.SelectedValue) & " and EntryDate < '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "'")
        Dim drcr As String = clsFun.ExecScalarStr(" Select Dc FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
        If drcr = "Dr" Then
            tmpamtdr = Val(opbal) + Val(tmpamtdr)
        Else
            tmpamtcr = Val(opbal) + Val(tmpamtcr)
        End If

        Dim tmpamt As String = IIf(Val(tmpamtdr) > Val(tmpamtcr), Val(tmpamtdr) - Val(tmpamtcr), Val(tmpamtcr) - Val(tmpamtdr)) '- Val(opbal)
        If drcr = "Cr" Then
            opbal = -Val(opbal)
        End If

        'If Val(opbal) < Val(tmpamt) Then
        '    tmpamt = Math.Abs(Val(tmpamt)) + Math.Abs(Val(opbal))
        'Else
        '    tmpamt = Val(opbal) - Math.Abs(Val(tmpamt))
        'End If
        dt = clsFun.ExecDataTable(ssql)
        Dim dvData As DataView = New DataView(dt)
        'dvData.RowFilter = "EntryDate Between '" & TxtFromDate.Text & "' And '" & txtToDate.Text & "'"
        dvData.Sort = " [EntryDate],VourchersID asc"
        dt = dvData.ToTable
        dg1.Rows.Clear()

        opbal = tmpamt
        'If Val(tmpamt) > 0 Then
        '    opbal = Val(tmpamt)
        'Else
        '    opbal = Val(opbal) + Val(tmpamt)
        'End If

        Dim cnt As Integer = clsFun.ExecScalarInt("Select count(*) from LEdger where  accountID=" & Val(cbAccountName.SelectedValue) & " and  EntryDate < '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "'")
        If cnt = 0 Then
            txtOpBal.Text = Format(Math.Abs(Val(opbal)), "0.00") & " " & clsFun.ExecScalarStr(" Select Dc FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
        Else
            If Val(tmpamtcr) > Val(tmpamtdr) Then
                txtOpBal.Text = Format(Math.Abs(Val(opbal)), "0.00") & " Cr"
            Else
                txtOpBal.Text = Format(Math.Abs(Val(opbal)), "0.00") & " Dr"
            End If
            '  txtOpBal.Text = IIf(Val(opbal) > 0, Val(opbal) & " Dr", Math.Abs(Val(opbal)) & " Cr")
        End If
        ''opbal = Val(opbal) + Val(tmpamt)
        '  
        If Val(txtOpBal.Text) > 0 Then
            drcr = txtOpBal.Text.Substring(txtOpBal.Text.Length - 2)
        End If
        ' opbal = Math.Abs(val(opbal))
        Try
            If dt.Rows.Count > 0 Then
                Application.DoEvents()
                For i = 0 To dt.Rows.Count - 1
                    dg1.Rows.Add()
                    With dg1.Rows(i)
                        .Cells(0).Value = dt.Rows(i)("VourchersID").ToString()
                        .Cells(1).Value = Format(dt.Rows(i)("EntryDate"), "dd-MM-yyyy")
                        .Cells(2).Value = dt.Rows(i)("TransType").ToString()
                        .Cells(3).Value = dt.Rows(i)("AccountName").ToString()
                        .Cells(4).Value = dt.Rows(i)("Remark").ToString()
                        .Cells(5).Value = IIf(Format(Val(dt.Rows(i)("Dr").ToString()), "0.00") = 0, "", Format(Val(dt.Rows(i)("Dr").ToString()), "0.00"))
                        .Cells(6).Value = IIf(Format(Val(dt.Rows(i)("Cr").ToString()), "0.00") = 0, "", Format(Val(dt.Rows(i)("Cr").ToString()), "0.00"))
                        .Cells(8).Value = clsFun.ExecScalarStr(" Select OtherName FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
                        ssql = "(Select * FROM Transaction2 AS T INNER JOIN Items AS I ON T.ItemID = I.ID)"
                        If dt.Rows(i)("TransType").ToString() = "Speed Sale" Then
                            'ssql = "Select OtherName ||' = नग  : '||(nug)||', वजन : '|| (weight) ||', भाव '||(rate)||' /- '|| Per ||' = '|| amount as HindiRemark  From " & ssql & "  where AccountID=" & cbAccountName.SelectedValue & " and TransType='" & dt.Rows(i)("TransType").ToString() & "' and EntryDate= '" & Format(dt.Rows(i)("EntryDate"), "yyyy-MM-dd") & "'"
                            .Cells(9).Value = clsFun.ExecScalarStr("Select OtherName ||' = नग  : '||(nug)||', वजन : '|| (weight) ||', भाव '||(rate)||' /- '|| Per ||' = '|| amount From " & ssql & " where VoucherID= " & dt.Rows(i)("VourchersID").ToString() & "")
                        Else
                            .Cells(9).Value = dt.Rows(i)("RemarkHindi").ToString()
                        End If
                        If i = 0 Then
                            If Val(.Cells(5).Value) > 0 Then
                                If drcr = "Dr" Then
                                    tot = Format(Val(Val(opbal) + Val(.Cells(5).Value)), "0.00")
                                Else
                                    tot = Format(Val(Val(.Cells(5).Value) - Val(opbal)), "0.00")
                                    'If Val(.cells(5).value) > Val(opbal) Then
                                    '    tot = Format(Val(Val(.Cells(5).Value) - Val(opbal)), "0.00")
                                    'Else
                                    '    tot = Format(Val(Val(.Cells(5).Value) - Val(opbal)), "0.00")
                                    'End If
                                End If
                            Else
                                If drcr = "Cr" Then
                                    tot = Format(Val(Val(opbal) + Val(.Cells(6).Value)), "0.00")
                                Else
                                    If Val(.cells(6).value) > Val(opbal) Then
                                        tot = Format(Val(Val(.Cells(6).Value) - Val(opbal)), "0.00")
                                    Else
                                        tot = Format(Val(Val(opbal) - Val(.Cells(6).Value)), "0.00")
                                    End If
                                End If
                                If drcr = "Dr" And Val(opbal) > Val(.Cells(6).Value) Then
                                    tot = Math.Round(Val(tot), 2)
                                Else
                                    tot = -Val(tot)
                                End If
                            End If
                        Else
                            tot = tot + IIf(Val(.Cells(5).Value) > 0, Val(.Cells(5).Value), -Val(.Cells(6).Value))
                        End If
                        .Cells(7).Value = IIf(tot > 0, Format(Val(tot), "0.00") & " Dr", Format(Math.Abs(tot), "0.00") & " Cr")
                        dr = dr + Val(.Cells(5).Value)
                        cr = cr + Val(.Cells(6).Value)
                    End With
                Next
            Else
                tot = Format(Val(opbal), "0.00")

            End If
            If drcr = "Dr" Then
                dr = Format(Val(dr) + Math.Abs(Val(opbal)), "0.00")
            Else
                cr = Format(Val(cr) + Math.Abs(Val(opbal)), "0.00")
            End If
            txtDramt.Text = dr.ToString() : txtcrAmt.Text = cr.ToString()
            If dt.Rows.Count = 0 Then
                txtBalAmt.Text = txtOpBal.Text
            Else
                txtBalAmt.Text = IIf(Format(Val(tot), "0.00") >= 0, Format(Val(tot), "0.00") & " Dr", Format(Math.Abs(Val(tot)), "0.00") & " Cr")
            End If
            dt.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly + vbInformation, "AADHAT")
        End Try
        dg1.ClearSelection()
    End Sub

    Private Function ShouldIncludeOpeningBalanceInTotals() As Boolean
        Try
            Return String.Equals(clsFun.ExecScalarStr("Select LedgerOpeningTotal From Controls Limit 1").Trim(), "Yes", StringComparison.OrdinalIgnoreCase)
        Catch
            Return False
        End Try
    End Function

    Private Sub AddOpeningBalanceToTotals(ByRef debitTotal As Decimal, ByRef creditTotal As Decimal)
        If Not ShouldIncludeOpeningBalanceInTotals() Then Return

        Dim openingText As String = If(txtOpBal.Text, String.Empty).Trim()
        Dim openingAmount As Decimal = CDec(Math.Abs(Val(openingText)))
        If openingAmount = 0D Then Return

        If openingText.EndsWith("Dr", StringComparison.OrdinalIgnoreCase) Then
            debitTotal += openingAmount
        ElseIf openingText.EndsWith("Cr", StringComparison.OrdinalIgnoreCase) Then
            creditTotal += openingAmount
        End If
    End Sub

    Private Sub Retrive()
        dg1.Rows.Clear() : txtOpBal.Text = ""
        Dim ssql As String = String.Empty
        Dim dt As New DataTable : Dim dr As Decimal = 0
        Dim cr As Decimal = 0 : Dim tot As Decimal = 0
        Dim opbal As String = "" : Dim tmpamtdr As String = ""
        Dim tmpamtcr As String = ""
        clsFun.ExecNonQuery("PRAGMA cache_size = 10000;")
        Dim drcr As String = clsFun.ExecScalarStr(" Select Dc FROM Accounts WHERE ID= " & Val(cbAccountName.SelectedValue) & "")
        opbal = Val(clsFun.ExecScalarStr("Select Round((Case When DC='Dr' then (ifnull(opbal,0)+(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='D' and Ledger.Entrydate <'" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "')" &
                               "-(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='C' and Ledger.Entrydate <'" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "')) " &
                               " else (ifnull(-(opbal),0)+-(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='C' and Ledger.Entrydate <'" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "')" &
                               " +(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='D' and Ledger.Entrydate <'" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "'))  end),2) as  Restbal from Accounts Where RestBal<>0 and ID=" & Val(cbAccountName.SelectedValue) & " Order by upper(AccountName) ;"))
        ''''''''''''''''''''closing balance'''''''''''''''''''''''''
        txtOpBal.Text = If(Val(opbal) >= 0, Format(Math.Abs(Val(opbal)), "0.00") & " Dr", Format(Math.Abs(Val(opbal)), "0.00") & " Cr")
        ClBal = Val(clsFun.ExecScalarStr("Select Round((Case When DC='Dr' then (ifnull(opbal,0)+(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='D' and Ledger.Entrydate <='" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "')" &
                                 "-(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='C' and Ledger.Entrydate <='" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "')) " &
                                 " else (ifnull(-(opbal),0)+-(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='C' and Ledger.Entrydate <='" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "')" &
                                 " +(Select ifnull(Round(Sum(Amount),2),0) From Ledger Where AccountID=Accounts.ID and DC='D' and Ledger.Entrydate <='" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'))  end),2) as  Restbal from Accounts Where RestBal<>0 and ID=" & Val(cbAccountName.SelectedValue) & " Order by upper(AccountName) ;"))
        txtBalAmt.Text = If(Val(ClBal) >= 0, Format(Math.Abs(Val(ClBal)), "0.00") & " Dr", Format(Math.Abs(Val(ClBal)), "0.00") & " Cr")
        If drcr = "Cr" Then
            opbal = -Val(opbal)
        End If
        ssql = "Select VourchersID,Entrydate, TransType,AccountName,Remark,RemarkHindi,Narration,round(Amount,2) as Dr,'0' as Cr from Ledger where DC ='D' " & IIf(cbAccountName.SelectedValue > 0, "and AccountID=" & Val(cbAccountName.SelectedValue) & "", "") & " and EntryDate Between '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "' And '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'    union all" & _
               " Select VourchersID,Entrydate,  TransType,AccountName,Remark,RemarkHindi,Narration,'0' as Dr,round(Amount,2) as Cr  from Ledger where Dc='C' " & IIf(cbAccountName.SelectedValue > 0, "and AccountID=" & Val(cbAccountName.SelectedValue) & "", "") & " and EntryDate Between '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "' And '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "'"
        dt = clsFun.ExecDataTable(ssql)
        Dim dvData As DataView = New DataView(dt)
        dvData.Sort = " [EntryDate],VourchersID asc"
        dt = dvData.ToTable
        dg1.Rows.Clear()
        Try
            If dt.Rows.Count > 0 Then
                Application.DoEvents()
                For i = 0 To dt.Rows.Count - 1
                    dg1.Rows.Add()
                    With dg1.Rows(i)
                        .Cells(0).Value = dt.Rows(i)("VourchersID").ToString()
                        .Cells(1).Value = Format(dt.Rows(i)("EntryDate"), "dd-MM-yyyy")
                        .Cells(2).Value = dt.Rows(i)("TransType").ToString()
                        .Cells(3).Value = dt.Rows(i)("AccountName").ToString()
                        .Cells(4).Value = dt.Rows(i)("Remark").ToString()
                        .Cells(5).Value = IIf(Format(Val(dt.Rows(i)("Dr").ToString()), "0.00") = 0, "", Format(Val(dt.Rows(i)("Dr").ToString()), "0.00"))
                        .Cells(6).Value = IIf(Format(Val(dt.Rows(i)("Cr").ToString()), "0.00") = 0, "", Format(Val(dt.Rows(i)("Cr").ToString()), "0.00"))
                        .Cells(8).Value = clsFun.ExecScalarStr(" Select OtherName FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
                        ssql = "(Select * FROM Transaction2 AS T INNER JOIN Items AS I ON T.ItemID = I.ID)"
                        .Cells(9).Value = dt.Rows(i)("RemarkHindi").ToString()
                        If i = 0 Then
                            If Val(.Cells(5).Value) > 0 Then
                                If drcr = "Dr" Then
                                    tot = Format(Val(Val(opbal) + Val(.Cells(5).Value)), "0.00")
                                Else
                                    tot = Format(Val(Val(.Cells(5).Value) - Val(opbal)), "0.00")
                                End If
                            Else
                                If drcr = "Cr" Then
                                    tot = Format(Val(Val(opbal) + Val(.Cells(6).Value)), "0.00")
                                Else
                                    If Val(.cells(6).value) > Val(opbal) Then
                                        tot = Format(Val(Val(.Cells(6).Value) - Val(opbal)), "0.00")
                                    Else
                                        tot = Format(Val(Val(opbal) - Val(.Cells(6).Value)), "0.00")
                                    End If
                                End If
                                If drcr = "Dr" And Val(opbal) > Val(.Cells(6).Value) Then
                                    tot = Math.Round(Val(tot), 2)
                                Else
                                    tot = -Val(tot)
                                End If
                            End If
                        Else
                            tot = tot + IIf(Val(.Cells(5).Value) > 0, Val(.Cells(5).Value), -Val(.Cells(6).Value))
                        End If
                        .Cells(7).Value = IIf(tot > 0, Format(Val(tot), "0.00") & " Dr", Format(Math.Abs(tot), "0.00") & " Cr")
                        dr = dr + Val(.Cells(5).Value)
                        cr = cr + Val(.Cells(6).Value)
                    End With
                Next
            Else
                tot = Format(Val(opbal), "0.00")
            End If
            AddOpeningBalanceToTotals(dr, cr)
            If drcr = "Dr" Then
                dr = Format(Val(dr), "0.00")
            Else
                cr = Format(Val(cr), "0.00")
            End If
            txtDramt.Text = dr.ToString() : txtcrAmt.Text = cr.ToString()
            If dt.Rows.Count = 0 Then
                txtBalAmt.Text = txtOpBal.Text
            Else
                txtBalAmt.Text = IIf(Format(Val(tot), "0.00") >= 0, Format(Val(tot), "0.00") & " Dr", Format(Math.Abs(Val(tot)), "0.00") & " Cr")
            End If
            dt.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly + vbInformation, "AADHAT")
        End Try
        dg1.ClearSelection()
    End Sub

    Private Sub RetriveMerge()
        dg1.Rows.Clear() : txtOpBal.Text = ""
        Dim ssql As String = String.Empty
        Dim dt As New DataTable : Dim dr As Decimal = 0
        Dim cr As Decimal = 0 : Dim tot As Decimal = 0
        Dim opbal As String = "" : Dim tmpamtdr As String = ""
        Dim tmpamtcr As String = ""
        clsFun.ExecNonQuery("PRAGMA cache_size = 100000;")
        opbal = clsFun.ExecScalarStr(" Select (OpBal) FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
        ssql = "Select AccountID,VourchersID,Entrydate, TransType,AccountName,Remark,sum(Amount) as Dr,'0' as Cr from Ledger where DC ='D' " & IIf(cbAccountName.SelectedValue > 0, "and AccountID=" & Val(cbAccountName.SelectedValue) & "", "") & " and EntryDate Between '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "' And '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "' Group By EntryDate,TransType   union all" & _
            " Select AccountID,VourchersID,Entrydate,  TransType,AccountName,Remark,'0' as Dr,sum(Amount) as Cr  from Ledger where Dc='C' " & IIf(cbAccountName.SelectedValue > 0, "and AccountID=" & Val(cbAccountName.SelectedValue) & "", "") & " and EntryDate Between '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "' And '" & CDate(txtToDate.Text).ToString("yyyy-MM-dd") & "' Group By EntryDate,TransType    "
        tmpamtdr = clsFun.ExecScalarStr("Select sum(Amount) as tot from Ledger where Dc='D' and accountID=" & Val(cbAccountName.SelectedValue) & " and EntryDate < '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "'")
        tmpamtcr = clsFun.ExecScalarStr("Select sum(Amount) as tot from Ledger where Dc='C' and accountID=" & Val(cbAccountName.SelectedValue) & " and EntryDate < '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "'")
        Dim drcr As String = clsFun.ExecScalarStr(" Select Dc FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
        If drcr = "Dr" Then
            tmpamtdr = Val(opbal) + Val(tmpamtdr)
        Else
            tmpamtcr = Val(opbal) + Val(tmpamtcr)
        End If

        Dim tmpamt As String = IIf(Val(tmpamtdr) > Val(tmpamtcr), Val(tmpamtdr) - Val(tmpamtcr), Val(tmpamtcr) - Val(tmpamtdr)) '- Val(opbal)
        If drcr = "Cr" Then
            opbal = -Val(opbal)
        End If
        dt = clsFun.ExecDataTable(ssql)
        Dim dvData As DataView = New DataView(dt)
        dvData.Sort = " [EntryDate] asc , VourchersID asc "
        dt = dvData.ToTable
        dg1.Rows.Clear()
        opbal = tmpamt
        Dim cnt As Integer = clsFun.ExecScalarInt("Select count(*) from LEdger where  accountID=" & Val(cbAccountName.SelectedValue) & " and  EntryDate < '" & CDate(TxtFromDate.Text).ToString("yyyy-MM-dd") & "'")
        If cnt = 0 Then
            txtOpBal.Text = Format(Math.Abs(Val(opbal)), "0.00") & " " & clsFun.ExecScalarStr(" Select Dc FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
        Else
            If Val(tmpamtcr) > Val(tmpamtdr) Then
                txtOpBal.Text = Format(Math.Abs(Val(opbal)), "0.00") & " Cr"
            Else
                txtOpBal.Text = Format(Math.Abs(Val(opbal)), "0.00") & " Dr"
            End If
        End If
        If Val(txtOpBal.Text) > 0 Then
            drcr = txtOpBal.Text.Substring(txtOpBal.Text.Length - 2)
        End If
        Try
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    'Application.DoEvents()
                    dg1.Rows.Add()
                    With dg1.Rows(i)
                        .Cells(0).Value = dt.Rows(i)("VourchersID").ToString()
                        .Cells(1).Value = Format(dt.Rows(i)("EntryDate"), "dd-MM-yyyy")
                        .Cells(2).Value = dt.Rows(i)("TransType").ToString()
                        .Cells(3).Value = dt.Rows(i)("AccountName").ToString()
                        ssql = "Select Remark from Ledger where DC ='D' and AccountID=" & cbAccountName.SelectedValue & " and EntryDate = '" & Format(dt.Rows(i)("EntryDate"), "yyyy-MM-dd") & "' and TransType='" & dt.Rows(i)("TransType").ToString() & "'   union all Select Remark  from Ledger where Dc='C' and AccountID=" & cbAccountName.SelectedValue & " and EntryDate = '" & Format(dt.Rows(i)("EntryDate"), "yyyy-MM-dd") & "'and TransType='" & dt.Rows(i)("TransType").ToString() & "' "
                        Dim dt1 As DataTable
                        dt1 = clsFun.ExecDataTable(ssql)
                        If dt1.Rows.Count > 0 Then
                            For j = 0 To dt1.Rows.Count - 1
                                .Cells(4).Value = .Cells(4).Value & dt1.Rows(j)("Remark").ToString() & vbCrLf
                            Next
                        End If
                        .Cells(5).Value = IIf(Val(dt.Rows(i)("Dr").ToString()) = 0, "", Format(Val(dt.Rows(i)("Dr").ToString()), "0.00"))
                        .Cells(6).Value = IIf(Val(dt.Rows(i)("Cr").ToString()) = 0, "", Format(Val(dt.Rows(i)("Cr").ToString()), "0.00"))
                        .Cells(8).Value = clsFun.ExecScalarStr(" Select OtherName FROM Accounts WHERE ID= " & cbAccountName.SelectedValue & "")
                        ssql = String.Empty
                        ssql = "(Select * FROM Transaction2 AS T INNER JOIN Items AS I ON T.ItemID = I.ID)"
                        ssql = "Select OtherName ||' = नग  : '||(nug)||', वजन : '|| (weight) ||', भाव '||(rate)||' /- '|| Per ||' = '|| amount as HindiRemark  From " & ssql & "  where AccountID=" & cbAccountName.SelectedValue & " and TransType='" & dt.Rows(i)("TransType").ToString() & "' and EntryDate= '" & Format(dt.Rows(i)("EntryDate"), "yyyy-MM-dd") & "'"
                        dt1 = clsFun.ExecDataTable(ssql)
                        If dt1.Rows.Count > 0 Then
                            For j = 0 To dt1.Rows.Count - 1
                                .Cells(9).Value = .Cells(9).Value & dt1.Rows(j)("HindiRemark").ToString() & vbCrLf
                            Next
                        End If
                        If i = 0 Then
                            If Val(.Cells(5).Value) > 0 Then
                                If drcr = "Dr" Then
                                    tot = Format(Val(opbal) + Val(.Cells(5).Value), "0.00")
                                Else
                                    If Val(.cells(5).value) > Val(opbal) Then
                                        tot = Format(Val(.Cells(5).Value) - Val(opbal), "0.00")
                                    Else
                                        tot = Format(Val(.Cells(5).Value) - Val(opbal), "0.00")
                                    End If
                                End If
                            Else
                                If drcr = "Cr" Then
                                    tot = Format(Val(opbal) + Val(.Cells(6).Value), "0.00")
                                Else
                                    If Val(.cells(6).value) > Val(opbal) Then
                                        tot = Format(Val(.Cells(6).Value) - Val(opbal), "0.00")
                                    Else
                                        tot = Format(Val(opbal) - Val(.Cells(6).Value), "0.00")
                                    End If
                                End If
                                If drcr = "Dr" And Val(opbal) > Val(.Cells(6).Value) Then
                                    tot = Math.Round(Val(tot), 2)
                                Else
                                    tot = -Val(tot)
                                End If
                            End If
                        Else
                            tot = tot + IIf(Val(.Cells(5).Value) > 0, Val(.Cells(5).Value), -Val(.Cells(6).Value))
                        End If
                        .Cells(7).Value = IIf(tot > 0, Format(Val(tot), "0.00") & " Dr", Format(Math.Abs(tot), "0.00") & " Cr")
                        dr = dr + Val(.Cells(5).Value)
                        cr = cr + Val(.Cells(6).Value)
                    End With
                Next
            Else
                tot = Format(Val(opbal), "0.00")
            End If
            AddOpeningBalanceToTotals(dr, cr)
            If drcr = "Dr" Then
                dr = Format(Math.Abs(Val(dr)), "0.00")
            Else
                cr = Format(Math.Abs(Val(cr)), "0.00")
            End If
            txtDramt.Text = dr.ToString() : txtcrAmt.Text = cr.ToString()
            If dt.Rows.Count = 0 Then
                txtBalAmt.Text = txtOpBal.Text
            Else
                txtBalAmt.Text = IIf(Format(Val(tot), "0.00") > 0, Format(Val(tot), "0.00") & " Dr", Format(Math.Abs(Val(tot)), "0.00") & " Cr")
            End If

            dt.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly + vbInformation, "AADHAT")
        End Try
        dg1.ClearSelection()
    End Sub

    Private Sub cbAccountName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbAccountName.KeyPress
        If e.KeyChar = "'"c Then
            e.Handled = True
        End If
    End Sub
    Private Sub cbAccountName_Leave(sender As Object, e As EventArgs) Handles cbAccountName.Leave
        If clsFun.ExecScalarInt("SELECT COUNT(*) FROM Accounts WHERE AccountName='" & cbAccountName.Text & "'") = 0 Then
            MsgBox("Account Name Not Found in Database...", vbOKOnly, "Access Denied")
            clsFun.FillDropDownList(cbAccountName, "SELECT * FROM Account_AcGrp", "AccountName", "Id", "")
            cbAccountName.Focus() : Exit Sub
        End If
        Dim defaultDate As String = clsFun.ExecScalarStr("SELECT DefaultDate FROM Controls"),
            accountId As Integer = Val(cbAccountName.SelectedValue),
            today As String = Date.Today.ToString("dd-MM-yyyy"),
            minDate As String = "", maxDate As String = ""
        ' If accountId = 7 Then ckMerge.Checked = True
        Select Case defaultDate
            Case "Today"
                minDate = today : maxDate = today
                'Case "Last"
                '    minDate = clsFun.ExecScalarStr("SELECT MAX(EntryDate) FROM Ledger WHERE AccountID=" & accountId)
                '    maxDate = minDate
            Case "Default"
                minDate = clsFun.ExecScalarStr("SELECT MIN(EntryDate) FROM Ledger WHERE AccountID=" & accountId)
                maxDate = clsFun.ExecScalarStr("SELECT MAX(EntryDate) FROM Ledger WHERE AccountID=" & accountId)
                TxtFromDate.Text = If(String.IsNullOrEmpty(minDate), today, CDate(minDate).ToString("dd-MM-yyyy"))
                txtToDate.Text = If(String.IsNullOrEmpty(maxDate), today, CDate(maxDate).ToString("dd-MM-yyyy"))
        End Select

    End Sub

    Private Sub TxtFromDate_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtFromDate.Validating
        txtFromDate.Text = SmartDate(txtFromDate.Text)
    End Sub

    Private Sub WithoutDiscriptionPrint()
        Dim AllRecord As Integer = Val(dg1.Rows.Count)
        Dim maxRowCount As Decimal = Math.Ceiling(AllRecord / 100)
        Dim FastQuery As String = String.Empty
        Dim sQL As String = String.Empty
        Dim LastCount As Integer = 0
        Dim TotalRecord As Integer = 0
        Dim LastRecord As Integer = 0
        Dim marka As String = clsFun.ExecScalarStr("Select Marka From Company")
        ClsFunPrimary.ExecNonQuery("Delete from printing")
        If dg1.RowCount <> 0 Then
            For i As Integer = 0 To maxRowCount - 1
                Application.DoEvents()
                FastQuery = String.Empty : TotalRecord = (AllRecord - LastRecord)
                For LastCount = 0 To IIf(i = (maxRowCount - 1), Val(TotalRecord - 1), 99)
                    With dg1.Rows(LastRecord)
                        Dim cbAccountNameText As String = InvokeIfRequired(Function() cbAccountName.Text)
                        FastQuery = FastQuery & IIf(FastQuery <> "", " UNION ALL SELECT ", " SELECT ") & "'" & TxtFromDate.Text & "'," &
                            "'" & txtToDate.Text & "','" & cbAccountNameText & "','" & txtOpBal.Text & "','" & txtDramt.Text & "','" & txtcrAmt.Text & "'," &
                            "'" & txtBalAmt.Text & "','" & .Cells("Date").Value & "','" & .Cells("Type").Value & "','" & .Cells("Account Name").Value & "',''," &
                            "'" & .Cells("Debit").Value & "','" & .Cells("Credit").Value & "','" & .Cells("Balance").Value & "','" & .Cells("HindiName").Value & "','" & lblCrate.Text & "','" & lblCrateDetails.Text & "'"
                    End With
                    LastRecord = Val(LastRecord + 1)
                Next
                ' LastRecord = LastCount
                Try
                    If FastQuery = String.Empty Then Exit Sub
                    sQL = "insert into Printing(D1,D2,M1,M2, M3, M4, M5, P1, P2,P3, P4, P5, P6,P7,P8,P9,P10) " & FastQuery & ""
                    ClsFunPrimary.ExecNonQuery(sQL)
                Catch ex As Exception
                    MsgBox(ex.Message)
                    ClsFunPrimary.CloseConnection()
                End Try
            Next
        Else
            FastQuery = FastQuery & IIf(FastQuery <> "", " UNION ALL SELECT ", " SELECT ") & "'" & TxtFromDate.Text & "'," &
                "'" & txtToDate.Text & "','" & cbAccountName.Text & "','" & txtOpBal.Text & "','" & txtDramt.Text & "', " &
                "'" & txtcrAmt.Text & "','" & txtBalAmt.Text & "','" & lblCrate.Text & "','" & lblCrateDetails.Text & "'"
            Try
                If FastQuery = String.Empty Then Exit Sub
                sQL = "insert into Printing(D1,D2,M1,M2, M3, M4, M5,P9,P10) " & FastQuery & ""
                ClsFunPrimary.ExecNonQuery(sQL)
            Catch ex As Exception
                MsgBox(ex.Message)
                ClsFunPrimary.CloseConnection()
            End Try
        End If
    End Sub
    Private Function InvokeIfRequired(Of T)(func As Func(Of T)) As T
        If Me.InvokeRequired Then
            Return CType(Me.Invoke(func), T)
        Else
            Return func()
        End If
    End Function


    Private Sub PrintRecord()
        Dim AllRecord As Integer = Val(dg1.Rows.Count)
        Dim maxRowCount As Decimal = Math.Ceiling(AllRecord / 100)
        Dim FastQuery As String = String.Empty
        Dim sQL As String = String.Empty
        Dim LastCount As Integer = 0
        Dim TotalRecord As Integer = 0
        Dim LastRecord As Integer = 0
        Dim marka As String = clsFun.ExecScalarStr("Select Marka From Company")
        ClsFunPrimary.ExecNonQuery("Delete from printing")
        If dg1.RowCount <> 0 Then
            For i As Integer = 0 To maxRowCount - 1
                'Application.DoEvents()
                FastQuery = String.Empty : TotalRecord = (AllRecord - LastRecord)
                For LastCount = 0 To IIf(i = (maxRowCount - 1), Val(TotalRecord - 1), 99)
                    With dg1.Rows(LastRecord)
                        FastQuery = FastQuery & IIf(FastQuery <> "", " UNION ALL SELECT ", " SELECT ") & "'" & TxtFromDate.Text & "'," &
                            "'" & txtToDate.Text & "','" & .Cells("Account Name").Value & "','" & txtOpBal.Text & "','" & txtDramt.Text & "','" & txtcrAmt.Text & "'," &
                            "'" & txtBalAmt.Text & "','" & .Cells("Date").Value & "','" & .Cells("Type").Value & "','" & .Cells("Account Name").Value & "','" & IIf(ckPrintHindi.Checked = True, .Cells("HindiItem").Value, .Cells("Description").Value) & "'," &
                            "'" & .Cells("Debit").Value & "','" & .Cells("Credit").Value & "','" & .Cells("Balance").Value & "','" & .Cells("HindiName").Value & "','" & lblCrate.Text & "','" & lblCrateDetails.Text & "'," & Val(LastRecord) + 1 & ""
                    End With
                    LastRecord = Val(LastRecord + 1)
                Next
                ' LastRecord = LastCount
                Try
                    If FastQuery = String.Empty Then Exit Sub
                    sQL = "insert into Printing(D1,D2,M1,M2, M3, M4, M5, P1, P2,P3, P4, P5, P6,P7,P8,P9,P10,P11) " & FastQuery & ""
                    ClsFunPrimary.ExecNonQuery(sQL)
                Catch ex As Exception
                    MsgBox(ex.Message)
                    ClsFunPrimary.CloseConnection()
                End Try
            Next
        Else
            FastQuery = FastQuery & IIf(FastQuery <> "", " UNION ALL SELECT ", " SELECT ") & "'" & TxtFromDate.Text & "'," &
                "'" & txtToDate.Text & "','" & cbAccountName.Text & "','" & txtOpBal.Text & "','" & txtDramt.Text & "', " &
                "'" & txtcrAmt.Text & "','" & txtBalAmt.Text & "','" & lblCrate.Text & "','" & lblCrateDetails.Text & "'"
            Try
                If FastQuery = String.Empty Then Exit Sub
                sQL = "insert into Printing(D1,D2,M1,M2, M3, M4, M5,P9,P10) " & FastQuery & ""
                ClsFunPrimary.ExecNonQuery(sQL)
            Catch ex As Exception
                MsgBox(ex.Message)
                ClsFunPrimary.CloseConnection()
            End Try
        End If
    End Sub

    Private Sub BtnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click
        ' clsFun.changeCompany()
        If ckJoin.Checked = True Then
            WithoutDiscriptionPrint()
        Else
            PrintRecord()
        End If
        If ckPrintHindi.Checked = True Then
            Report_Viewer.printReport("\Ledger2.rpt")
            Report_Viewer.MdiParent = MainScreenForm
            Report_Viewer.Show()
            Report_Viewer.BringToFront()
        Else
            Report_Viewer.printReport("\Ledger.rpt")
            Report_Viewer.MdiParent = MainScreenForm
            Report_Viewer.Show()
            Report_Viewer.BringToFront()
        End If

    End Sub

    Private Sub dg1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg1.CellDoubleClick
        If dg1.SelectedRows.Count = 0 Then Exit Sub
        Dim id As Integer = dg1.SelectedRows(0).Cells(0).Value
        Dim type As String = dg1.SelectedRows(0).Cells(2).Value
        If type = "Stock Sale" Then
            Stock_Sale.MdiParent = MainScreenForm
            Stock_Sale.Show()
            Stock_Sale.FillControls(id)
            If Not Stock_Sale Is Nothing Then
                Stock_Sale.BringToFront()
            End If
        ElseIf type = "Receipt" Then
            ReceiptForm.MdiParent = MainScreenForm
            ReceiptForm.Show()
            ReceiptForm.FillControls(id)
            If Not ReceiptForm Is Nothing Then
                ReceiptForm.BringToFront()
            End If
        ElseIf type = "Payment" Then
            PayMentform.MdiParent = MainScreenForm
            PayMentform.Show()
            PayMentform.FillControls(id)
            If Not PayMentform Is Nothing Then
                PayMentform.BringToFront()
            End If
        ElseIf type = "Purchase" Then
            Purchase.MdiParent = MainScreenForm
            Purchase.Show()
            Purchase.FillControls(id)
            Purchase.BringToFront()
        ElseIf type = "Purchase (Loose)" Then
            Loose_Purchase.MdiParent = MainScreenForm
            Loose_Purchase.Show()
            Loose_Purchase.FillControls(id)
            Loose_Purchase.BringToFront()
        ElseIf type = "Sale (Loose)" Then
            Loose_Sale.MdiParent = MainScreenForm
            Loose_Sale.Show()
            Loose_Sale.FillControls(id)
            Loose_Sale.BringToFront()
        ElseIf type = "Super Sale" Then
            Super_Sale.MdiParent = MainScreenForm
            Super_Sale.Show()
            Super_Sale.FillControls(id)
            If Not Super_Sale Is Nothing Then
                Super_Sale.BringToFront()
            End If
        ElseIf type = "Speed Sale" Then
            SpeedSale.MdiParent = MainScreenForm
            SpeedSale.Show()
            SpeedSale.FillContros(id)
            If Not SpeedSale Is Nothing Then
                SpeedSale.BringToFront()
            End If
        ElseIf type = "Standard Sale" Then
            Standard_Sale.MdiParent = MainScreenForm
            Standard_Sale.Show()
            Standard_Sale.FillControls(id)
            If Not Standard_Sale Is Nothing Then
                Standard_Sale.BringToFront()
            End If
        ElseIf type = "Super Sale" Then
            Super_Sale.MdiParent = MainScreenForm
            Super_Sale.Show()
            Super_Sale.FillControls(id)
            If Not Super_Sale Is Nothing Then
                Super_Sale.BringToFront()
            End If
        ElseIf type = "Auto Beejak" Then
            Sellout_Auto.MdiParent = MainScreenForm
            Sellout_Auto.Show()
            Sellout_Auto.FillFromData(id)
            If Not Sellout_Auto Is Nothing Then
                Sellout_Auto.BringToFront()
            End If
        ElseIf type = "Beejak" Then
            Sellout_Mannual.MdiParent = MainScreenForm
            Sellout_Mannual.Show()
            Sellout_Mannual.FillContros(id)
            Sellout_Mannual.BringToFront()
        ElseIf type = "Crate In" Then
            Crate_IN.MdiParent = MainScreenForm
            Crate_IN.Show()
            Crate_IN.FillControls(id)
            If Not Crate_IN Is Nothing Then
                Crate_IN.BringToFront()
            End If
        ElseIf type = "Crate Out" Then
            Crate_Out.MdiParent = MainScreenForm
            Crate_Out.Show()
            Crate_Out.FillControls(id)
            If Not Crate_Out Is Nothing Then
                Crate_Out.BringToFront()
            End If
        ElseIf type = "Journal" Then
            JournalEntry.MdiParent = MainScreenForm
            JournalEntry.Show()
            JournalEntry.FillContros(id)
            If Not JournalEntry Is Nothing Then
                JournalEntry.BringToFront()
            End If
        ElseIf type = "On Sale" Then
            On_Sale.MdiParent = MainScreenForm
            On_Sale.Show()
            On_Sale.FillControl(id)
            If Not On_Sale Is Nothing Then
                On_Sale.BringToFront()
            End If
        ElseIf type = "On Sale Receipt" Then
            On_Sale_Receipt.MdiParent = MainScreenForm
            On_Sale_Receipt.Show()
            On_Sale_Receipt.FillControl(id)
            If Not On_Sale_Receipt Is Nothing Then
                On_Sale_Receipt.BringToFront()
            End If
        ElseIf type = "Net Receipt" Then
            OnSaleReceipt_Net.MdiParent = MainScreenForm
            OnSaleReceipt_Net.Show()
            OnSaleReceipt_Net.FillControls(id)
            OnSaleReceipt_Net.BringToFront()
        ElseIf type = "Group Receipt" Then
            Group_Receipt.MdiParent = MainScreenForm
            Group_Receipt.Show()
            Group_Receipt.FillControls(id)
            If Not Group_Receipt Is Nothing Then
                Group_Receipt.BringToFront()
            End If
        ElseIf type = "Group Payment" Then
            Group_Payment.MdiParent = MainScreenForm
            Group_Payment.Show()
            Group_Payment.FillControls(id)
            If Not Group_Payment Is Nothing Then
                Group_Payment.BringToFront()
            End If
        Else
            Bank_Entry.MdiParent = MainScreenForm
            Bank_Entry.Show()
            Bank_Entry.FillControls(id)
            If Not Bank_Entry Is Nothing Then
                Bank_Entry.BringToFront()
            End If
        End If
    End Sub

    Private Sub dg1_KeyDown(sender As Object, e As KeyEventArgs) Handles dg1.KeyDown
        If e.KeyCode = Keys.Enter Then
            If dg1.SelectedRows.Count = 0 Then Exit Sub
            Dim id As Integer = dg1.SelectedRows(0).Cells(0).Value
            Dim type As String = dg1.SelectedRows(0).Cells(2).Value
            If type = "Stock Sale" Then
                Stock_Sale.MdiParent = MainScreenForm
                Stock_Sale.Show()
                Stock_Sale.FillControls(id)
                If Not Stock_Sale Is Nothing Then
                    Stock_Sale.BringToFront()
                End If
            ElseIf type = "Receipt" Then
                ReceiptForm.MdiParent = MainScreenForm
                ReceiptForm.Show()
                ReceiptForm.FillControls(id)
                If Not ReceiptForm Is Nothing Then
                    ReceiptForm.BringToFront()
                End If
            ElseIf type = "Payment" Then
                PayMentform.MdiParent = MainScreenForm
                PayMentform.Show()
                PayMentform.FillControls(id)
                If Not PayMentform Is Nothing Then
                    PayMentform.BringToFront()
                End If
            ElseIf type = "Purchase" Then
                Purchase.MdiParent = MainScreenForm
                Purchase.Show()
                Purchase.FillControls(id)
                Purchase.BringToFront()
            ElseIf type = "Purchase (Loose)" Then
                Loose_Purchase.MdiParent = MainScreenForm
                Loose_Purchase.Show()
                Loose_Purchase.FillControls(id)
                Loose_Purchase.BringToFront()
            ElseIf type = "Sale (Loose)" Then
                Loose_Sale.MdiParent = MainScreenForm
                Loose_Sale.Show()
                Loose_Sale.FillControls(id)
                Loose_Sale.BringToFront()
            ElseIf type = "Super Sale" Then
                Super_Sale.MdiParent = MainScreenForm
                Super_Sale.Show()
                Super_Sale.FillControls(id)
                If Not Super_Sale Is Nothing Then
                    Super_Sale.BringToFront()
                End If
            ElseIf type = "Speed Sale" Then
                SpeedSale.MdiParent = MainScreenForm
                SpeedSale.Show()
                SpeedSale.FillContros(id)
                If Not SpeedSale Is Nothing Then
                    SpeedSale.BringToFront()
                End If
            ElseIf type = "Standard Sale" Then
                Standard_Sale.MdiParent = MainScreenForm
                Standard_Sale.Show()
                Standard_Sale.FillControls(id)
                If Not Standard_Sale Is Nothing Then
                    Standard_Sale.BringToFront()
                End If
            ElseIf type = "Super Sale" Then
                Super_Sale.MdiParent = MainScreenForm
                Super_Sale.Show()
                Super_Sale.FillControls(id)
                If Not Super_Sale Is Nothing Then
                    Super_Sale.BringToFront()
                End If
            ElseIf type = "Auto Beejak" Then
                Sellout_Auto.MdiParent = MainScreenForm
                Sellout_Auto.Show()
                Sellout_Auto.FillFromData(id)
                If Not Sellout_Auto Is Nothing Then
                    Sellout_Auto.BringToFront()
                End If
            ElseIf type = "Beejak" Then
                Sellout_Mannual.MdiParent = MainScreenForm
                Sellout_Mannual.Show()
                Sellout_Mannual.FillContros(id)
                Sellout_Mannual.BringToFront()
            ElseIf type = "Crate In" Then
                Crate_IN.MdiParent = MainScreenForm
                Crate_IN.Show()
                Crate_IN.FillControls(id)
                If Not Crate_IN Is Nothing Then
                    Crate_IN.BringToFront()
                End If
            ElseIf type = "Crate Out" Then
                Crate_Out.MdiParent = MainScreenForm
                Crate_Out.Show()
                Crate_Out.FillControls(id)
                If Not Crate_Out Is Nothing Then
                    Crate_Out.BringToFront()
                End If
            ElseIf type = "Journal" Then
                JournalEntry.MdiParent = MainScreenForm
                JournalEntry.Show()
                JournalEntry.FillContros(id)
                If Not JournalEntry Is Nothing Then
                    JournalEntry.BringToFront()
                End If
            ElseIf type = "On Sale" Then
                On_Sale.MdiParent = MainScreenForm
                On_Sale.Show()
                On_Sale.FillControl(id)
                If Not On_Sale Is Nothing Then
                    On_Sale.BringToFront()
                End If
            ElseIf type = "On Sale Receipt" Then
                On_Sale_Receipt.MdiParent = MainScreenForm
                On_Sale_Receipt.Show()
                On_Sale_Receipt.FillControl(id)
                If Not On_Sale_Receipt Is Nothing Then
                    On_Sale_Receipt.BringToFront()
                End If
            ElseIf type = "Net Receipt" Then
                OnSaleReceipt_Net.MdiParent = MainScreenForm
                OnSaleReceipt_Net.Show()
                OnSaleReceipt_Net.FillControls(id)
                OnSaleReceipt_Net.BringToFront()
            ElseIf type = "Group Receipt" Then
                Group_Receipt.MdiParent = MainScreenForm
                Group_Receipt.Show()
                Group_Receipt.FillControls(id)
                If Not Group_Receipt Is Nothing Then
                    Group_Receipt.BringToFront()
                End If
            ElseIf type = "Group Payment" Then
                Group_Payment.MdiParent = MainScreenForm
                Group_Payment.Show()
                Group_Payment.FillControls(id)
                If Not Group_Payment Is Nothing Then
                    Group_Payment.BringToFront()
                End If
            Else
                Bank_Entry.MdiParent = MainScreenForm
                Bank_Entry.Show()
                Bank_Entry.FillControls(id)
                If Not Bank_Entry Is Nothing Then
                    Bank_Entry.BringToFront()
                End If
            End If
            e.SuppressKeyPress = True
        End If
    End Sub
    Private Sub dg1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles dg1.MouseDoubleClick
        If dg1.SelectedRows.Count = 0 Then Exit Sub
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'clsFun.changeCompany()
        If ckJoin.Checked = True Then
            WithoutDiscriptionPrint()
        Else
            PrintRecord()
        End If
        Report_Viewer.printReport("\Ledger-DayWise.rpt")
        Report_Viewer.MdiParent = MainScreenForm
        Report_Viewer.Show()
        If Not Report_Viewer Is Nothing Then
            Report_Viewer.BringToFront()
        End If
    End Sub

    Private Sub txtToDate_MaskInputRejected(sender As Object, e As MaskInputRejectedEventArgs)

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub btnClose_Click_1(sender As Object, e As EventArgs) Handles btnClose.Click
        If isBackgroundWorkerRunning Then
            ' e.Cancel = True
            Me.Hide()
            ' MessageBox.Show("The process is still running. The form will be hidden instead of closed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Top = 0 : Me.Left = 0
        Else
            Dim msgRslt As MsgBoxResult = MsgBox("Are you Sure Want to Close Entry?", MsgBoxStyle.YesNo, "Aadhat")
            If msgRslt = MsgBoxResult.Yes Then
                Me.Close() : Exit Sub
            ElseIf msgRslt = MsgBoxResult.No Then
            End If
        End If
    End Sub

    Private Sub Panel11_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub txtOpBal_TextChanged(sender As Object, e As EventArgs) Handles txtOpBal.TextChanged

    End Sub

    Private Sub dg1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg1.CellContentClick

    End Sub
    Private Sub dtp2_GotFocus(sender As Object, e As EventArgs) Handles Dtp2.GotFocus
        txtToDate.Focus()
    End Sub

    Private Sub dtp2_ValueChanged(sender As Object, e As EventArgs) Handles Dtp2.ValueChanged
        txtToDate.Text = Dtp2.Value.ToString("dd-MM-yyyy")
        txttoDate.Text = SmartDate(txttoDate.Text, True, 2)
    End Sub

    Private Sub dtp1_GotFocus(sender As Object, e As EventArgs) Handles dtp1.GotFocus
        TxtFromDate.Focus()
    End Sub

    Private Sub dtp1_ValueChanged(sender As Object, e As EventArgs) Handles dtp1.ValueChanged
        TxtFromDate.Text = dtp1.Value.ToString("dd-MM-yyyy")
        TxtFromDate.Text = SmartDate(TxtFromDate.Text)
    End Sub

    Private Sub EnsureMobileWhatsappControls()
        If cbType.Items.Contains("Easy WhatsApp") = False Then cbType.Items.Add("Easy WhatsApp")
        If cbType.Items.Contains("WhatsApp Official API") = False Then cbType.Items.Add("WhatsApp Official API")
        If cbType.Items.Contains(MobileSendingMethod) = False Then cbType.Items.Add(MobileSendingMethod)
        lblSim.Visible = (cbType.Text = MobileSendingMethod) : cbSim.Visible = (cbType.Text = MobileSendingMethod)
        Label3.Visible = (cbType.Text <> MobileSendingMethod)
        UpdateOfficialTemplateSelectorVisibility()
    End Sub

    Private Sub ConfigureOfficialTemplateSelector()
        If pnlWahtsappNo Is Nothing Then Exit Sub
        If lblOfficialTemplate IsNot Nothing Then lblOfficialTemplate.BringToFront()
        If cbOfficialTemplate IsNot Nothing Then cbOfficialTemplate.BringToFront()
    End Sub

    Private Sub UpdateOfficialTemplateSelectorVisibility()
        Dim showTemplate As Boolean = (cbType.Text = "WhatsApp Official API")
        If lblOfficialTemplate IsNot Nothing Then lblOfficialTemplate.Visible = showTemplate
        If cbOfficialTemplate IsNot Nothing Then cbOfficialTemplate.Visible = showTemplate
        If showTemplate Then LoadOfficialLedgerTemplates()
    End Sub

    Private Sub LoadOfficialLedgerTemplates()
        If cbOfficialTemplate Is Nothing Then Exit Sub
        cbOfficialTemplate.Items.Clear()

        Dim languageCode As String = GetPreferredOfficialLedgerLanguage()
        Dim preferredIndex As Integer = -1
        Dim dt As DataTable = WhatsAppOfficialDb.GetApprovedDocumentTemplates("ledger", languageCode)
        AddOfficialLedgerTemplateRows(dt, languageCode, languageCode, preferredIndex)
        dt.Dispose()

        If cbOfficialTemplate.Items.Count = 0 Then
            Dim item As New OfficialTemplateItem()
            item.TemplateName = "No approved Ledger document template"
            item.TemplateCode = ""
            item.LanguageCode = languageCode
            item.ParameterFields = ""
            cbOfficialTemplate.Items.Add(item)
            preferredIndex = 0
        End If

        If preferredIndex < 0 Then preferredIndex = 0
        cbOfficialTemplate.SelectedIndex = preferredIndex
    End Sub

    Private Function GetPreferredOfficialLedgerLanguage() As String
        Dim languageType As String = ClsFunPrimary.ExecScalarStr("Select LanguageType From API")
        languageType = languageType.ToLower()
        If languageType.Contains("regional") OrElse languageType.Contains("hindi") OrElse languageType.StartsWith("hi") Then Return "hi"
        Return "en"
    End Function

    Private Sub AddOfficialLedgerTemplateRows(ByVal dt As DataTable, ByVal preferredLanguage As String, ByVal rowLanguage As String, ByRef preferredIndex As Integer)
        If dt Is Nothing Then Exit Sub
        For Each row As DataRow In dt.Rows
            Dim item As New OfficialTemplateItem()
            item.TemplateCode = row("TemplateCode").ToString()
            item.TemplateName = row("TemplateName").ToString()
            item.LanguageCode = row("LanguageCode").ToString()
            If item.TemplateCode.ToLower().Contains("hi") OrElse item.TemplateName.ToLower().Contains("hindi") OrElse item.TemplateName.ToLower().Contains(" hi") Then
                item.LanguageCode = "hi"
            ElseIf item.LanguageCode.Trim() = "" Then
                item.LanguageCode = rowLanguage
            End If
            If item.LanguageCode.Trim().ToLower().StartsWith("hi") Then
                item.LanguageCode = "hi"
            ElseIf item.LanguageCode.Trim() = "" Then
                item.LanguageCode = "en"
            End If
            item.ParameterFields = row("ParameterFields").ToString()
            If dt.Columns.Contains("BodyText") Then item.BodyText = row("BodyText").ToString()
            cbOfficialTemplate.Items.Add(item)

            If preferredIndex < 0 AndAlso item.LanguageCode = preferredLanguage Then preferredIndex = cbOfficialTemplate.Items.Count - 1
        Next
    End Sub

    Private Function RefreshMobileSimList() As Boolean
        EnsureMobileWhatsappControls() : cbSim.Items.Clear() : cbSim.Text = ""
        Dim simItems As List(Of String) = PhoneMSg.GetSimDisplayList("", False)
        If simItems Is Nothing OrElse simItems.Count = 0 Then
            MsgBox("No verified mobile SIM found. Please verify PhoneMSg access token in WhatsApp API Configuration.", MsgBoxStyle.Exclamation, "Mobile API")
            Return False
        End If
        For Each simText In simItems
            cbSim.Items.Add(simText)
        Next
        Dim savedSim As String = WhatsAppOfficialDb.GetSetting("DefaultSim")
        If savedSim.Trim() = "" Then savedSim = ClsFunPrimary.ExecScalarStr("Select DefaultSim From API")
        Dim savedIndex As Integer = PhoneMSg.FindSimIndexBySubscriberId(savedSim, cbSim.Items)
        If savedIndex >= 0 Then
            cbSim.SelectedIndex = savedIndex
        ElseIf cbSim.Items.Count > 0 Then
            cbSim.SelectedIndex = 0
        End If
        Return cbSim.SelectedIndex >= 0
    End Function

    Private Function NormalizeIndianMobile(ByVal mobile As String) As String
        If mobile Is Nothing Then Return ""
        mobile = mobile.Replace(" ", "").Replace("-", "").Replace("+", "").Replace("(", "").Replace(")", "").Trim()
        If mobile.StartsWith("0") Then mobile = mobile.Substring(1)
        If mobile.StartsWith("91") AndAlso mobile.Length > 10 Then mobile = mobile.Substring(2)
        If mobile.Length <> 10 Then Return ""
        If Not "6789".Contains(mobile.Substring(0, 1)) Then Return ""
        Return "91" & mobile
    End Function

    Private Function BuildPhoneMsgBody(ByVal fileUrl As String) As String
        If fileUrl.Trim() = "" Then Return ""
        Return "LEDGER VIEW : " & fileUrl.Trim()
    End Function

    Private Function ExportLedgerPdfForMobile(Optional ByVal officialApi As Boolean = False) As String
        Dim directoryName As String = Application.StartupPath & "\Pdfs"
        If Directory.Exists(directoryName) Then
            For Each deleteFile In Directory.GetFiles(directoryName, "*.pdf*", SearchOption.TopDirectoryOnly)
                File.Delete(deleteFile)
            Next
        End If
        Directory.CreateDirectory(directoryName)
        GlobalData.PdfName = cbAccountName.Text & "-" & txtFromDate.Text & ".pdf"
        If ckJoin.Checked = True Then
            WithoutDiscriptionPrint()
        Else
            PrintRecord()
        End If
        If ckPrintHindi.Checked = True Then
            Pdf_Genrate.ExportReport("\Ledger2.rpt")
        ElseIf ckDaywisePrint.Checked = True Then
            Pdf_Genrate.ExportReport("\Ledger-DayWise.rpt")
        Else
            Pdf_Genrate.ExportReport("\Ledger.rpt")
        End If
        Dim pdfPath As String = Application.StartupPath & "\Pdfs\" & GlobalData.PdfName
        If officialApi Then Return WhatsAppOfficialSendHelper.UploadDocumentToWahsoft(pdfPath)
        Return PhoneMSg.UploadPDF_Local(pdfPath)
    End Function

    Private Sub SendPhoneMsgzData()
        Dim mobile As String = NormalizeIndianMobile(txtWhatsappNo.Text)
        If mobile = "" Then
            MsgBox("Please Enter Valid Whatsapp Contact", MsgBoxStyle.Critical, "Invalid Contact") : txtWhatsappNo.Focus()
            Exit Sub
        End If
        If RefreshMobileSimList() = False Then Exit Sub
        Dim fileUrl As String = ExportLedgerPdfForMobile()
        If fileUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase) = False Then
            MsgBox("PDF upload failed: " & fileUrl, MsgBoxStyle.Critical, "Mobile API")
            Exit Sub
        End If
        Dim apiResult As String = PhoneMSg.SendPhoneMsg(mobile, cbSim.Text, BuildPhoneMsgBody(fileUrl))
        If apiResult = "SUCCESS" Then
            MsgBox("Ledger sent on msgz.in server", vbInformation, "Sended")
            pnlWahtsappNo.Visible = False : cbAccountName.Focus()
        Else
            MsgBox(apiResult, MsgBoxStyle.Critical, "Mobile API")
        End If
    End Sub

    Private Function CleanOfficialLedgerParameterFields(ByVal parameterFields As String) As String
        Dim cleanedFields As New List(Of String)()
        For Each fieldName As String In If(parameterFields, "").Split(","c)
            Dim key As String = fieldName.Trim().ToLower()
            If key <> "" Then cleanedFields.Add(key)
        Next
        If cleanedFields.Count = 0 Then Return "company_name,account_name,from_date,to_date"
        Return String.Join(",", cleanedFields.ToArray())
    End Function

    Private Function BuildOfficialLedgerFields(ByVal mobileNo As String, ByVal fileUrl As String, ByVal parameterFields As String) As List(Of String)
        parameterFields = CleanOfficialLedgerParameterFields(parameterFields)

        Dim values As New Dictionary(Of String, String)
        values("company_name") = compname.Trim()
        values("account_name") = cbAccountName.Text.Trim()
        values("mobile_no") = mobileNo.Trim()
        values("city") = clsFun.ExecScalarStr("Select City From Accounts Where ID='" & Val(cbAccountName.SelectedValue) & "'")
        values("from_date") = TxtFromDate.Text.Trim()
        values("to_date") = txtToDate.Text.Trim()
        values("opening_balance") = txtOpBal.Text.Trim()
        values("closing_balance") = txtBalAmt.Text.Trim()
        values("debit_total") = txtDramt.Text.Trim()
        values("credit_total") = txtcrAmt.Text.Trim()
        values("pdf_link") = fileUrl.Trim()

        Dim fields As New List(Of String)
        For Each fieldName As String In parameterFields.Split(","c)
            Dim key As String = fieldName.Trim().ToLower()
            If key = "" Then Continue For
            If values.ContainsKey(key) Then
                fields.Add(values(key))
            Else
                fields.Add("")
            End If
        Next

        Return fields
    End Function

    Private Function BuildOfficialLedgerServiceMessage(ByVal templateBody As String, ByVal fields As List(Of String)) As String
        Dim text As String = If(templateBody, "").Trim()
        If text = "" Then
            text = "Hello {{2}}, your ledger with {{1}} from {{3}} to {{4}} is ready. Thank you"
        End If

        text = System.Text.RegularExpressions.Regex.Replace(text, "\{\{(\d+)\}\}", Function(m)
                                                                                       Dim n As Integer = Val(m.Groups(1).Value)
                                                                                       If fields IsNot Nothing AndAlso n > 0 AndAlso fields.Count >= n Then Return fields(n - 1)
                                                                                       Return ""
                                                                                   End Function)

        text = text.Replace("  ", " ").Trim()
        If text = "" Then text = "Your ledger is ready. Thank you"
        Return text
    End Function

    Private Function ShortStatusText(ByVal value As String, ByVal maxLength As Integer) As String
        If value Is Nothing Then Return ""
        Dim text As String = value.Replace(vbCr, " ").Replace(vbLf, " ").Trim()
        If text.Length <= maxLength Then Return text
        Return text.Substring(0, maxLength - 3) & "..."
    End Function

    Private Sub SendOfficialLedgerData()
        Dim mobile As String = WhatsAppOfficialApi.NormalizeMobile(txtWhatsappNo.Text)
        If mobile = "" OrElse mobile.Length <> 12 OrElse mobile.StartsWith("91") = False Then
            MsgBox("Please Enter Valid Whatsapp Contact", MsgBoxStyle.Critical, "Invalid Contact") : txtWhatsappNo.Focus()
            Exit Sub
        End If

        WhatsAppOfficialDb.EnsureDatabase()
        Dim vendorUid As String = WhatsAppOfficialDb.GetSetting("VendorUid").Trim()
        Dim accessToken As String = WhatsAppOfficialDb.GetSetting("AccessToken").Trim()
        If vendorUid = "" OrElse accessToken = "" Then
            MsgBox("Official API Vendor ID / Access Token is missing. Please validate and save WhatsApp API Configuration.", MsgBoxStyle.Critical, "Official API")
            Exit Sub
        End If

        If cbOfficialTemplate Is Nothing OrElse cbOfficialTemplate.Items.Count = 0 Then LoadOfficialLedgerTemplates()
        If cbOfficialTemplate Is Nothing OrElse cbOfficialTemplate.SelectedItem Is Nothing Then
            MsgBox("No approved Ledger document template found. Please approve/sync a Ledger document template first.", MsgBoxStyle.Critical, "Official API")
            Exit Sub
        End If

        Dim selectedTemplate As OfficialTemplateItem = CType(cbOfficialTemplate.SelectedItem, OfficialTemplateItem)
        If selectedTemplate.TemplateCode.Trim() = "" Then
            MsgBox("No approved Ledger document template found. Please approve/sync a Ledger document template first.", MsgBoxStyle.Critical, "Official API")
            Exit Sub
        End If

        Dim fileUrl As String = ExportLedgerPdfForMobile(True)
        If fileUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase) = False Then
            MsgBox("PDF upload failed: " & fileUrl, MsgBoxStyle.Critical, "Official API")
            WhatsAppOfficialDb.AddMessageLog(mobile, selectedTemplate.TemplateCode, "LEDGER", "FAILED", "PDF upload failed: " & fileUrl)
            Exit Sub
        End If

        Dim fields As List(Of String) = BuildOfficialLedgerFields(mobile, fileUrl, selectedTemplate.ParameterFields)
        Dim serviceMessage As String = BuildOfficialLedgerServiceMessage(selectedTemplate.BodyText, fields)
        Dim apiResponse As String = ""
        Dim sent As Boolean = WhatsAppOfficialApi.SendSmartMessage(
            vendorUid,
            accessToken,
            mobile,
            serviceMessage,
            fileUrl,
            selectedTemplate.TemplateCode,
            selectedTemplate.LanguageCode,
            fields,
            apiResponse,
            WhatsAppOfficialApi.CleanDocumentName(GlobalData.PdfName, "Ledger.pdf"))
        If sent Then
            WhatsAppOfficialDb.AddMessageLog(mobile, selectedTemplate.TemplateCode, "LEDGER", "SUCCESS", apiResponse)
            MsgBox("Ledger sent via Official API." & vbCrLf & ShortStatusText(apiResponse, 220), MsgBoxStyle.Information, "Official API")
            pnlWahtsappNo.Visible = False : cbAccountName.Focus()
        Else
            WhatsAppOfficialDb.AddMessageLog(mobile, selectedTemplate.TemplateCode, "LEDGER", "FAILED", apiResponse)
            MsgBox("Official API failed." & vbCrLf & apiResponse, MsgBoxStyle.Critical, "Official API")
        End If
    End Sub

    Private Sub cbType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbType.SelectedIndexChanged
        EnsureMobileWhatsappControls()
        If cbType.Text = MobileSendingMethod AndAlso pnlWahtsappNo.Visible Then RefreshMobileSimList()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        txtWhatsappNo.Text = clsFun.ExecScalarStr("Select Mobile1 From Accounts Where ID='" & Val(cbAccountName.SelectedValue) & "'")
        pnlWahtsappNo.Visible = True : txtWhatsappNo.Focus()
        EnsureMobileWhatsappControls()
        Dim sendingMethod As String = ClsFunPrimary.ExecScalarStr("Select SendingMethod From API")
        If sendingMethod = "Easy WhatsApp" Then
            cbType.SelectedIndex = 0
            Dim WhatsappFile As String = Application.StartupPath & "\Whatsapp\Easy Whatsapp.exe"
            If System.IO.File.Exists(WhatsappFile) = False Then
                MsgBox("Please Contact to Support Officer...", MsgBoxStyle.Critical, "Access Denied")
                Exit Sub
            End If
            Dim p() As Process
            p = Process.GetProcessesByName("Easy Whatsapp")
            If p.Count = 0 Then
                Dim StartWhatsapp As New System.Diagnostics.Process
                StartWhatsapp.StartInfo.FileName = Application.StartupPath & "\Whatsapp\Easy Whatsapp.exe"
                StartWhatsapp.Start()
            End If
        ElseIf sendingMethod = MobileSendingMethod AndAlso cbType.Items.Contains(MobileSendingMethod) Then
            cbType.SelectedItem = MobileSendingMethod
            RefreshMobileSimList()
        ElseIf cbType.Items.Contains("WhatsApp Official API") Then
            cbType.SelectedItem = "WhatsApp Official API"
        End If

    End Sub

    Private Sub WahSoft()
        Dim directoryName As String = Application.StartupPath & "\Pdfs"
        For Each deleteFile In Directory.GetFiles(directoryName, "*.pdf*", SearchOption.TopDirectoryOnly)
            File.Delete(deleteFile)
        Next
        Dim count As Integer = 0
        Dim cmd As New SQLite.SQLiteCommand
        Dim sql As String = ""
        Dim con As SQLite.SQLiteConnection = clsFun.GetConnection
        WABA.ExecNonQuery("Delete from SendingData")
        GlobalData.PdfName = TxtFromDate.Text & ".pdf"
        If ckJoin.Checked = True Then
            WithoutDiscriptionPrint()
        Else
            PrintRecord()
        End If
        If ckPrintHindi.Checked = True Then
            Pdf_Genrate.ExportReport("\Ledger2.rpt")
        ElseIf ckDaywisePrint.Checked = True Then
            Pdf_Genrate.ExportReport("\Ledger-DayWise.rpt")
        Else
            Pdf_Genrate.ExportReport("\Ledger.rpt")
        End If
        whatsappSender.FilePath = whatsappSender.UploadFile(Application.StartupPath & "\Pdfs\" & GlobalData.PdfName)
        sql = "insert into SendingData(AccountID,AccountName,MobileNos,AttachedFilepath) values  " &
         "('" & Val(0) & "','','" & txtWhatsappNo.Text & "','" & whatsappSender.FilePath & "');Update Settings Set MinState='N'"
        WABA.ExecNonQuery(sql)
        '  MsgBox("Data Send to Easy Whatsapp Successfully...", vbInformation, "Sended On Easy Whatsapp")

        'MsgBox("Data Send to Easy WhatsApp Successfully...", vbInformation, "Sended On Easy Whatsapp")

        Dim WhatsappFile As String = Application.StartupPath & "\WahSoft\WahSoft.exe"
        If System.IO.File.Exists(WhatsappFile) = False Then
            MsgBox("Please Contact to Support Officer...", MsgBoxStyle.Critical, "Access Denied")
            Exit Sub
        End If
        Dim p() As Process
        p = Process.GetProcessesByName("WahSoft")
        If p.Count = 0 Then
            Dim StartWhatsapp As New System.Diagnostics.Process
            StartWhatsapp.StartInfo.FileName = Application.StartupPath & "\WahSoft\WahSoft.exe"
            StartWhatsapp.Start()
        End If

    End Sub
    Private Sub SendWhatsappData()
        Dim directoryName As String = Application.StartupPath & "\Pdfs"
        For Each deleteFile In Directory.GetFiles(directoryName, "*.PDf*", SearchOption.TopDirectoryOnly)
            File.Delete(deleteFile)
        Next
        Dim count As Integer = 0
        Dim cmd As New SQLite.SQLiteCommand
        Dim sql As String = ""
        Dim con As SQLite.SQLiteConnection = clsFun.GetConnection
        ClsFunWhatsapp.ExecNonQuery("Delete from SendingData")
        GlobalData.PdfName = System.Text.RegularExpressions.Regex.Replace(cbAccountName.Text.ToString(), "[\\\/\:\*\?\""<>\|]", "") & "-" & TxtFromDate.Text & ".pdf"
        If ckJoin.Checked = True Then
            WithoutDiscriptionPrint()
        Else
            PrintRecord()
        End If
        If ckPrintHindi.Checked = True Then
            Pdf_Genrate.ExportReport("\Ledger2.rpt")
        ElseIf ckDaywisePrint.Checked = True Then
            Pdf_Genrate.ExportReport("\Ledger-DayWise.rpt")
        Else
            Pdf_Genrate.ExportReport("\Ledger.rpt")
        End If
        sql = "insert into SendingData(AccountID,AccountName,MobileNos,AttachedFilepath) values  " &
         "('" & Val(0) & "','','" & txtWhatsappNo.Text & "','" & GlobalData.PdfPath & "')"
        If ClsFunWhatsapp.ExecNonQuery(sql) > 0 Then
            sql = "Update Settings Set MinState='N'"
            ClsFunWhatsapp.ExecScalarStr(sql)
            MsgBox("Data Send to Easy Whatsapp Successfully...", vbInformation, "Sended On Easy Whatsapp")
        End If

    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If clsFun.ExecScalarStr("Select Mobile1 From Accounts Where ID='" & Val(cbAccountName.SelectedValue) & "'") = "" And txtWhatsappNo.Text <> "" Then
            clsFun.ExecScalarStr("Update Accounts set Mobile1='" & txtWhatsappNo.Text & "' Where ID='" & Val(cbAccountName.SelectedValue) & "'")
        Else
            If clsFun.ExecScalarStr("Select Mobile1 From Accounts Where ID='" & Val(cbAccountName.SelectedValue) & "'") <> txtWhatsappNo.Text Then
                If MessageBox.Show("Are you Sure to Change Mobile No In PhoneBook", "Change Number", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    clsFun.ExecScalarStr("Update Accounts set Mobile1='" & txtWhatsappNo.Text & "' Where ID='" & Val(cbAccountName.SelectedValue) & "'")
                End If
            End If
        End If
        If cbType.Text = "Easy WhatsApp" Then
            If txtWhatsappNo.Text <> "" Then
                SendWhatsappData()
            Else
                MsgBox("Please Enter Valid Whatsapp Contact", MsgBoxStyle.Critical, "Invalid Contact") : txtWhatsappNo.Focus()
            End If
        ElseIf cbType.Text = "WhatsApp Official API" Then
            SendOfficialLedgerData()
        ElseIf cbType.Text = MobileSendingMethod Then
            SendPhoneMsgzData()
        End If
    End Sub
    Private Sub StartBackgroundTask(action As Action)
        If Not bgWorker.IsBusy Then
            bgWorker.RunWorkerAsync(action)
            'MsgBox("A background task is running. you can Use your Task", MsgBoxStyle.Information, "Background Task")
        Else
            MsgBox("A background task is already running.", MsgBoxStyle.Information, "Background Task")
        End If
    End Sub
    Private Sub bgWorker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        isBackgroundWorkerRunning = True
        Dim action As Action = CType(e.Argument, Action)
        action.Invoke()
    End Sub

    Private Sub bgWorker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs)
        isBackgroundWorkerRunning = False
        pnlWahtsappNo.Visible = False : cbAccountName.Focus()
    End Sub

    Private Sub ckWithoutCrate_CheckedChanged(sender As Object, e As EventArgs) Handles ckWithoutCrate.CheckedChanged

    End Sub

    Private Sub TxtFromDate_MaskInputRejected(sender As Object, e As MaskInputRejectedEventArgs)

    End Sub

    Private Sub lblCrateDetails_Click(sender As Object, e As EventArgs) Handles lblCrateDetails.Click

    End Sub

    Private Sub txtFromDate_TextChanged(sender As Object, e As EventArgs) Handles txtFromDate.TextChanged

    End Sub

    Private Sub cbAccountName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbAccountName.SelectedIndexChanged

    End Sub

    Private Sub GenericResponsiveFormScaler_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        GenericResponsiveFormScaler.Bind(Me)
    End Sub
End Class
