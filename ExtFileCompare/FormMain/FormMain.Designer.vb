<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMain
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMain))
        Me.Button_Select = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.NumericUpDown_FileMaxSize = New System.Windows.Forms.NumericUpDown()
        Me.LinkLabel_CacheClear = New System.Windows.Forms.LinkLabel()
        Me.CheckBox_Caching = New System.Windows.Forms.CheckBox()
        Me.ComboBox_HashingQuality = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ComboBox_HashingMethod = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ComboBox_HashingSize = New System.Windows.Forms.ComboBox()
        Me.CheckBox_CheckSubDirectorys = New System.Windows.Forms.CheckBox()
        Me.NumericUpDown_Threads = New System.Windows.Forms.NumericUpDown()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.NumericUpDown_MaxImageDiff = New System.Windows.Forms.NumericUpDown()
        Me.TextBox_Path = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ContextMenuStrip_Images = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem_Open = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_OpenExplorer = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripComboBox_ShowDiffPreview = New System.Windows.Forms.ToolStripComboBox()
        Me.ToolStripMenuItem_CalcImageScore = New System.Windows.Forms.ToolStripMenuItem()
        Me.SelectedOnlyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SelectedParentNodesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripMenuItem_CalcQualitySelected = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_CalcImageRes = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_CalcResNodeOnly = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_CalcResNodeAll = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripMenuItem_CalcResSelected = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_CalcFileTime = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_CalcTimeNodeOnly = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_CalcTimeNodeAll = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripMenuItem_CalcTimeSelected = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripMenuItem_Remove = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripProgressBar_Progress = New System.Windows.Forms.ToolStripProgressBar()
        Me.ToolStripStatusLabel_Progress = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader7 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ToolTip_Info = New System.Windows.Forms.ToolTip(Me.components)
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.ClassTreeViewColumns_Images = New ExtFileCompare.ClassTreeViewColumns()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ToolStripComboBox_SortBy = New System.Windows.Forms.ToolStripComboBox()
        Me.ToolStripMenuItem_FileDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_FilePrevious = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_FileNext = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem_FileMore = New System.Windows.Forms.ToolStripMenuItem()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.GroupBox_ImageSelected = New System.Windows.Forms.GroupBox()
        Me.PictureBox_ImageAPreview = New System.Windows.Forms.PictureBox()
        Me.GroupBox_ImageParent = New System.Windows.Forms.GroupBox()
        Me.PictureBox_ImageBPreview = New System.Windows.Forms.PictureBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.ClassListViewEx_FailedFiles = New ExtFileCompare.ClassListViewEx()
        Me.ColumnHeader11 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.GroupBox1.SuspendLayout()
        CType(Me.NumericUpDown_FileMaxSize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericUpDown_Threads, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericUpDown_MaxImageDiff, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip_Images.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.GroupBox_ImageSelected.SuspendLayout()
        CType(Me.PictureBox_ImageAPreview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox_ImageParent.SuspendLayout()
        CType(Me.PictureBox_ImageBPreview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button_Select
        '
        Me.Button_Select.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button_Select.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Button_Select.Location = New System.Drawing.Point(1148, 21)
        Me.Button_Select.Name = "Button_Select"
        Me.Button_Select.Size = New System.Drawing.Size(86, 23)
        Me.Button_Select.TabIndex = 0
        Me.Button_Select.Text = "Select"
        Me.Button_Select.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.NumericUpDown_FileMaxSize)
        Me.GroupBox1.Controls.Add(Me.LinkLabel_CacheClear)
        Me.GroupBox1.Controls.Add(Me.CheckBox_Caching)
        Me.GroupBox1.Controls.Add(Me.ComboBox_HashingQuality)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.ComboBox_HashingMethod)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.ComboBox_HashingSize)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CheckSubDirectorys)
        Me.GroupBox1.Controls.Add(Me.NumericUpDown_Threads)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.NumericUpDown_MaxImageDiff)
        Me.GroupBox1.Controls.Add(Me.TextBox_Path)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Button_Select)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1240, 152)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Image directory and settings"
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(1003, 105)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(97, 13)
        Me.Label6.TabIndex = 14
        Me.Label6.Text = "Max. file size (MB)"
        '
        'NumericUpDown_FileMaxSize
        '
        Me.NumericUpDown_FileMaxSize.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumericUpDown_FileMaxSize.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        Me.NumericUpDown_FileMaxSize.Location = New System.Drawing.Point(1106, 102)
        Me.NumericUpDown_FileMaxSize.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.NumericUpDown_FileMaxSize.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumericUpDown_FileMaxSize.Name = "NumericUpDown_FileMaxSize"
        Me.NumericUpDown_FileMaxSize.Size = New System.Drawing.Size(128, 22)
        Me.NumericUpDown_FileMaxSize.TabIndex = 13
        Me.ToolTip_Info.SetToolTip(Me.NumericUpDown_FileMaxSize, "Maximum file size." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WARNING: Too large file sizes may cause ""Out of Memory"" err" &
        "ors when loading images.")
        Me.NumericUpDown_FileMaxSize.Value = New Decimal(New Integer() {100, 0, 0, 0})
        '
        'LinkLabel_CacheClear
        '
        Me.LinkLabel_CacheClear.ActiveLinkColor = System.Drawing.SystemColors.HotTrack
        Me.LinkLabel_CacheClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LinkLabel_CacheClear.AutoSize = True
        Me.LinkLabel_CacheClear.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.LinkLabel_CacheClear.LinkColor = System.Drawing.SystemColors.HotTrack
        Me.LinkLabel_CacheClear.Location = New System.Drawing.Point(1056, 131)
        Me.LinkLabel_CacheClear.Name = "LinkLabel_CacheClear"
        Me.LinkLabel_CacheClear.Size = New System.Drawing.Size(67, 13)
        Me.LinkLabel_CacheClear.TabIndex = 12
        Me.LinkLabel_CacheClear.TabStop = True
        Me.LinkLabel_CacheClear.Text = "Clear Cache"
        Me.LinkLabel_CacheClear.VisitedLinkColor = System.Drawing.SystemColors.HotTrack
        '
        'CheckBox_Caching
        '
        Me.CheckBox_Caching.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox_Caching.AutoSize = True
        Me.CheckBox_Caching.Location = New System.Drawing.Point(1129, 130)
        Me.CheckBox_Caching.Name = "CheckBox_Caching"
        Me.CheckBox_Caching.Size = New System.Drawing.Size(105, 17)
        Me.CheckBox_Caching.TabIndex = 11
        Me.CheckBox_Caching.Text = "Use hash cache"
        Me.ToolTip_Info.SetToolTip(Me.CheckBox_Caching, "When enabled, hashes will be saved and loaded when needed to speed up the hashing" &
        "  process.")
        Me.CheckBox_Caching.UseVisualStyleBackColor = True
        '
        'ComboBox_HashingQuality
        '
        Me.ComboBox_HashingQuality.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox_HashingQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_HashingQuality.FormattingEnabled = True
        Me.ComboBox_HashingQuality.Location = New System.Drawing.Point(1106, 75)
        Me.ComboBox_HashingQuality.Name = "ComboBox_HashingQuality"
        Me.ComboBox_HashingQuality.Size = New System.Drawing.Size(128, 21)
        Me.ComboBox_HashingQuality.TabIndex = 10
        Me.ToolTip_Info.SetToolTip(Me.ComboBox_HashingQuality, "Higher quality image processing will slow down processing speed.")
        '
        'Label5
        '
        Me.Label5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(1021, 78)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Quality/Speed"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 105)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(93, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Hashing method"
        '
        'ComboBox_HashingMethod
        '
        Me.ComboBox_HashingMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_HashingMethod.FormattingEnabled = True
        Me.ComboBox_HashingMethod.Location = New System.Drawing.Point(130, 102)
        Me.ComboBox_HashingMethod.Name = "ComboBox_HashingMethod"
        Me.ComboBox_HashingMethod.Size = New System.Drawing.Size(128, 21)
        Me.ComboBox_HashingMethod.TabIndex = 7
        Me.ToolTip_Info.SetToolTip(Me.ComboBox_HashingMethod, resources.GetString("ComboBox_HashingMethod.ToolTip"))
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Hashing size"
        '
        'ComboBox_HashingSize
        '
        Me.ComboBox_HashingSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_HashingSize.FormattingEnabled = True
        Me.ComboBox_HashingSize.Location = New System.Drawing.Point(130, 75)
        Me.ComboBox_HashingSize.Name = "ComboBox_HashingSize"
        Me.ComboBox_HashingSize.Size = New System.Drawing.Size(128, 21)
        Me.ComboBox_HashingSize.TabIndex = 5
        Me.ToolTip_Info.SetToolTip(Me.ComboBox_HashingSize, "Image comparing size in pixels." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Smaller image sizes can speed up processing but " &
        "does not detect smaller details in the image and could also result in false posi" &
        "tives.")
        '
        'CheckBox_CheckSubDirectorys
        '
        Me.CheckBox_CheckSubDirectorys.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox_CheckSubDirectorys.AutoSize = True
        Me.CheckBox_CheckSubDirectorys.Location = New System.Drawing.Point(1055, 25)
        Me.CheckBox_CheckSubDirectorys.Name = "CheckBox_CheckSubDirectorys"
        Me.CheckBox_CheckSubDirectorys.Size = New System.Drawing.Size(87, 17)
        Me.CheckBox_CheckSubDirectorys.TabIndex = 4
        Me.CheckBox_CheckSubDirectorys.Text = "Sub Folders"
        Me.ToolTip_Info.SetToolTip(Me.CheckBox_CheckSubDirectorys, "Search images in sub folders when enabled.")
        Me.CheckBox_CheckSubDirectorys.UseVisualStyleBackColor = True
        '
        'NumericUpDown_Threads
        '
        Me.NumericUpDown_Threads.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumericUpDown_Threads.Location = New System.Drawing.Point(1168, 47)
        Me.NumericUpDown_Threads.Name = "NumericUpDown_Threads"
        Me.NumericUpDown_Threads.Size = New System.Drawing.Size(66, 22)
        Me.NumericUpDown_Threads.TabIndex = 3
        Me.ToolTip_Info.SetToolTip(Me.NumericUpDown_Threads, "How many processing threads will be used.")
        Me.NumericUpDown_Threads.Value = New Decimal(New Integer() {4, 0, 0, 0})
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(1052, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Threads"
        '
        'NumericUpDown_MaxImageDiff
        '
        Me.NumericUpDown_MaxImageDiff.Location = New System.Drawing.Point(130, 47)
        Me.NumericUpDown_MaxImageDiff.Name = "NumericUpDown_MaxImageDiff"
        Me.NumericUpDown_MaxImageDiff.Size = New System.Drawing.Size(66, 22)
        Me.NumericUpDown_MaxImageDiff.TabIndex = 1
        Me.ToolTip_Info.SetToolTip(Me.NumericUpDown_MaxImageDiff, "Average difference between images in percent.")
        Me.NumericUpDown_MaxImageDiff.Value = New Decimal(New Integer() {95, 0, 0, 0})
        '
        'TextBox_Path
        '
        Me.TextBox_Path.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox_Path.BackColor = System.Drawing.SystemColors.Window
        Me.TextBox_Path.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox_Path.Location = New System.Drawing.Point(6, 26)
        Me.TextBox_Path.Name = "TextBox_Path"
        Me.TextBox_Path.ReadOnly = True
        Me.TextBox_Path.Size = New System.Drawing.Size(1043, 15)
        Me.TextBox_Path.TabIndex = 1
        Me.TextBox_Path.Text = "Select directory"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 49)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Difference"
        '
        'ContextMenuStrip_Images
        '
        Me.ContextMenuStrip_Images.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem_Open, Me.ToolStripMenuItem_OpenExplorer, Me.ToolStripSeparator1, Me.ToolStripMenuItem1, Me.ToolStripComboBox_ShowDiffPreview, Me.ToolStripMenuItem_CalcImageScore, Me.ToolStripMenuItem_CalcImageRes, Me.ToolStripMenuItem_CalcFileTime, Me.ToolStripSeparator2, Me.ToolStripMenuItem_Remove})
        Me.ContextMenuStrip_Images.Name = "ContextMenuStrip_Images"
        Me.ContextMenuStrip_Images.Size = New System.Drawing.Size(230, 219)
        '
        'ToolStripMenuItem_Open
        '
        Me.ToolStripMenuItem_Open.Image = CType(resources.GetObject("ToolStripMenuItem_Open.Image"), System.Drawing.Image)
        Me.ToolStripMenuItem_Open.Name = "ToolStripMenuItem_Open"
        Me.ToolStripMenuItem_Open.Size = New System.Drawing.Size(229, 22)
        Me.ToolStripMenuItem_Open.Text = "Open"
        '
        'ToolStripMenuItem_OpenExplorer
        '
        Me.ToolStripMenuItem_OpenExplorer.Name = "ToolStripMenuItem_OpenExplorer"
        Me.ToolStripMenuItem_OpenExplorer.Size = New System.Drawing.Size(229, 22)
        Me.ToolStripMenuItem_OpenExplorer.Text = "Open in explorer"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(226, 6)
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Enabled = False
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(229, 22)
        Me.ToolStripMenuItem1.Text = "Show difference in preview:"
        '
        'ToolStripComboBox_ShowDiffPreview
        '
        Me.ToolStripComboBox_ShowDiffPreview.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ToolStripComboBox_ShowDiffPreview.DropDownWidth = 150
        Me.ToolStripComboBox_ShowDiffPreview.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.ToolStripComboBox_ShowDiffPreview.Name = "ToolStripComboBox_ShowDiffPreview"
        Me.ToolStripComboBox_ShowDiffPreview.Size = New System.Drawing.Size(121, 23)
        '
        'ToolStripMenuItem_CalcImageScore
        '
        Me.ToolStripMenuItem_CalcImageScore.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SelectedOnlyToolStripMenuItem, Me.SelectedParentNodesToolStripMenuItem, Me.ToolStripSeparator3, Me.ToolStripMenuItem_CalcQualitySelected})
        Me.ToolStripMenuItem_CalcImageScore.Image = CType(resources.GetObject("ToolStripMenuItem_CalcImageScore.Image"), System.Drawing.Image)
        Me.ToolStripMenuItem_CalcImageScore.Name = "ToolStripMenuItem_CalcImageScore"
        Me.ToolStripMenuItem_CalcImageScore.Size = New System.Drawing.Size(229, 22)
        Me.ToolStripMenuItem_CalcImageScore.Text = "Calculate image quality score"
        '
        'SelectedOnlyToolStripMenuItem
        '
        Me.SelectedOnlyToolStripMenuItem.Name = "SelectedOnlyToolStripMenuItem"
        Me.SelectedOnlyToolStripMenuItem.Size = New System.Drawing.Size(232, 22)
        Me.SelectedOnlyToolStripMenuItem.Text = "Selected node only"
        '
        'SelectedParentNodesToolStripMenuItem
        '
        Me.SelectedParentNodesToolStripMenuItem.Name = "SelectedParentNodesToolStripMenuItem"
        Me.SelectedParentNodesToolStripMenuItem.Size = New System.Drawing.Size(232, 22)
        Me.SelectedParentNodesToolStripMenuItem.Text = "Selected + parent/child nodes"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(229, 6)
        '
        'ToolStripMenuItem_CalcQualitySelected
        '
        Me.ToolStripMenuItem_CalcQualitySelected.CheckOnClick = True
        Me.ToolStripMenuItem_CalcQualitySelected.Name = "ToolStripMenuItem_CalcQualitySelected"
        Me.ToolStripMenuItem_CalcQualitySelected.Size = New System.Drawing.Size(232, 22)
        Me.ToolStripMenuItem_CalcQualitySelected.Text = "Calculate when selected"
        '
        'ToolStripMenuItem_CalcImageRes
        '
        Me.ToolStripMenuItem_CalcImageRes.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem_CalcResNodeOnly, Me.ToolStripMenuItem_CalcResNodeAll, Me.ToolStripSeparator4, Me.ToolStripMenuItem_CalcResSelected})
        Me.ToolStripMenuItem_CalcImageRes.Image = Global.ExtFileCompare.My.Resources.Resources.imageres_5366_16x16_32
        Me.ToolStripMenuItem_CalcImageRes.Name = "ToolStripMenuItem_CalcImageRes"
        Me.ToolStripMenuItem_CalcImageRes.Size = New System.Drawing.Size(229, 22)
        Me.ToolStripMenuItem_CalcImageRes.Text = "Calculate image resolution"
        '
        'ToolStripMenuItem_CalcResNodeOnly
        '
        Me.ToolStripMenuItem_CalcResNodeOnly.Name = "ToolStripMenuItem_CalcResNodeOnly"
        Me.ToolStripMenuItem_CalcResNodeOnly.Size = New System.Drawing.Size(232, 22)
        Me.ToolStripMenuItem_CalcResNodeOnly.Text = "Selected node only"
        '
        'ToolStripMenuItem_CalcResNodeAll
        '
        Me.ToolStripMenuItem_CalcResNodeAll.Name = "ToolStripMenuItem_CalcResNodeAll"
        Me.ToolStripMenuItem_CalcResNodeAll.Size = New System.Drawing.Size(232, 22)
        Me.ToolStripMenuItem_CalcResNodeAll.Text = "Selected + parent/child nodes"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(229, 6)
        '
        'ToolStripMenuItem_CalcResSelected
        '
        Me.ToolStripMenuItem_CalcResSelected.Checked = True
        Me.ToolStripMenuItem_CalcResSelected.CheckOnClick = True
        Me.ToolStripMenuItem_CalcResSelected.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ToolStripMenuItem_CalcResSelected.Name = "ToolStripMenuItem_CalcResSelected"
        Me.ToolStripMenuItem_CalcResSelected.Size = New System.Drawing.Size(232, 22)
        Me.ToolStripMenuItem_CalcResSelected.Text = "Calculate when selected"
        '
        'ToolStripMenuItem_CalcFileTime
        '
        Me.ToolStripMenuItem_CalcFileTime.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem_CalcTimeNodeOnly, Me.ToolStripMenuItem_CalcTimeNodeAll, Me.ToolStripSeparator5, Me.ToolStripMenuItem_CalcTimeSelected})
        Me.ToolStripMenuItem_CalcFileTime.Image = Global.ExtFileCompare.My.Resources.Resources.imageres_5343_16x16_32
        Me.ToolStripMenuItem_CalcFileTime.Name = "ToolStripMenuItem_CalcFileTime"
        Me.ToolStripMenuItem_CalcFileTime.Size = New System.Drawing.Size(229, 22)
        Me.ToolStripMenuItem_CalcFileTime.Text = "Calculate file last edit time"
        '
        'ToolStripMenuItem_CalcTimeNodeOnly
        '
        Me.ToolStripMenuItem_CalcTimeNodeOnly.Name = "ToolStripMenuItem_CalcTimeNodeOnly"
        Me.ToolStripMenuItem_CalcTimeNodeOnly.Size = New System.Drawing.Size(232, 22)
        Me.ToolStripMenuItem_CalcTimeNodeOnly.Text = "Selected node only"
        '
        'ToolStripMenuItem_CalcTimeNodeAll
        '
        Me.ToolStripMenuItem_CalcTimeNodeAll.Name = "ToolStripMenuItem_CalcTimeNodeAll"
        Me.ToolStripMenuItem_CalcTimeNodeAll.Size = New System.Drawing.Size(232, 22)
        Me.ToolStripMenuItem_CalcTimeNodeAll.Text = "Selected + parent/child nodes"
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(229, 6)
        '
        'ToolStripMenuItem_CalcTimeSelected
        '
        Me.ToolStripMenuItem_CalcTimeSelected.Checked = True
        Me.ToolStripMenuItem_CalcTimeSelected.CheckOnClick = True
        Me.ToolStripMenuItem_CalcTimeSelected.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ToolStripMenuItem_CalcTimeSelected.Name = "ToolStripMenuItem_CalcTimeSelected"
        Me.ToolStripMenuItem_CalcTimeSelected.Size = New System.Drawing.Size(232, 22)
        Me.ToolStripMenuItem_CalcTimeSelected.Text = "Calculate when selected"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(226, 6)
        '
        'ToolStripMenuItem_Remove
        '
        Me.ToolStripMenuItem_Remove.Image = CType(resources.GetObject("ToolStripMenuItem_Remove.Image"), System.Drawing.Image)
        Me.ToolStripMenuItem_Remove.Name = "ToolStripMenuItem_Remove"
        Me.ToolStripMenuItem_Remove.Size = New System.Drawing.Size(229, 22)
        Me.ToolStripMenuItem_Remove.Text = "Remove"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.SystemColors.Control
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripProgressBar_Progress, Me.ToolStripStatusLabel_Progress})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 839)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1264, 22)
        Me.StatusStrip1.TabIndex = 5
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripProgressBar_Progress
        '
        Me.ToolStripProgressBar_Progress.Name = "ToolStripProgressBar_Progress"
        Me.ToolStripProgressBar_Progress.Size = New System.Drawing.Size(100, 16)
        Me.ToolStripProgressBar_Progress.Visible = False
        '
        'ToolStripStatusLabel_Progress
        '
        Me.ToolStripStatusLabel_Progress.Name = "ToolStripStatusLabel_Progress"
        Me.ToolStripStatusLabel_Progress.Size = New System.Drawing.Size(119, 17)
        Me.ToolStripStatusLabel_Progress.Text = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel_Progress.Visible = False
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "File A"
        Me.ColumnHeader2.Width = 250
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Text = "File B"
        Me.ColumnHeader6.Width = 250
        '
        'ColumnHeader7
        '
        Me.ColumnHeader7.Text = "Difference Ratio"
        Me.ColumnHeader7.Width = 75
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Size A"
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Size B"
        '
        'ToolTip_Info
        '
        Me.ToolTip_Info.AutoPopDelay = 30000
        Me.ToolTip_Info.InitialDelay = 500
        Me.ToolTip_Info.ReshowDelay = 100
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Location = New System.Drawing.Point(12, 170)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1240, 666)
        Me.TabControl1.TabIndex = 1
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.SplitContainer1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Size = New System.Drawing.Size(1232, 640)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Image compare"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.ClassTreeViewColumns_Images)
        Me.SplitContainer1.Panel1.Controls.Add(Me.MenuStrip1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(1232, 640)
        Me.SplitContainer1.SplitterDistance = 795
        Me.SplitContainer1.TabIndex = 4
        '
        'ClassTreeViewColumns_Images
        '
        Me.ClassTreeViewColumns_Images.AutoScroll = True
        Me.ClassTreeViewColumns_Images.BackColor = System.Drawing.SystemColors.Window
        Me.ClassTreeViewColumns_Images.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ClassTreeViewColumns_Images.Location = New System.Drawing.Point(0, 27)
        Me.ClassTreeViewColumns_Images.m_GridView = True
        Me.ClassTreeViewColumns_Images.Name = "ClassTreeViewColumns_Images"
        Me.ClassTreeViewColumns_Images.Size = New System.Drawing.Size(795, 613)
        Me.ClassTreeViewColumns_Images.TabIndex = 0
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripComboBox_SortBy, Me.ToolStripMenuItem_FileDelete, Me.ToolStripMenuItem_FilePrevious, Me.ToolStripMenuItem_FileNext, Me.ToolStripMenuItem_FileMore})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(795, 27)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ToolStripComboBox_SortBy
        '
        Me.ToolStripComboBox_SortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ToolStripComboBox_SortBy.Name = "ToolStripComboBox_SortBy"
        Me.ToolStripComboBox_SortBy.Size = New System.Drawing.Size(200, 23)
        '
        'ToolStripMenuItem_FileDelete
        '
        Me.ToolStripMenuItem_FileDelete.Image = Global.ExtFileCompare.My.Resources.Resources.imageres_5305_16x16_32
        Me.ToolStripMenuItem_FileDelete.Name = "ToolStripMenuItem_FileDelete"
        Me.ToolStripMenuItem_FileDelete.Size = New System.Drawing.Size(89, 23)
        Me.ToolStripMenuItem_FileDelete.Text = "Delete File"
        '
        'ToolStripMenuItem_FilePrevious
        '
        Me.ToolStripMenuItem_FilePrevious.Image = Global.ExtFileCompare.My.Resources.Resources.imageres_5315_16x16_32
        Me.ToolStripMenuItem_FilePrevious.Name = "ToolStripMenuItem_FilePrevious"
        Me.ToolStripMenuItem_FilePrevious.Size = New System.Drawing.Size(116, 23)
        Me.ToolStripMenuItem_FilePrevious.Text = "Previous Image"
        '
        'ToolStripMenuItem_FileNext
        '
        Me.ToolStripMenuItem_FileNext.Image = Global.ExtFileCompare.My.Resources.Resources.imageres_5311_16x16_32
        Me.ToolStripMenuItem_FileNext.Name = "ToolStripMenuItem_FileNext"
        Me.ToolStripMenuItem_FileNext.Size = New System.Drawing.Size(96, 23)
        Me.ToolStripMenuItem_FileNext.Text = "Next Image"
        '
        'ToolStripMenuItem_FileMore
        '
        Me.ToolStripMenuItem_FileMore.Name = "ToolStripMenuItem_FileMore"
        Me.ToolStripMenuItem_FileMore.Size = New System.Drawing.Size(56, 23)
        Me.ToolStripMenuItem_FileMore.Text = "More..."
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.GroupBox_ImageSelected)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.GroupBox_ImageParent)
        Me.SplitContainer2.Size = New System.Drawing.Size(433, 640)
        Me.SplitContainer2.SplitterDistance = 320
        Me.SplitContainer2.SplitterWidth = 1
        Me.SplitContainer2.TabIndex = 4
        '
        'GroupBox_ImageSelected
        '
        Me.GroupBox_ImageSelected.Controls.Add(Me.PictureBox_ImageAPreview)
        Me.GroupBox_ImageSelected.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox_ImageSelected.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox_ImageSelected.Name = "GroupBox_ImageSelected"
        Me.GroupBox_ImageSelected.Size = New System.Drawing.Size(433, 320)
        Me.GroupBox_ImageSelected.TabIndex = 3
        Me.GroupBox_ImageSelected.TabStop = False
        Me.GroupBox_ImageSelected.Text = "Selected Image"
        '
        'PictureBox_ImageAPreview
        '
        Me.PictureBox_ImageAPreview.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox_ImageAPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox_ImageAPreview.Location = New System.Drawing.Point(3, 18)
        Me.PictureBox_ImageAPreview.Name = "PictureBox_ImageAPreview"
        Me.PictureBox_ImageAPreview.Size = New System.Drawing.Size(427, 299)
        Me.PictureBox_ImageAPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox_ImageAPreview.TabIndex = 0
        Me.PictureBox_ImageAPreview.TabStop = False
        '
        'GroupBox_ImageParent
        '
        Me.GroupBox_ImageParent.Controls.Add(Me.PictureBox_ImageBPreview)
        Me.GroupBox_ImageParent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox_ImageParent.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox_ImageParent.Name = "GroupBox_ImageParent"
        Me.GroupBox_ImageParent.Size = New System.Drawing.Size(433, 319)
        Me.GroupBox_ImageParent.TabIndex = 4
        Me.GroupBox_ImageParent.TabStop = False
        Me.GroupBox_ImageParent.Text = "Parent Image"
        '
        'PictureBox_ImageBPreview
        '
        Me.PictureBox_ImageBPreview.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox_ImageBPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox_ImageBPreview.Location = New System.Drawing.Point(3, 18)
        Me.PictureBox_ImageBPreview.Name = "PictureBox_ImageBPreview"
        Me.PictureBox_ImageBPreview.Size = New System.Drawing.Size(427, 298)
        Me.PictureBox_ImageBPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox_ImageBPreview.TabIndex = 0
        Me.PictureBox_ImageBPreview.TabStop = False
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.ClassListViewEx_FailedFiles)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Size = New System.Drawing.Size(1232, 640)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Unsupported images"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'ClassListViewEx_FailedFiles
        '
        Me.ClassListViewEx_FailedFiles.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.ClassListViewEx_FailedFiles.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader11})
        Me.ClassListViewEx_FailedFiles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ClassListViewEx_FailedFiles.HideSelection = False
        Me.ClassListViewEx_FailedFiles.Location = New System.Drawing.Point(0, 0)
        Me.ClassListViewEx_FailedFiles.m_SetSortingColumn = True
        Me.ClassListViewEx_FailedFiles.Name = "ClassListViewEx_FailedFiles"
        Me.ClassListViewEx_FailedFiles.Size = New System.Drawing.Size(1232, 640)
        Me.ClassListViewEx_FailedFiles.TabIndex = 0
        Me.ClassListViewEx_FailedFiles.UseCompatibleStateImageBehavior = False
        Me.ClassListViewEx_FailedFiles.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader11
        '
        Me.ColumnHeader11.Text = "File"
        Me.ColumnHeader11.Width = 700
        '
        'FormMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(1264, 861)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MinimumSize = New System.Drawing.Size(640, 480)
        Me.Name = "FormMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ExtFileCompare"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.NumericUpDown_FileMaxSize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericUpDown_Threads, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericUpDown_MaxImageDiff, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip_Images.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.GroupBox_ImageSelected.ResumeLayout(False)
        CType(Me.PictureBox_ImageAPreview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox_ImageParent.ResumeLayout(False)
        CType(Me.PictureBox_ImageBPreview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button_Select As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TextBox_Path As TextBox
    Friend WithEvents NumericUpDown_MaxImageDiff As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox_ImageSelected As GroupBox
    Friend WithEvents PictureBox_ImageAPreview As PictureBox
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel_Progress As ToolStripStatusLabel
    Friend WithEvents ToolStripProgressBar_Progress As ToolStripProgressBar
    Friend WithEvents ContextMenuStrip_Images As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem_Open As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_OpenExplorer As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripMenuItem_Remove As ToolStripMenuItem
    Friend WithEvents NumericUpDown_Threads As NumericUpDown
    Friend WithEvents Label2 As Label
    Friend WithEvents CheckBox_CheckSubDirectorys As CheckBox
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents SplitContainer2 As SplitContainer
    Friend WithEvents GroupBox_ImageParent As GroupBox
    Friend WithEvents PictureBox_ImageBPreview As PictureBox
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents Label4 As Label
    Friend WithEvents ComboBox_HashingMethod As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ComboBox_HashingSize As ComboBox
    Friend WithEvents ComboBox_HashingQuality As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents CheckBox_Caching As CheckBox
    Friend WithEvents ToolTip_Info As ToolTip
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents ClassListViewEx_FailedFiles As ClassListViewEx
    Friend WithEvents ColumnHeader11 As ColumnHeader
    Friend WithEvents ClassTreeViewColumns_Images As ClassTreeViewColumns
    Friend WithEvents LinkLabel_CacheClear As LinkLabel
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripComboBox_ShowDiffPreview As ToolStripComboBox
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents Label6 As Label
    Friend WithEvents NumericUpDown_FileMaxSize As NumericUpDown
    Friend WithEvents ToolStripMenuItem_CalcImageScore As ToolStripMenuItem
    Friend WithEvents SelectedOnlyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SelectedParentNodesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_CalcImageRes As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents ToolStripMenuItem_CalcQualitySelected As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_CalcResSelected As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_CalcResNodeOnly As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_CalcResNodeAll As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ToolStripComboBox_SortBy As ToolStripComboBox
    Friend WithEvents ToolStripMenuItem_FileDelete As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_FilePrevious As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_FileNext As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_FileMore As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_CalcFileTime As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_CalcTimeNodeOnly As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_CalcTimeNodeAll As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents ToolStripMenuItem_CalcTimeSelected As ToolStripMenuItem
End Class
