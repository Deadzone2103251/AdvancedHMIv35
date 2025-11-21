<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form
    'Inherits CommonDialog

    'Form overrides dispose to clean up the component list.
    '   <System.Diagnostics.DebuggerNonUserCode()> _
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
    ' <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox10 = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.BtnExportarExcel = New System.Windows.Forms.Button()
        Me.ModbusTCPCom1 = New AdvancedHMIDrivers.ModbusTCPCom(Me.components)
        Me.BasicIndicator2 = New AdvancedHMIControls.BasicIndicator()
        Me.BasicIndicator10 = New AdvancedHMIControls.BasicIndicator()
        Me.AlignedLabel1 = New AdvancedHMIControls.AlignedLabel()
        Me.BasicIndicator1 = New AdvancedHMIControls.BasicIndicator()
        Me.BasicIndicator3 = New AdvancedHMIControls.BasicIndicator()
        Me.BasicIndicator4 = New AdvancedHMIControls.BasicIndicator()
        Me.dgvEventos = New System.Windows.Forms.DataGridView()
        Me.FormChangeButton2 = New MfgControl.AdvancedHMI.FormChangeButton()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.PictureBox10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ModbusTCPCom1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvEventos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(13, 1525)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(380, 139)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "For Development Source Code Visit" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "http://www.advancedhmi.com"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'PictureBox10
        '
        Me.PictureBox10.Image = CType(resources.GetObject("PictureBox10.Image"), System.Drawing.Image)
        Me.PictureBox10.InitialImage = Nothing
        Me.PictureBox10.Location = New System.Drawing.Point(162, 152)
        Me.PictureBox10.Name = "PictureBox10"
        Me.PictureBox10.Size = New System.Drawing.Size(601, 356)
        Me.PictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox10.TabIndex = 33
        Me.PictureBox10.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 500
        '
        'BtnExportarExcel
        '
        Me.BtnExportarExcel.Location = New System.Drawing.Point(845, 22)
        Me.BtnExportarExcel.Name = "BtnExportarExcel"
        Me.BtnExportarExcel.Size = New System.Drawing.Size(213, 27)
        Me.BtnExportarExcel.TabIndex = 39
        Me.BtnExportarExcel.Text = "Exportar a Excel"
        Me.BtnExportarExcel.UseVisualStyleBackColor = True
        '
        'ModbusTCPCom1
        '
        Me.ModbusTCPCom1.DisableSubscriptions = False
        Me.ModbusTCPCom1.IniFileName = ""
        Me.ModbusTCPCom1.IniFileSection = Nothing
        Me.ModbusTCPCom1.IPAddress = "127.0.0.1"
        Me.ModbusTCPCom1.MaxReadGroupSize = 200
        Me.ModbusTCPCom1.PollRateOverride = 1
        Me.ModbusTCPCom1.ProtocolType = MfgControl.AdvancedHMI.Drivers.ModbusTCP.ProtocolOptions.TCP
        Me.ModbusTCPCom1.SwapBytes = True
        Me.ModbusTCPCom1.SwapWords = False
        Me.ModbusTCPCom1.TagAliasFile = ".\TagAlias.txt"
        Me.ModbusTCPCom1.TcpipPort = CType(502US, UShort)
        Me.ModbusTCPCom1.TimeOut = 1000
        Me.ModbusTCPCom1.UnitId = CType(1, Byte)
        '
        'BasicIndicator2
        '
        Me.BasicIndicator2.Color1 = System.Drawing.Color.Red
        Me.BasicIndicator2.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator2.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator2.ComComponent = Me.ModbusTCPCom1
        Me.BasicIndicator2.Location = New System.Drawing.Point(172, 205)
        Me.BasicIndicator2.Name = "BasicIndicator2"
        Me.BasicIndicator2.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator2.OutlineWidth = 1
        Me.BasicIndicator2.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator2.PLCAddressSelectColor2 = "4001"
        Me.BasicIndicator2.PLCAddressSelectColor3 = "4001"
        Me.BasicIndicator2.SelectColor2 = False
        Me.BasicIndicator2.SelectColor3 = False
        Me.BasicIndicator2.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator2.Size = New System.Drawing.Size(14, 14)
        Me.BasicIndicator2.TabIndex = 36
        Me.BasicIndicator2.Text2 = Nothing
        Me.BasicIndicator2.Text3 = Nothing
        '
        'BasicIndicator10
        '
        Me.BasicIndicator10.Color1 = System.Drawing.Color.Red
        Me.BasicIndicator10.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator10.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator10.ComComponent = Me.ModbusTCPCom1
        Me.BasicIndicator10.Location = New System.Drawing.Point(489, 325)
        Me.BasicIndicator10.Name = "BasicIndicator10"
        Me.BasicIndicator10.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator10.OutlineWidth = 1
        Me.BasicIndicator10.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator10.PLCAddressSelectColor2 = "4001"
        Me.BasicIndicator10.PLCAddressSelectColor3 = "4001"
        Me.BasicIndicator10.SelectColor2 = False
        Me.BasicIndicator10.SelectColor3 = False
        Me.BasicIndicator10.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator10.Size = New System.Drawing.Size(15, 15)
        Me.BasicIndicator10.TabIndex = 34
        Me.BasicIndicator10.Text2 = Nothing
        Me.BasicIndicator10.Text3 = Nothing
        '
        'AlignedLabel1
        '
        Me.AlignedLabel1.ComComponent = Me.ModbusTCPCom1
        Me.AlignedLabel1.Font = New System.Drawing.Font("Arial", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlignedLabel1.ForeColor = System.Drawing.Color.White
        Me.AlignedLabel1.ForeColorInLimits = System.Drawing.Color.White
        Me.AlignedLabel1.ForeColorOverLimit = System.Drawing.Color.Red
        Me.AlignedLabel1.ForeColorUnderLimit = System.Drawing.Color.Yellow
        Me.AlignedLabel1.KeypadAlphanumeric = False
        Me.AlignedLabel1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.AlignedLabel1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.AlignedLabel1.KeypadMaxValue = 0R
        Me.AlignedLabel1.KeypadMinValue = 0R
        Me.AlignedLabel1.KeypadPasscode = Nothing
        Me.AlignedLabel1.KeypadScaleFactor = 1.0R
        Me.AlignedLabel1.KeypadShowCurrentValue = False
        Me.AlignedLabel1.KeypadText = Nothing
        Me.AlignedLabel1.KeypadWidth = 300
        Me.AlignedLabel1.Location = New System.Drawing.Point(392, 12)
        Me.AlignedLabel1.Name = "AlignedLabel1"
        Me.AlignedLabel1.NumericFormat = Nothing
        Me.AlignedLabel1.PLCAddressKeypad = ""
        Me.AlignedLabel1.PLCAddressValue = Nothing
        Me.AlignedLabel1.PLCAddressValueLimitLower = Nothing
        Me.AlignedLabel1.PLCAddressValueLimitUpper = Nothing
        Me.AlignedLabel1.PLCAddressVisible = Nothing
        Me.AlignedLabel1.Prefix = Nothing
        Me.AlignedLabel1.Size = New System.Drawing.Size(223, 55)
        Me.AlignedLabel1.Suffix = Nothing
        Me.AlignedLabel1.TabIndex = 6
        Me.AlignedLabel1.Value = "CUARTO 1 "
        Me.AlignedLabel1.VisibleControl = AdvancedHMIControls.AlignedLabel.VisibleControlOptions.Always
        '
        'BasicIndicator1
        '
        Me.BasicIndicator1.Color1 = System.Drawing.Color.Red
        Me.BasicIndicator1.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator1.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator1.ComComponent = Me.ModbusTCPCom1
        Me.BasicIndicator1.Location = New System.Drawing.Point(172, 300)
        Me.BasicIndicator1.Name = "BasicIndicator1"
        Me.BasicIndicator1.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator1.OutlineWidth = 1
        Me.BasicIndicator1.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator1.PLCAddressSelectColor2 = "4002"
        Me.BasicIndicator1.PLCAddressSelectColor3 = "4002"
        Me.BasicIndicator1.SelectColor2 = False
        Me.BasicIndicator1.SelectColor3 = False
        Me.BasicIndicator1.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator1.Size = New System.Drawing.Size(14, 14)
        Me.BasicIndicator1.TabIndex = 40
        Me.BasicIndicator1.Text2 = Nothing
        Me.BasicIndicator1.Text3 = Nothing
        '
        'BasicIndicator3
        '
        Me.BasicIndicator3.Color1 = System.Drawing.Color.Red
        Me.BasicIndicator3.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator3.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator3.ComComponent = Me.ModbusTCPCom1
        Me.BasicIndicator3.Location = New System.Drawing.Point(172, 394)
        Me.BasicIndicator3.Name = "BasicIndicator3"
        Me.BasicIndicator3.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator3.OutlineWidth = 1
        Me.BasicIndicator3.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator3.PLCAddressSelectColor2 = "4003"
        Me.BasicIndicator3.PLCAddressSelectColor3 = "4003"
        Me.BasicIndicator3.SelectColor2 = False
        Me.BasicIndicator3.SelectColor3 = False
        Me.BasicIndicator3.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator3.Size = New System.Drawing.Size(14, 14)
        Me.BasicIndicator3.TabIndex = 41
        Me.BasicIndicator3.Text2 = Nothing
        Me.BasicIndicator3.Text3 = Nothing
        '
        'BasicIndicator4
        '
        Me.BasicIndicator4.Color1 = System.Drawing.Color.Red
        Me.BasicIndicator4.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator4.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator4.ComComponent = Me.ModbusTCPCom1
        Me.BasicIndicator4.Location = New System.Drawing.Point(172, 484)
        Me.BasicIndicator4.Name = "BasicIndicator4"
        Me.BasicIndicator4.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator4.OutlineWidth = 1
        Me.BasicIndicator4.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator4.PLCAddressSelectColor2 = "4004"
        Me.BasicIndicator4.PLCAddressSelectColor3 = "4004"
        Me.BasicIndicator4.SelectColor2 = False
        Me.BasicIndicator4.SelectColor3 = False
        Me.BasicIndicator4.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator4.Size = New System.Drawing.Size(14, 14)
        Me.BasicIndicator4.TabIndex = 42
        Me.BasicIndicator4.Text2 = Nothing
        Me.BasicIndicator4.Text3 = Nothing
        '
        'dgvEventos
        '
        Me.dgvEventos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEventos.Location = New System.Drawing.Point(12, 532)
        Me.dgvEventos.Name = "dgvEventos"
        Me.dgvEventos.Size = New System.Drawing.Size(1046, 192)
        Me.dgvEventos.TabIndex = 43
        '
        'FormChangeButton2
        '
        Me.FormChangeButton2.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.FormChangeButton2.ComComponent = Nothing
        Me.FormChangeButton2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormChangeButton2.ForeColor = System.Drawing.Color.Black
        Me.FormChangeButton2.FormToOpen = GetType(MfgControl.AdvancedHMI.Form1)
        Me.FormChangeButton2.KeypadWidth = 300
        Me.FormChangeButton2.Location = New System.Drawing.Point(769, 315)
        Me.FormChangeButton2.Name = "FormChangeButton2"
        Me.FormChangeButton2.Passcode = Nothing
        Me.FormChangeButton2.PasswordChar = False
        Me.FormChangeButton2.PLCAddressVisible = ""
        Me.FormChangeButton2.Size = New System.Drawing.Size(107, 37)
        Me.FormChangeButton2.TabIndex = 8
        Me.FormChangeButton2.Text = "CUARTO 2"
        Me.FormChangeButton2.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(845, 499)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(213, 27)
        Me.Button1.TabIndex = 44
        Me.Button1.Text = "Limpiar SOE"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'MainForm
        '
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1070, 736)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.dgvEventos)
        Me.Controls.Add(Me.BasicIndicator4)
        Me.Controls.Add(Me.BasicIndicator3)
        Me.Controls.Add(Me.BasicIndicator1)
        Me.Controls.Add(Me.BtnExportarExcel)
        Me.Controls.Add(Me.BasicIndicator2)
        Me.Controls.Add(Me.BasicIndicator10)
        Me.Controls.Add(Me.PictureBox10)
        Me.Controls.Add(Me.FormChangeButton2)
        Me.Controls.Add(Me.AlignedLabel1)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.ForeColor = System.Drawing.Color.Black
        Me.HelpButton = True
        Me.KeyPreview = True
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "AdvancedHMI v3.99y"
        CType(Me.PictureBox10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ModbusTCPCom1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvEventos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ModbusTCPCom1 As AdvancedHMIDrivers.ModbusTCPCom
    Friend WithEvents AlignedLabel1 As AdvancedHMIControls.AlignedLabel
    Friend WithEvents FormChangeButton2 As FormChangeButton
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents BasicIndicator10 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents BasicIndicator2 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents Timer1 As Timer
    Friend WithEvents BtnExportarExcel As Button
    Friend WithEvents BasicIndicator1 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents BasicIndicator3 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents BasicIndicator4 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents dgvEventos As DataGridView
    Friend WithEvents Button1 As Button
End Class
