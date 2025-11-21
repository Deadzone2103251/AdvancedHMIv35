<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.ModbusTCPCom1 = New AdvancedHMIDrivers.ModbusTCPCom(Me.components)
        Me.AlignedLabel1 = New AdvancedHMIControls.AlignedLabel()
        Me.FormChangeButton1 = New MfgControl.AdvancedHMI.FormChangeButton()
        CType(Me.ModbusTCPCom1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ModbusTCPCom1
        '
        Me.ModbusTCPCom1.DisableSubscriptions = False
        Me.ModbusTCPCom1.IniFileName = ""
        Me.ModbusTCPCom1.IniFileSection = Nothing
        Me.ModbusTCPCom1.IPAddress = "127.0.0.1"
        Me.ModbusTCPCom1.MaxReadGroupSize = 20
        Me.ModbusTCPCom1.PollRateOverride = 500
        Me.ModbusTCPCom1.ProtocolType = MfgControl.AdvancedHMI.Drivers.ModbusTCP.ProtocolOptions.TCP
        Me.ModbusTCPCom1.SwapBytes = True
        Me.ModbusTCPCom1.SwapWords = False
        Me.ModbusTCPCom1.TagAliasFile = ".\TagAlias.txt"
        Me.ModbusTCPCom1.TcpipPort = CType(502US, UShort)
        Me.ModbusTCPCom1.TimeOut = 3000
        Me.ModbusTCPCom1.UnitId = CType(1, Byte)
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
        Me.AlignedLabel1.Location = New System.Drawing.Point(390, 12)
        Me.AlignedLabel1.Margin = New System.Windows.Forms.Padding(2)
        Me.AlignedLabel1.Name = "AlignedLabel1"
        Me.AlignedLabel1.NumericFormat = Nothing
        Me.AlignedLabel1.PLCAddressKeypad = ""
        Me.AlignedLabel1.PLCAddressValue = Nothing
        Me.AlignedLabel1.PLCAddressValueLimitLower = Nothing
        Me.AlignedLabel1.PLCAddressValueLimitUpper = Nothing
        Me.AlignedLabel1.PLCAddressVisible = Nothing
        Me.AlignedLabel1.Prefix = Nothing
        Me.AlignedLabel1.Size = New System.Drawing.Size(194, 31)
        Me.AlignedLabel1.Suffix = Nothing
        Me.AlignedLabel1.TabIndex = 26
        Me.AlignedLabel1.Value = "CUARTO 1 "
        Me.AlignedLabel1.VisibleControl = AdvancedHMIControls.AlignedLabel.VisibleControlOptions.Always
        '
        'FormChangeButton1
        '
        Me.FormChangeButton1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.FormChangeButton1.ComComponent = Nothing
        Me.FormChangeButton1.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormChangeButton1.ForeColor = System.Drawing.Color.Black
        Me.FormChangeButton1.FormToOpen = GetType(MfgControl.AdvancedHMI.MainForm)
        Me.FormChangeButton1.KeypadWidth = 300
        Me.FormChangeButton1.Location = New System.Drawing.Point(936, 12)
        Me.FormChangeButton1.Name = "FormChangeButton1"
        Me.FormChangeButton1.Passcode = Nothing
        Me.FormChangeButton1.PasswordChar = False
        Me.FormChangeButton1.PLCAddressVisible = ""
        Me.FormChangeButton1.Size = New System.Drawing.Size(122, 26)
        Me.FormChangeButton1.TabIndex = 6
        Me.FormChangeButton1.Text = "Inicio"
        Me.FormChangeButton1.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1070, 736)
        Me.Controls.Add(Me.AlignedLabel1)
        Me.Controls.Add(Me.FormChangeButton1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.ModbusTCPCom1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FormChangeButton1 As FormChangeButton
    Friend WithEvents ModbusTCPCom1 As AdvancedHMIDrivers.ModbusTCPCom
    Friend WithEvents AlignedLabel1 As AdvancedHMIControls.AlignedLabel
End Class
