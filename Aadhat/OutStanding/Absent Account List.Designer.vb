<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Absent_Account_List
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Absent_Account_List))
        Me.Label7 = New System.Windows.Forms.Label()
        Me.pnlWait = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCreditBal = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDebitBal = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtGrandTotal = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblRecordCount = New System.Windows.Forms.Label()
        Me.dg1 = New System.Windows.Forms.DataGridView()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnPrintHindi = New System.Windows.Forms.Button()
        Me.RadioAll = New System.Windows.Forms.RadioButton()
        Me.RadioSundryCreditors = New System.Windows.Forms.RadioButton()
        Me.RadioSundryDebtors = New System.Windows.Forms.RadioButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCustomerSearch = New System.Windows.Forms.TextBox()
        Me.BtnPrint = New System.Windows.Forms.Button()
        Me.btnShow = New System.Windows.Forms.Button()
        Me.dtp1 = New System.Windows.Forms.DateTimePicker()
        Me.txtEntryDate = New System.Windows.Forms.TextBox()
        Me.LabelDaysLess = New System.Windows.Forms.Label()
        Me.txtLessDays = New System.Windows.Forms.TextBox()
        Me.LabelDaysGreater = New System.Windows.Forms.Label()
        Me.txtGreaterDays = New System.Windows.Forms.TextBox()
        Me.pnlWait.SuspendLayout()
        CType(Me.dg1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Bodoni Bk BT", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.GhostWhite
        Me.Label7.Location = New System.Drawing.Point(71, 37)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(237, 48)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Please Wait..."
        '
        'pnlWait
        '
        Me.pnlWait.BackColor = System.Drawing.Color.Maroon
        Me.pnlWait.Controls.Add(Me.Label7)
        Me.pnlWait.Location = New System.Drawing.Point(423, 339)
        Me.pnlWait.Name = "pnlWait"
        Me.pnlWait.Size = New System.Drawing.Size(388, 131)
        Me.pnlWait.TabIndex = 91241
        Me.pnlWait.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bodoni Bk BT", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(399, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(431, 48)
        Me.Label1.TabIndex = 91238
        Me.Label1.Text = "ABSENT ACCOUNT LIST"
        '
        'txtCreditBal
        '
        Me.txtCreditBal.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.txtCreditBal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCreditBal.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.txtCreditBal.ForeColor = System.Drawing.Color.Red
        Me.txtCreditBal.Location = New System.Drawing.Point(734, 616)
        Me.txtCreditBal.Name = "txtCreditBal"
        Me.txtCreditBal.ReadOnly = True
        Me.txtCreditBal.Size = New System.Drawing.Size(138, 26)
        Me.txtCreditBal.TabIndex = 91236
        Me.txtCreditBal.TabStop = False
        Me.txtCreditBal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(674, 619)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 19)
        Me.Label4.TabIndex = 91234
        Me.Label4.Text = "Credit : "
        '
        'txtDebitBal
        '
        Me.txtDebitBal.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.txtDebitBal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDebitBal.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.txtDebitBal.ForeColor = System.Drawing.Color.Red
        Me.txtDebitBal.Location = New System.Drawing.Point(531, 616)
        Me.txtDebitBal.Name = "txtDebitBal"
        Me.txtDebitBal.ReadOnly = True
        Me.txtDebitBal.Size = New System.Drawing.Size(138, 26)
        Me.txtDebitBal.TabIndex = 91232
        Me.txtDebitBal.TabStop = False
        Me.txtDebitBal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(476, 619)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(53, 19)
        Me.Label3.TabIndex = 91231
        Me.Label3.Text = "Debit : "
        '
        'TxtGrandTotal
        '
        Me.TxtGrandTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.TxtGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtGrandTotal.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.TxtGrandTotal.ForeColor = System.Drawing.Color.Red
        Me.TxtGrandTotal.Location = New System.Drawing.Point(1006, 616)
        Me.TxtGrandTotal.Name = "TxtGrandTotal"
        Me.TxtGrandTotal.ReadOnly = True
        Me.TxtGrandTotal.Size = New System.Drawing.Size(174, 26)
        Me.TxtGrandTotal.TabIndex = 91228
        Me.TxtGrandTotal.TabStop = False
        Me.TxtGrandTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(878, 620)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(126, 19)
        Me.Label5.TabIndex = 91227
        Me.Label5.Text = "Total Outstanding : "
        '
        'lblRecordCount
        '
        Me.lblRecordCount.AutoSize = True
        Me.lblRecordCount.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblRecordCount.ForeColor = System.Drawing.Color.Black
        Me.lblRecordCount.Location = New System.Drawing.Point(13, 623)
        Me.lblRecordCount.Name = "lblRecordCount"
        Me.lblRecordCount.Size = New System.Drawing.Size(76, 14)
        Me.lblRecordCount.TabIndex = 91226
        Me.lblRecordCount.Text = "Account Name"
        Me.lblRecordCount.Visible = False
        '
        'dg1
        '
        Me.dg1.AllowUserToAddRows = False
        Me.dg1.AllowUserToDeleteRows = False
        Me.dg1.AllowUserToResizeRows = False
        Me.dg1.BackgroundColor = System.Drawing.Color.GhostWhite
        Me.dg1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.GhostWhite
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Times New Roman", 12.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Crimson
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.GhostWhite
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Crimson
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dg1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dg1.ColumnHeadersHeight = 28
        Me.dg1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.GhostWhite
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Times New Roman", 12.0!)
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.DarkTurquoise
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dg1.DefaultCellStyle = DataGridViewCellStyle6
        Me.dg1.EnableHeadersVisualStyles = False
        Me.dg1.GridColor = System.Drawing.Color.Crimson
        Me.dg1.Location = New System.Drawing.Point(10, 135)
        Me.dg1.MultiSelect = False
        Me.dg1.Name = "dg1"
        Me.dg1.ReadOnly = True
        Me.dg1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dg1.RowHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.dg1.RowHeadersVisible = False
        Me.dg1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black
        Me.dg1.RowsDefaultCellStyle = DataGridViewCellStyle8
        Me.dg1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dg1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dg1.Size = New System.Drawing.Size(1170, 481)
        Me.dg1.TabIndex = 8
        '
        'btnClose
        '
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(1141, 1)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(53, 47)
        Me.btnClose.TabIndex = 91240
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), System.Drawing.Image)
        Me.PictureBox4.Location = New System.Drawing.Point(343, 7)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(50, 50)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox4.TabIndex = 91239
        Me.PictureBox4.TabStop = False
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.DarkSlateGray
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 14.0!)
        Me.Label2.ForeColor = System.Drawing.Color.GhostWhite
        Me.Label2.Location = New System.Drawing.Point(592, 110)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(107, 27)
        Me.Label2.TabIndex = 91273
        Me.Label2.Text = "On Date :"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnPrintHindi
        '
        Me.btnPrintHindi.BackColor = System.Drawing.Color.Teal
        Me.btnPrintHindi.FlatAppearance.BorderSize = 0
        Me.btnPrintHindi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrintHindi.Font = New System.Drawing.Font("Times New Roman", 14.0!)
        Me.btnPrintHindi.ForeColor = System.Drawing.Color.GhostWhite
        Me.btnPrintHindi.Location = New System.Drawing.Point(1068, 110)
        Me.btnPrintHindi.Name = "btnPrintHindi"
        Me.btnPrintHindi.Size = New System.Drawing.Size(112, 26)
        Me.btnPrintHindi.TabIndex = 3
        Me.btnPrintHindi.TabStop = False
        Me.btnPrintHindi.Text = "&Hindi Print"
        Me.btnPrintHindi.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnPrintHindi.UseVisualStyleBackColor = False
        '
        'RadioAll
        '
        Me.RadioAll.AutoSize = True
        Me.RadioAll.Font = New System.Drawing.Font("Times New Roman", 12.0!)
        Me.RadioAll.ForeColor = System.Drawing.Color.Blue
        Me.RadioAll.Location = New System.Drawing.Point(1074, 85)
        Me.RadioAll.Name = "RadioAll"
        Me.RadioAll.Size = New System.Drawing.Size(104, 23)
        Me.RadioAll.TabIndex = 6
        Me.RadioAll.TabStop = True
        Me.RadioAll.Text = "All Accounts"
        Me.RadioAll.UseVisualStyleBackColor = True
        '
        'RadioSundryCreditors
        '
        Me.RadioSundryCreditors.AutoSize = True
        Me.RadioSundryCreditors.Font = New System.Drawing.Font("Times New Roman", 12.0!)
        Me.RadioSundryCreditors.ForeColor = System.Drawing.Color.Blue
        Me.RadioSundryCreditors.Location = New System.Drawing.Point(990, 85)
        Me.RadioSundryCreditors.Name = "RadioSundryCreditors"
        Me.RadioSundryCreditors.Size = New System.Drawing.Size(84, 23)
        Me.RadioSundryCreditors.TabIndex = 5
        Me.RadioSundryCreditors.TabStop = True
        Me.RadioSundryCreditors.Text = "Creditors"
        Me.RadioSundryCreditors.UseVisualStyleBackColor = True
        '
        'RadioSundryDebtors
        '
        Me.RadioSundryDebtors.AutoSize = True
        Me.RadioSundryDebtors.Font = New System.Drawing.Font("Times New Roman", 12.0!)
        Me.RadioSundryDebtors.ForeColor = System.Drawing.Color.Blue
        Me.RadioSundryDebtors.Location = New System.Drawing.Point(914, 85)
        Me.RadioSundryDebtors.Name = "RadioSundryDebtors"
        Me.RadioSundryDebtors.Size = New System.Drawing.Size(76, 23)
        Me.RadioSundryDebtors.TabIndex = 4
        Me.RadioSundryDebtors.TabStop = True
        Me.RadioSundryDebtors.Text = "Debtors"
        Me.RadioSundryDebtors.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.DarkSlateGray
        Me.Label6.Font = New System.Drawing.Font("Times New Roman", 14.0!)
        Me.Label6.ForeColor = System.Drawing.Color.GhostWhite
        Me.Label6.Location = New System.Drawing.Point(10, 110)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(146, 26)
        Me.Label6.TabIndex = 91268
        Me.Label6.Text = "Account Name :"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtCustomerSearch
        '
        Me.txtCustomerSearch.BackColor = System.Drawing.Color.GhostWhite
        Me.txtCustomerSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomerSearch.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.txtCustomerSearch.ForeColor = System.Drawing.Color.Gray
        Me.txtCustomerSearch.Location = New System.Drawing.Point(152, 110)
        Me.txtCustomerSearch.Name = "txtCustomerSearch"
        Me.txtCustomerSearch.Size = New System.Drawing.Size(440, 26)
        Me.txtCustomerSearch.TabIndex = 7
        Me.txtCustomerSearch.TabStop = False
        Me.txtCustomerSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'BtnPrint
        '
        Me.BtnPrint.BackColor = System.Drawing.Color.DarkTurquoise
        Me.BtnPrint.FlatAppearance.BorderSize = 0
        Me.BtnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnPrint.Font = New System.Drawing.Font("Times New Roman", 14.0!)
        Me.BtnPrint.ForeColor = System.Drawing.Color.GhostWhite
        Me.BtnPrint.Location = New System.Drawing.Point(956, 110)
        Me.BtnPrint.Name = "BtnPrint"
        Me.BtnPrint.Size = New System.Drawing.Size(112, 26)
        Me.BtnPrint.TabIndex = 2
        Me.BtnPrint.TabStop = False
        Me.BtnPrint.Text = "&Print"
        Me.BtnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnPrint.UseVisualStyleBackColor = False
        '
        'btnShow
        '
        Me.btnShow.BackColor = System.Drawing.Color.Coral
        Me.btnShow.FlatAppearance.BorderSize = 0
        Me.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShow.Font = New System.Drawing.Font("Times New Roman", 14.0!)
        Me.btnShow.ForeColor = System.Drawing.Color.GhostWhite
        Me.btnShow.Location = New System.Drawing.Point(844, 110)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(112, 26)
        Me.btnShow.TabIndex = 1
        Me.btnShow.TabStop = False
        Me.btnShow.Text = "&Show"
        Me.btnShow.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnShow.UseVisualStyleBackColor = False
        '
        'dtp1
        '
        Me.dtp1.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.dtp1.Location = New System.Drawing.Point(699, 110)
        Me.dtp1.Name = "dtp1"
        Me.dtp1.Size = New System.Drawing.Size(146, 26)
        Me.dtp1.TabIndex = 91274
        '
        'txtEntryDate
        '
        Me.txtEntryDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEntryDate.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEntryDate.Location = New System.Drawing.Point(696, 110)
        Me.txtEntryDate.Name = "txtEntryDate"
        Me.txtEntryDate.Size = New System.Drawing.Size(134, 26)
        Me.txtEntryDate.TabIndex = 0
        '
        'LabelDaysLess
        '
        Me.LabelDaysLess.AutoSize = True
        Me.LabelDaysLess.Font = New System.Drawing.Font("Times New Roman", 10.0!)
        Me.LabelDaysLess.Location = New System.Drawing.Point(111, 621)
        Me.LabelDaysLess.Name = "LabelDaysLess"
        Me.LabelDaysLess.Size = New System.Drawing.Size(100, 16)
        Me.LabelDaysLess.TabIndex = 91275
        Me.LabelDaysLess.Text = "Less Than Days"
        '
        'txtLessDays
        '
        Me.txtLessDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLessDays.Font = New System.Drawing.Font("Times New Roman", 12.0!)
        Me.txtLessDays.Location = New System.Drawing.Point(214, 616)
        Me.txtLessDays.Name = "txtLessDays"
        Me.txtLessDays.Size = New System.Drawing.Size(55, 26)
        Me.txtLessDays.TabIndex = 8
        Me.txtLessDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelDaysGreater
        '
        Me.LabelDaysGreater.AutoSize = True
        Me.LabelDaysGreater.Font = New System.Drawing.Font("Times New Roman", 10.0!)
        Me.LabelDaysGreater.Location = New System.Drawing.Point(278, 620)
        Me.LabelDaysGreater.Name = "LabelDaysGreater"
        Me.LabelDaysGreater.Size = New System.Drawing.Size(116, 16)
        Me.LabelDaysGreater.TabIndex = 91276
        Me.LabelDaysGreater.Text = "Greater Than Days"
        '
        'txtGreaterDays
        '
        Me.txtGreaterDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGreaterDays.Font = New System.Drawing.Font("Times New Roman", 12.0!)
        Me.txtGreaterDays.Location = New System.Drawing.Point(400, 616)
        Me.txtGreaterDays.Name = "txtGreaterDays"
        Me.txtGreaterDays.Size = New System.Drawing.Size(55, 26)
        Me.txtGreaterDays.TabIndex = 9
        Me.txtGreaterDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Absent_Account_List
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1196, 653)
        Me.Controls.Add(Me.txtEntryDate)
        Me.Controls.Add(Me.txtGreaterDays)
        Me.Controls.Add(Me.LabelDaysGreater)
        Me.Controls.Add(Me.txtLessDays)
        Me.Controls.Add(Me.LabelDaysLess)
        Me.Controls.Add(Me.pnlWait)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.PictureBox4)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCreditBal)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtDebitBal)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TxtGrandTotal)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblRecordCount)
        Me.Controls.Add(Me.dg1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnPrintHindi)
        Me.Controls.Add(Me.RadioAll)
        Me.Controls.Add(Me.RadioSundryCreditors)
        Me.Controls.Add(Me.RadioSundryDebtors)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtCustomerSearch)
        Me.Controls.Add(Me.BtnPrint)
        Me.Controls.Add(Me.btnShow)
        Me.Controls.Add(Me.dtp1)
        Me.Name = "Absent_Account_List"
        Me.Text = "Absent_Account_List"
        Me.pnlWait.ResumeLayout(False)
        Me.pnlWait.PerformLayout()
        CType(Me.dg1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents pnlWait As System.Windows.Forms.Panel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCreditBal As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtDebitBal As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TxtGrandTotal As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
    Friend WithEvents dg1 As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnPrintHindi As System.Windows.Forms.Button
    Friend WithEvents RadioAll As System.Windows.Forms.RadioButton
    Friend WithEvents RadioSundryCreditors As System.Windows.Forms.RadioButton
    Friend WithEvents RadioSundryDebtors As System.Windows.Forms.RadioButton
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtCustomerSearch As System.Windows.Forms.TextBox
    Friend WithEvents BtnPrint As System.Windows.Forms.Button
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents dtp1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEntryDate As System.Windows.Forms.TextBox
    Friend WithEvents LabelDaysLess As System.Windows.Forms.Label
    Friend WithEvents txtLessDays As System.Windows.Forms.TextBox
    Friend WithEvents LabelDaysGreater As System.Windows.Forms.Label
    Friend WithEvents txtGreaterDays As System.Windows.Forms.TextBox
End Class
