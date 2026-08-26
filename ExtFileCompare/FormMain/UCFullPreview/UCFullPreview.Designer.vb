<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCFullPreview
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If (disposing) Then
                Cleanup()
            End If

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
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Button_ImageFitView = New System.Windows.Forms.Button()
        Me.Button_ImageSwitch = New System.Windows.Forms.Button()
        Me.TextBox_File = New System.Windows.Forms.TextBox()
        Me.Button_Close = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.Button_ImageFitView)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Button_ImageSwitch)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TextBox_File)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Button_Close)
        Me.SplitContainer1.Size = New System.Drawing.Size(616, 505)
        Me.SplitContainer1.SplitterDistance = 36
        Me.SplitContainer1.SplitterWidth = 1
        Me.SplitContainer1.TabIndex = 0
        '
        'Button_ImageFitView
        '
        Me.Button_ImageFitView.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button_ImageFitView.Image = Global.ExtFileCompare.My.Resources.Resources.imageres_5366_16x16_32
        Me.Button_ImageFitView.Location = New System.Drawing.Point(453, 3)
        Me.Button_ImageFitView.Name = "Button_ImageFitView"
        Me.Button_ImageFitView.Size = New System.Drawing.Size(30, 30)
        Me.Button_ImageFitView.TabIndex = 3
        Me.ToolTip1.SetToolTip(Me.Button_ImageFitView, "Fit image to view")
        Me.Button_ImageFitView.UseVisualStyleBackColor = True
        '
        'Button_ImageSwitch
        '
        Me.Button_ImageSwitch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button_ImageSwitch.Image = Global.ExtFileCompare.My.Resources.Resources.imageres_5357_16x16_32
        Me.Button_ImageSwitch.Location = New System.Drawing.Point(489, 3)
        Me.Button_ImageSwitch.Name = "Button_ImageSwitch"
        Me.Button_ImageSwitch.Size = New System.Drawing.Size(30, 30)
        Me.Button_ImageSwitch.TabIndex = 2
        Me.ToolTip1.SetToolTip(Me.Button_ImageSwitch, "Switch between selected and parent image")
        Me.Button_ImageSwitch.UseVisualStyleBackColor = True
        '
        'TextBox_File
        '
        Me.TextBox_File.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox_File.BackColor = System.Drawing.SystemColors.Window
        Me.TextBox_File.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox_File.Cursor = System.Windows.Forms.Cursors.Default
        Me.TextBox_File.Location = New System.Drawing.Point(3, 12)
        Me.TextBox_File.Name = "TextBox_File"
        Me.TextBox_File.ReadOnly = True
        Me.TextBox_File.Size = New System.Drawing.Size(444, 15)
        Me.TextBox_File.TabIndex = 1
        '
        'Button_Close
        '
        Me.Button_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button_Close.Location = New System.Drawing.Point(525, 3)
        Me.Button_Close.Name = "Button_Close"
        Me.Button_Close.Size = New System.Drawing.Size(88, 30)
        Me.Button_Close.TabIndex = 0
        Me.Button_Close.Text = "Back"
        Me.ToolTip1.SetToolTip(Me.Button_Close, "Go back to main window")
        Me.Button_Close.UseVisualStyleBackColor = True
        '
        'UCFullPreview
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.Controls.Add(Me.SplitContainer1)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "UCFullPreview"
        Me.Size = New System.Drawing.Size(616, 505)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents TextBox_File As TextBox
    Friend WithEvents Button_Close As Button
    Friend WithEvents Button_ImageSwitch As Button
    Friend WithEvents Button_ImageFitView As Button
    Friend WithEvents ToolTip1 As ToolTip
End Class
