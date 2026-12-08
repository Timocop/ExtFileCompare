Public Class FormMain

    Structure STRUC_DIFF_MARKING_ITEM
        Dim iAlpha As Single

        Public Sub New(_Alpha As Single)
            iAlpha = _Alpha
        End Sub

        Public Overrides Function ToString() As String
            If (iAlpha <= 0.0F) Then
                Return "Hide"
            End If

            Return String.Format("Show {0}%", CInt(iAlpha * 100))
        End Function

    End Structure

    Structure STRUC_HASHING_METHOD_ITEM
        Dim iMethod As ClassScanner.ENUM_HASHING_METHOD

        Sub New(_Method As ClassScanner.ENUM_HASHING_METHOD)
            iMethod = _Method
        End Sub

        Public Overrides Function ToString() As String
            Select Case (iMethod)
                Case ClassScanner.ENUM_HASHING_METHOD.GDI
                    Return "Image GDI"

                Case ClassScanner.ENUM_HASHING_METHOD.MAGICK
                    Return "Image Magick"

                Case ClassScanner.ENUM_HASHING_METHOD.SKIA
                    Return "Image Skia"

                Case ClassScanner.ENUM_HASHING_METHOD.SHA256
                    Return "File SHA256"

                Case ClassScanner.ENUM_HASHING_METHOD.VIDEO_GDI
                    Return "Video FFmpeg (GDI)"
            End Select

            Return "Unknown"
        End Function

    End Structure

    Structure STRUC_HASHING_SIZE_ITEM
        Dim iSize As Integer

        Sub New(_Size As Integer)
            iSize = _Size
        End Sub

        Public Overrides Function ToString() As String
            Return String.Format("{0}x{0} px", iSize)
        End Function

    End Structure

    Private g_bIgnoreSelection As Boolean = False
    Private g_bInitFinished As Boolean = False
    Private g_ClassScanner As ClassScanner

    Private g_mImageLastEditThreads As New List(Of KeyValuePair(Of Object, Threading.Thread))
    Private g_mImageQualityThreads As New List(Of KeyValuePair(Of Object, Threading.Thread))
    Private g_mImageResolutionThreads As New List(Of KeyValuePair(Of Object, Threading.Thread))
    Private g_mPreviewASelector As Threading.Thread = Nothing
    Private g_mPreviewASelectorFile As String = ""
    Private g_mPreviewASelectorUpdate As Boolean = False
    Private g_mPreviewBSelector As Threading.Thread = Nothing
    Private g_mPreviewBSelectorFile As String = ""
    Private g_mPreviewBSelectorUpdate As Boolean = False
    Private g_mPreviewSelectorUpdateLock As New Object
    Private g_mPreviousSelectedColoredNodes As New List(Of Tuple(Of TreeNode, Color, Color))

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ClassTreeViewColumns_Images.m_Columns.Add("File", 325)
        ClassTreeViewColumns_Images.m_Columns.Add("Similarity", 75)
        ClassTreeViewColumns_Images.m_Columns.Add("Size", 75)
        ClassTreeViewColumns_Images.m_Columns.Add("Quality Score", 100)
        ClassTreeViewColumns_Images.m_Columns.Add("Resolution", 100)
        ClassTreeViewColumns_Images.m_Columns.Add("Last Edited", 100)

        ToolStripMenuItem_FileMore.DropDown = ContextMenuStrip_Images
        ClassTreeViewColumns_Images.m_TreeView.ContextMenuStrip = ContextMenuStrip_Images
        ClassTreeViewColumns_Images.m_TreeView.HideSelection = True

        NumericUpDown_Threads.Minimum = 1
        NumericUpDown_Threads.Maximum = 64
        NumericUpDown_Threads.Value = Math.Max(Math.Min(Environment.ProcessorCount, NumericUpDown_Threads.Maximum), NumericUpDown_Threads.Minimum)

        ComboBox_HashingSize.Items.Clear()
        ComboBox_HashingSize.Items.Add(New STRUC_HASHING_SIZE_ITEM(8))
        ComboBox_HashingSize.Items.Add(New STRUC_HASHING_SIZE_ITEM(16))
        ComboBox_HashingSize.Items.Add(New STRUC_HASHING_SIZE_ITEM(32))
        ComboBox_HashingSize.Items.Add(New STRUC_HASHING_SIZE_ITEM(64))
        ComboBox_HashingSize.Items.Add(New STRUC_HASHING_SIZE_ITEM(128))
        ComboBox_HashingSize.Items.Add(New STRUC_HASHING_SIZE_ITEM(256))
        ComboBox_HashingSize.SelectedIndex = 0

        ComboBox_HashingMethod.Items.Clear()
        For i As Integer = 0 To ClassScanner.ENUM_HASHING_METHOD.__MAX - 1
            ComboBox_HashingMethod.Items.Add(New STRUC_HASHING_METHOD_ITEM(CType(i, ClassScanner.ENUM_HASHING_METHOD)))
        Next
        ComboBox_HashingMethod.SelectedIndex = ClassScanner.ENUM_HASHING_METHOD.SKIA
        ComboBox_HashingMethod_SelectedIndexChanged(Nothing, Nothing)

        ComboBox_HashingQuality.Items.Clear()
        ComboBox_HashingQuality.Items.Add("High Quality, Slow")
        ComboBox_HashingQuality.Items.Add("Low Quality, Fast")
        ComboBox_HashingQuality.SelectedIndex = 0

        ToolStripComboBox_ShowDiffPreview.Items.Clear()
        ToolStripComboBox_ShowDiffPreview.Items.Add(New STRUC_DIFF_MARKING_ITEM(0.0F))
        ToolStripComboBox_ShowDiffPreview.Items.Add(New STRUC_DIFF_MARKING_ITEM(0.1F))
        ToolStripComboBox_ShowDiffPreview.Items.Add(New STRUC_DIFF_MARKING_ITEM(0.25F))
        ToolStripComboBox_ShowDiffPreview.Items.Add(New STRUC_DIFF_MARKING_ITEM(0.5F))
        ToolStripComboBox_ShowDiffPreview.Items.Add(New STRUC_DIFF_MARKING_ITEM(0.75F))
        ToolStripComboBox_ShowDiffPreview.Items.Add(New STRUC_DIFF_MARKING_ITEM(1.0F))
        ToolStripComboBox_ShowDiffPreview.SelectedIndex = 0

        ToolStripComboBox_SortBy.Enabled = False
        ToolStripComboBox_SortBy.Items.Clear()
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILENAME_A))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILENAME_Z))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILESIZE_A))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILESIZE_Z))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILEDATE_A))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILEDATE_Z))

        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBSIZE_A))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBSIZE_Z))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDATE_A))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDATE_Z))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDIFF_A))
        ToolStripComboBox_SortBy.Items.Add(New ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE(ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMPDIFF_Z))
        ToolStripComboBox_SortBy.SelectedIndex = 0
        ToolStripComboBox_SortBy.Enabled = True

        ImageMagick.MagickNET.Initialize()
        ImageMagick.OpenCL.IsEnabled = False

        AddHandler ClassTreeViewColumns_Images.m_TreeView.AfterSelect, AddressOf TreeView_AfterNode
        AddHandler ClassTreeViewColumns_Images.m_TreeView.NodeMouseDoubleClick, AddressOf TreeView_NodeMouseDoubleClick

        ToolStripMenuItem_Open.ShortcutKeys = Keys.Control Or Keys.Enter
        ToolStripMenuItem_OpenExplorer.ShortcutKeys = Keys.Control Or Keys.Shift Or Keys.Enter
        ToolStripMenuItem_Remove.ShortcutKeys = Keys.Delete

        g_bInitFinished = True
    End Sub

    Public Sub ResetTreeNodeColor()
        For Each mNodePair As Tuple(Of TreeNode, Color, Color) In g_mPreviousSelectedColoredNodes
            If (mNodePair.Item1 Is Nothing) Then
                Continue For
            End If

            mNodePair.Item1.BackColor = mNodePair.Item2
            mNodePair.Item1.ForeColor = mNodePair.Item3
        Next
        g_mPreviousSelectedColoredNodes.Clear()
    End Sub

    Public Sub ResetTreeNodeColor(mNode As TreeNode)
        For i = g_mPreviousSelectedColoredNodes.Count - 1 To 0 Step -1
            Dim mNodePair = g_mPreviousSelectedColoredNodes(i)

            If (mNodePair.Item1.Name <> mNode.Name) Then
                Continue For
            End If

            mNodePair.Item1.BackColor = mNodePair.Item2
            mNodePair.Item1.ForeColor = mNodePair.Item3

            g_mPreviousSelectedColoredNodes.RemoveAt(i)
        Next
    End Sub

    Public Sub SetPreviewImage(mImageControl As PictureBox, mImage As Image, mMainImageInfo As ClassImageTreeNode, mSecondImageInfo As ClassImageTreeNode, iDifferenceAlpha As Single)
        SetPreviewImage(mImageControl,
                        mImage,
                        If(mMainImageInfo Is Nothing, New ClassScanner.STRUC_IMAGE_INFO(), mMainImageInfo.m_ImageInfo),
                        If(mSecondImageInfo Is Nothing, New ClassScanner.STRUC_IMAGE_INFO(), mSecondImageInfo.m_ImageInfo),
                        iDifferenceAlpha)
    End Sub

    Public Sub SetPreviewImage(mImageControl As PictureBox, mImage As Image, mMainImageInfo As ClassScanner.STRUC_IMAGE_INFO, mSecondImageInfo As ClassScanner.STRUC_IMAGE_INFO, iDifferenceAlpha As Single)
        If (mImageControl.Image IsNot Nothing) Then
            mImageControl.Image.Dispose()

            mImageControl.Image = Nothing
            mImageControl.Tag = Nothing
        End If

        If (mImage Is Nothing) Then
            Return
        End If

        If (Not mMainImageInfo.bIsValid) Then
            Return
        End If

        ' Copy for preview
        Dim mPreviewImage As Image = New Bitmap(mImage)
        If (iDifferenceAlpha > 0.0F AndAlso mSecondImageInfo.bIsValid) Then
            DrawImageDifferenceFromHash(mPreviewImage, mMainImageInfo.iHash, mSecondImageInfo.iHash, iDifferenceAlpha)
        End If

        mImageControl.Image = mPreviewImage
        mImageControl.Tag = mMainImageInfo.sFile
    End Sub

    Public Sub SetTreeNodeColor(sFile As String, mBackColor As Color, mForeColor As Color)
        Dim mFoundNodes = ClassTreeViewColumns_Images.m_TreeView.Nodes.Find(sFile.ToLowerInvariant, True)

        For Each mNode As TreeNode In mFoundNodes
            SetTreeNodeColor(mNode, mBackColor, mForeColor, True)
        Next
    End Sub

    Public Sub SetTreeNodeColor(mNode As TreeNode, mBackColor As Color, mForeColor As Color, bIgnoreSelected As Boolean)
        If (bIgnoreSelected AndAlso mNode.IsSelected) Then
            Return
        End If

        g_mPreviousSelectedColoredNodes.Add(New Tuple(Of TreeNode, Color, Color)(mNode, mNode.BackColor, mNode.ForeColor))
        mNode.BackColor = mBackColor
        mNode.ForeColor = mForeColor
    End Sub

    Private Sub Button_Select_Click(sender As Object, e As EventArgs) Handles Button_Select.Click
        Try
            If (g_ClassScanner Is Nothing OrElse Not g_ClassScanner.m_Scanning) Then
                Dim sDirectory As String
                Dim bIncludeSubDirectories As Boolean = CheckBox_CheckSubDirectorys.Checked
                Dim iMaxImageDiff As Integer = CInt(NumericUpDown_MaxImageDiff.Value)
                Dim iThreads As Integer = CInt(NumericUpDown_Threads.Value)
                Dim iThumbSize As Integer = DirectCast(ComboBox_HashingSize.SelectedItem, STRUC_HASHING_SIZE_ITEM).iSize
                Dim iHashingMethod As ClassScanner.ENUM_HASHING_METHOD = DirectCast(ComboBox_HashingMethod.SelectedItem, STRUC_HASHING_METHOD_ITEM).iMethod
                Dim bHighQualityHashing As Boolean = (ComboBox_HashingQuality.SelectedIndex = 0)
                Dim bUseCaching As Boolean = CheckBox_Caching.Checked
                Dim iMaxFileSize As Long = CLng(NumericUpDown_FileMaxSize.Value) * 1024 * 1024
                Dim mSortBy As ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE = DirectCast(ToolStripComboBox_SortBy.SelectedItem, ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE)

                Using i As New SaveFileDialog
                    i.FileName = "Select folder..."
                    i.OverwritePrompt = False

                    If (i.ShowDialog = DialogResult.OK) Then
                        sDirectory = IO.Path.GetDirectoryName(i.FileName)
                        TextBox_Path.Text = sDirectory
                    Else
                        Return
                    End If
                End Using

                If (iHashingMethod = ClassScanner.ENUM_HASHING_METHOD.SHA256) Then
                    iThumbSize = CInt(Math.Sqrt(256))
                    iMaxImageDiff = 100
                End If

                g_ClassScanner = New ClassScanner(Me, sDirectory, bIncludeSubDirectories, iMaxImageDiff, iThreads, iThumbSize, iHashingMethod, bHighQualityHashing, bUseCaching, iMaxFileSize, mSortBy)
                g_ClassScanner.Start()
            Else
                g_ClassScanner.Abort()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CleanUp()
        RemoveHandler ClassTreeViewColumns_Images.m_TreeView.AfterSelect, AddressOf TreeView_AfterNode
        RemoveHandler ClassTreeViewColumns_Images.m_TreeView.NodeMouseDoubleClick, AddressOf TreeView_NodeMouseDoubleClick

        If (g_mPreviewASelector IsNot Nothing AndAlso g_mPreviewASelector.IsAlive) Then
            g_mPreviewASelector.Abort()
            g_mPreviewASelector.Join()
            g_mPreviewASelector = Nothing
        End If

        If (g_mPreviewBSelector IsNot Nothing AndAlso g_mPreviewBSelector.IsAlive) Then
            g_mPreviewBSelector.Abort()
            g_mPreviewBSelector.Join()
            g_mPreviewBSelector = Nothing
        End If

        For Each mThread In g_mImageQualityThreads
            SyncLock mThread.Key
                mThread.Value.Abort()
            End SyncLock
        Next
        For Each mThread In g_mImageQualityThreads
            mThread.Value.Join()
        Next

        For Each mThread In g_mImageResolutionThreads
            SyncLock mThread.Key
                mThread.Value.Abort()
            End SyncLock
        Next
        For Each mThread In g_mImageResolutionThreads
            mThread.Value.Join()
        Next

        For Each mThread In g_mImageLastEditThreads
            SyncLock mThread.Key
                mThread.Value.Abort()
            End SyncLock
        Next
        For Each mThread In g_mImageLastEditThreads
            mThread.Value.Join()
        Next

        If (g_ClassScanner IsNot Nothing) Then
            g_ClassScanner.Abort()
            g_ClassScanner.Join()
            g_ClassScanner = Nothing
        End If

        If (PictureBox_ImageAPreview.Image IsNot Nothing) Then
            PictureBox_ImageAPreview.Image.Dispose()

            PictureBox_ImageAPreview.Image = Nothing
            PictureBox_ImageAPreview.Tag = Nothing
        End If

        If (PictureBox_ImageBPreview.Image IsNot Nothing) Then
            PictureBox_ImageBPreview.Image.Dispose()

            PictureBox_ImageBPreview.Image = Nothing
            PictureBox_ImageBPreview.Tag = Nothing
        End If

        Dim mHasher As New ClassHasher.ClassVideoGdi
        For Each sFile In mHasher.GetCachedTempFiles()
            Try
                ' Just in case
                If (Not sFile.StartsWith(IO.Path.GetTempPath, StringComparison.InvariantCultureIgnoreCase)) Then
                    Continue For
                End If

                IO.File.Delete(sFile)
            Catch ex As Exception
            End Try
        Next
    End Sub

    Private Sub ComboBox_HashingMethod_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_HashingMethod.SelectedIndexChanged
        Select Case (ComboBox_HashingMethod.SelectedIndex)
            Case ClassScanner.ENUM_HASHING_METHOD.SHA256
                NumericUpDown_MaxImageDiff.Enabled = False
                ComboBox_HashingSize.Enabled = False
                ComboBox_HashingQuality.Enabled = False

            Case Else
                NumericUpDown_MaxImageDiff.Enabled = True
                ComboBox_HashingSize.Enabled = True
                ComboBox_HashingQuality.Enabled = True
        End Select
    End Sub

    Private Sub DrawImageDifferenceFromHash(mImage As Image, iHashA As Byte(), iHashB As Byte(), iAlpha As Single)
        Dim iThumbSizeA As Integer = CInt(Math.Sqrt(iHashA.Length))
        Dim iThumbSizeB As Integer = CInt(Math.Sqrt(iHashB.Length))

        If (iHashA.Length <> iHashB.Length) Then
            Return
        End If

        If ((iThumbSizeA * iThumbSizeA) <> iHashA.Length) Then
            Return
        End If

        If ((iThumbSizeB * iThumbSizeB) <> iHashB.Length) Then
            Return
        End If

        Dim iBlockWidth As Single = CSng(mImage.Width / iThumbSizeA)
        Dim iBlockHeight As Single = CSng(mImage.Height / iThumbSizeA)

        SyncLock ClassHelpers.ClassImage.g_mGdiLock
            Using mG As Graphics = Graphics.FromImage(mImage)
                Using mBrush As New SolidBrush(Color.FromArgb(CInt(iAlpha * 255), 255, 0, 0))
                    For i = 0 To iHashA.Length - 1
                        If (iHashA(i) <> iHashB(i)) Then
                            Dim iRow As Integer = (i \ iThumbSizeA)
                            Dim iCol As Integer = (i Mod iThumbSizeA)

                            Dim iX As Single = (iCol * iBlockWidth)
                            Dim iY As Single = (iRow * iBlockHeight)

                            mG.FillRectangle(mBrush, iX, iY, iBlockWidth, iBlockHeight)
                        End If
                    Next
                End Using
            End Using
        End SyncLock
    End Sub

    Private Sub FormMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        CleanUp()
    End Sub

    Private Sub LinkLabel_CacheClear_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel_CacheClear.LinkClicked
        Dim sFiles = IO.Directory.GetFiles(Application.StartupPath, "*.dat", IO.SearchOption.TopDirectoryOnly)
        Dim iTotalSize As Double = 0.0
        Dim iTotalCacheFiles As Integer = 0

        For i = 0 To sFiles.Length - 1
            If (sFiles(i).StartsWith("hash_cache")) Then
                Continue For
            End If

            If (Not IO.File.Exists(sFiles(i))) Then
                Continue For
            End If

            iTotalSize += New IO.FileInfo(sFiles(i)).Length
            iTotalCacheFiles += 1
        Next

        If (iTotalCacheFiles = 0) Then
            MessageBox.Show("No cache found", "No cache found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If (MessageBox.Show(String.Format("Do you really want to clear all hash caches?\nTotal cache size: {0}",
                                          ClassHelpers.ClassFormating.FormatBytes(iTotalSize)).Replace("\n", Environment.NewLine),
                            "Clear hash cache",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) <> DialogResult.Yes) Then
            Return
        End If

        For i = 0 To sFiles.Length - 1
            If (sFiles(i).StartsWith("hash_cache")) Then
                Continue For
            End If

            If (Not IO.File.Exists(sFiles(i))) Then
                Continue For
            End If

            IO.File.Delete(sFiles(i))
        Next
    End Sub

    Private Sub PictureBox_ImageAPreview_Click(sender As Object, e As EventArgs) Handles PictureBox_ImageAPreview.Click
        Try
            Dim mImages As New List(Of UCFullPreview.STRUC_IMAGE_INFO_ITEM)

            If (PictureBox_ImageAPreview.Tag IsNot Nothing) Then
                Dim sFileA As String = CStr(PictureBox_ImageAPreview.Tag)
                mImages.Add(New UCFullPreview.STRUC_IMAGE_INFO_ITEM(sFileA, PictureBox_ImageAPreview.Image))
            End If

            If (PictureBox_ImageBPreview.Tag IsNot Nothing) Then
                Dim sFileB As String = CStr(PictureBox_ImageBPreview.Tag)
                mImages.Add(New UCFullPreview.STRUC_IMAGE_INFO_ITEM(sFileB, PictureBox_ImageBPreview.Image))
            End If

            If (mImages.Count < 1) Then
                Return
            End If

            Dim mPreview As New UCFullPreview(mImages.ToArray)
            mPreview.Parent = Me
            mPreview.Dock = DockStyle.Fill
            mPreview.BringToFront()
            mPreview.Show()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PictureBox_ImageBPreview_Click(sender As Object, e As EventArgs) Handles PictureBox_ImageBPreview.Click
        Try
            Dim mImages As New List(Of UCFullPreview.STRUC_IMAGE_INFO_ITEM)

            If (PictureBox_ImageBPreview.Tag IsNot Nothing) Then
                Dim sFileB As String = CStr(PictureBox_ImageBPreview.Tag)
                mImages.Add(New UCFullPreview.STRUC_IMAGE_INFO_ITEM(sFileB, PictureBox_ImageBPreview.Image))
            End If

            If (PictureBox_ImageAPreview.Tag IsNot Nothing) Then
                Dim sFileA As String = CStr(PictureBox_ImageAPreview.Tag)
                mImages.Add(New UCFullPreview.STRUC_IMAGE_INFO_ITEM(sFileA, PictureBox_ImageAPreview.Image))
            End If

            If (mImages.Count < 1) Then
                Return
            End If

            Dim mPreview As New UCFullPreview(mImages.ToArray)
            mPreview.Parent = Me
            mPreview.Dock = DockStyle.Fill
            mPreview.BringToFront()
            mPreview.Show()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RemoveNodeFile()
        Try
            Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

            If (mTreeView.SelectedNode Is Nothing) Then
                Return
            End If

            Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
            If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
                Return
            End If

            If (MessageBox.Show(String.Format("Do you want to delete {0}?", mImageTreeNode.m_ImageInfo.sFile), "Delete files", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Dim mDuplicateNodes = mTreeView.Nodes.Find(mImageTreeNode.m_ImageInfo.sFile.ToLowerInvariant, True)
            If (mDuplicateNodes.Length > 1) Then
                If (MessageBox.Show(String.Format("File {0} has {1} more entries. Do you want to continue?", mImageTreeNode.m_ImageInfo.sFile, mDuplicateNodes.Length - 1), "Delete files", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                    Return
                End If
            End If

            My.Computer.FileSystem.DeleteFile(mImageTreeNode.m_ImageInfo.sFile, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin)

            'Remove all nodes using this file
            For i = 0 To mDuplicateNodes.Length - 1
                Dim mNode = mDuplicateNodes(i)

                ResetTreeNodeColor(mNode)
                mNode.BackColor = Color.FromKnownColor(KnownColor.PaleVioletRed)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RunImageLastEdit(mImageNode As ClassImageTreeNode, bForceCalculation As Boolean)
        Dim sFile As String = mImageNode.m_ImageInfo.sFile
        Dim mSafeRegionLock As New Object

        Dim CONST_COLUMN_NUMB As Integer = 5

        If (Not bForceCalculation) Then
            Dim sColumnText As String() = CType(mImageNode.Tag, String())

            If (Not String.IsNullOrEmpty(sColumnText(CONST_COLUMN_NUMB))) Then
                Return
            End If
        End If

        Dim mThread As New Threading.Thread(
            Sub()
                Try
                    Me.BeginInvoke(Sub()
                                       Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                       sColumnText(CONST_COLUMN_NUMB) = "Calculating..."

                                       mImageNode.Tag = sColumnText

                                       If (mImageNode.TreeView IsNot Nothing) Then
                                           mImageNode.TreeView.Invalidate()
                                       End If
                                   End Sub)

                    Dim sLastEdit As String = mImageNode.m_ImageInfo.mFileEditedDate.ToShortDateString & " " & mImageNode.m_ImageInfo.mFileEditedDate.ToShortTimeString

                    Me.BeginInvoke(Sub()
                                       Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                       sColumnText(CONST_COLUMN_NUMB) = sLastEdit

                                       mImageNode.Tag = sColumnText

                                       If (mImageNode.TreeView IsNot Nothing) Then
                                           mImageNode.TreeView.Invalidate()
                                       End If
                                   End Sub)
                Catch ex As Threading.ThreadAbortException
                    Throw
                Catch ex As Exception
                End Try
            End Sub)
        mThread.IsBackground = True
        mThread.Start()

        ' Cleanup
        For i = g_mImageLastEditThreads.Count - 1 To 0 Step -1
            If (g_mImageLastEditThreads(i).Value.IsAlive) Then
                Continue For
            End If

            g_mImageLastEditThreads.RemoveAt(i)
        Next

        ' Add to list
        g_mImageLastEditThreads.Add(New KeyValuePair(Of Object, Threading.Thread)(mSafeRegionLock, mThread))
    End Sub

    Private Sub RunImagePreview(mSelectedNode As TreeNode)
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView
        Dim mFileNode = DirectCast(mSelectedNode, ClassImageTreeNode)
        Dim mParentFileNode = DirectCast(mFileNode.Parent, ClassImageTreeNode)

        Dim iDifferenceAlpha As Single = DirectCast(ToolStripComboBox_ShowDiffPreview.SelectedItem, STRUC_DIFF_MARKING_ITEM).iAlpha

        ResetTreeNodeColor()

        If (mFileNode Is Nothing) Then
            Return
        End If

        SetTreeNodeColor(mFileNode, Color.FromKnownColor(KnownColor.Highlight), Color.FromKnownColor(KnownColor.HighlightText), False)

        ' Show preview
        If (mFileNode IsNot Nothing) Then
            SetTreeNodeColor(mFileNode.m_ImageInfo.sFile, Color.FromKnownColor(KnownColor.PaleGreen), Color.FromKnownColor(KnownColor.Black))
        End If

        If (mParentFileNode IsNot Nothing) Then
            SetTreeNodeColor(mParentFileNode, Color.FromKnownColor(KnownColor.Yellow), Color.FromKnownColor(KnownColor.Black), True)
        End If

        SyncLock g_mPreviewSelectorUpdateLock
            If (mFileNode IsNot Nothing) Then
                g_mPreviewASelectorFile = mFileNode.m_ImageInfo.sFile
            Else
                g_mPreviewASelectorFile = Nothing
            End If

            If (g_mPreviewASelector Is Nothing OrElse Not g_mPreviewASelector.IsAlive) Then
                g_mPreviewASelector = New Threading.Thread(
                    Sub()
                        Try
                            While True
                                Dim sImageFileA = g_mPreviewASelectorFile

                                Me.BeginInvoke(Sub() GroupBox_ImageSelected.Text = "Selected Image (Loading image...)")

                                If (sImageFileA IsNot Nothing AndAlso IO.File.Exists(sImageFileA)) Then
                                    Dim mImageA As Image = Nothing

                                    Dim mHashersList As New List(Of ClassHasher.IImageHasher)
                                    mHashersList.Add(New ClassHasher.ClassVideoGdi) ' Do first. Simple format type checking, fastest.
                                    mHashersList.Add(New ClassHasher.ClassSkia)
                                    mHashersList.Add(New ClassHasher.ClassMagick)
                                    mHashersList.Add(New ClassHasher.ClassGdi)

                                    For Each mHasher In mHashersList
                                        If (mHasher.TryGetImage(sImageFileA, mImageA)) Then
                                            Exit For
                                        End If
                                    Next

                                    Me.BeginInvoke(Sub() SetPreviewImage(PictureBox_ImageAPreview, mImageA, mFileNode, mParentFileNode, iDifferenceAlpha))
                                Else
                                    Me.BeginInvoke(Sub() SetPreviewImage(PictureBox_ImageAPreview, Nothing, New ClassScanner.STRUC_IMAGE_INFO(), New ClassScanner.STRUC_IMAGE_INFO(), 0.0F))
                                End If

                                Me.BeginInvoke(Sub() GroupBox_ImageSelected.Text = "Selected Image")

                                SyncLock g_mPreviewSelectorUpdateLock
                                    If (g_mPreviewASelectorUpdate) Then
                                        g_mPreviewASelectorUpdate = False

                                        Continue While
                                    End If
                                End SyncLock

                                Exit While
                            End While
                        Catch ex As Threading.ThreadAbortException
                            Throw
                        Catch ex As Exception
                            Me.BeginInvoke(Sub() GroupBox_ImageSelected.Text = "Selected Image (Failed)")
                        End Try
                    End Sub)
                g_mPreviewASelector.IsBackground = True
                g_mPreviewASelector.Start()
            Else
                g_mPreviewASelectorUpdate = True
            End If
        End SyncLock

        SyncLock g_mPreviewSelectorUpdateLock
            If (mParentFileNode IsNot Nothing) Then
                g_mPreviewBSelectorFile = mParentFileNode.m_ImageInfo.sFile
            Else
                g_mPreviewBSelectorFile = Nothing
            End If

            If (g_mPreviewBSelector Is Nothing OrElse Not g_mPreviewBSelector.IsAlive) Then
                g_mPreviewBSelector = New Threading.Thread(
                    Sub()
                        Try
                            While True
                                Dim sImageFileB = g_mPreviewBSelectorFile

                                Me.BeginInvoke(Sub() GroupBox_ImageParent.Text = "Parent Image (Loading image...)")

                                If (sImageFileB IsNot Nothing AndAlso IO.File.Exists(sImageFileB)) Then
                                    Dim mImageB As Image = Nothing

                                    Dim mHashersList As New List(Of ClassHasher.IImageHasher)
                                    mHashersList.Add(New ClassHasher.ClassVideoGdi) ' Do first. Simple format type checking, fastest.
                                    mHashersList.Add(New ClassHasher.ClassSkia)
                                    mHashersList.Add(New ClassHasher.ClassMagick)
                                    mHashersList.Add(New ClassHasher.ClassGdi)

                                    For Each mHasher In mHashersList
                                        If (mHasher.TryGetImage(sImageFileB, mImageB)) Then
                                            Exit For
                                        End If
                                    Next

                                    Me.BeginInvoke(Sub() SetPreviewImage(PictureBox_ImageBPreview, mImageB, mParentFileNode, mFileNode, iDifferenceAlpha))
                                Else
                                    Me.BeginInvoke(Sub() SetPreviewImage(PictureBox_ImageBPreview, Nothing, New ClassScanner.STRUC_IMAGE_INFO(), New ClassScanner.STRUC_IMAGE_INFO(), 0.0F))
                                End If

                                Me.BeginInvoke(Sub() GroupBox_ImageParent.Text = "Parent Image")

                                SyncLock g_mPreviewSelectorUpdateLock
                                    If (g_mPreviewBSelectorUpdate) Then
                                        g_mPreviewBSelectorUpdate = False

                                        Continue While
                                    End If
                                End SyncLock

                                Exit While
                            End While
                        Catch ex As Threading.ThreadAbortException
                            Throw
                        Catch ex As Exception
                            Me.BeginInvoke(Sub() GroupBox_ImageParent.Text = "Parent Image (Failed)")
                        End Try
                    End Sub)
                g_mPreviewBSelector.IsBackground = True
                g_mPreviewBSelector.Start()
            Else
                g_mPreviewBSelectorUpdate = True
            End If
        End SyncLock
    End Sub

    Private Sub RunImageQuality(mImageNode As ClassImageTreeNode, bForceCalculation As Boolean)
        Dim sFile As String = mImageNode.m_ImageInfo.sFile
        Dim mSafeRegionLock As New Object

        Dim CONST_COLUMN_NUMB As Integer = 3

        If (Not bForceCalculation) Then
            Dim sColumnText As String() = CType(mImageNode.Tag, String())

            If (Not String.IsNullOrEmpty(sColumnText(CONST_COLUMN_NUMB))) Then
                Return
            End If
        End If

        Dim mThread As New Threading.Thread(
            Sub()
                Try
                    Me.BeginInvoke(Sub()
                                       Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                       sColumnText(CONST_COLUMN_NUMB) = "Calculating..."

                                       mImageNode.Tag = sColumnText

                                       If (mImageNode.TreeView IsNot Nothing) Then
                                           mImageNode.TreeView.Invalidate()
                                       End If
                                   End Sub)

                    Dim mHasersList As New List(Of ClassHasher.IImageHasher)
                    mHasersList.Add(New ClassHasher.ClassVideoGdi) ' Do first. Simple format type checking, fastest.
                    mHasersList.Add(New ClassHasher.ClassSkia)
                    mHasersList.Add(New ClassHasher.ClassMagick)
                    mHasersList.Add(New ClassHasher.ClassGdi)

                    Dim mImage As Image = Nothing
                    Try
                        For Each mHasher In mHasersList
                            SyncLock mSafeRegionLock
                                If (mHasher.TryGetImage(mImageNode.m_ImageInfo.sFile, mImage)) Then
                                    Exit For
                                End If
                            End SyncLock
                        Next

                        If (mImage Is Nothing) Then
                            Return
                        End If

                        Dim iImageScore As Double = ClassHelpers.ClassImage.CalculateImageQualityScore(New Bitmap(mImage))

                        Me.BeginInvoke(Sub()
                                           Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                           sColumnText(CONST_COLUMN_NUMB) = CStr(CInt(iImageScore * 10000))

                                           mImageNode.Tag = sColumnText

                                           If (mImageNode.TreeView IsNot Nothing) Then
                                               mImageNode.TreeView.Invalidate()
                                           End If
                                       End Sub)
                    Finally
                        If (mImage IsNot Nothing) Then
                            mImage.Dispose()
                            mImage = Nothing
                        End If
                    End Try
                Catch ex As Threading.ThreadAbortException
                    Throw
                Catch ex As Exception
                End Try
            End Sub)
        mThread.IsBackground = True
        mThread.Start()

        ' Cleanup
        For i = g_mImageQualityThreads.Count - 1 To 0 Step -1
            If (g_mImageQualityThreads(i).Value.IsAlive) Then
                Continue For
            End If

            g_mImageQualityThreads.RemoveAt(i)
        Next

        ' Add to list
        g_mImageQualityThreads.Add(New KeyValuePair(Of Object, Threading.Thread)(mSafeRegionLock, mThread))
    End Sub

    Private Sub RunImageResolution(mImageNode As ClassImageTreeNode, bForceCalculation As Boolean)
        Dim sFile As String = mImageNode.m_ImageInfo.sFile
        Dim mSafeRegionLock As New Object

        Dim CONST_COLUMN_NUMB As Integer = 4

        If (Not bForceCalculation) Then
            Dim sColumnText As String() = CType(mImageNode.Tag, String())

            If (Not String.IsNullOrEmpty(sColumnText(CONST_COLUMN_NUMB))) Then
                Return
            End If
        End If

        Dim mThread As New Threading.Thread(
            Sub()
                Try
                    Me.BeginInvoke(Sub()
                                       Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                       sColumnText(CONST_COLUMN_NUMB) = "Calculating..."

                                       mImageNode.Tag = sColumnText

                                       If (mImageNode.TreeView IsNot Nothing) Then
                                           mImageNode.TreeView.Invalidate()
                                       End If
                                   End Sub)

                    Dim mHasersList As New List(Of ClassHasher.IImageHasher)
                    mHasersList.Add(New ClassHasher.ClassVideoGdi) ' Do first. Simple format type checking, fastest.
                    mHasersList.Add(New ClassHasher.ClassSkia)
                    mHasersList.Add(New ClassHasher.ClassMagick)
                    mHasersList.Add(New ClassHasher.ClassGdi)

                    Dim mImage As Image = Nothing
                    Try
                        For Each mHasher In mHasersList
                            SyncLock mSafeRegionLock
                                If (mHasher.TryGetImage(mImageNode.m_ImageInfo.sFile, mImage)) Then
                                    Exit For
                                End If
                            End SyncLock
                        Next

                        If (mImage Is Nothing) Then
                            Return
                        End If

                        Dim iWidth As Integer = mImage.Width
                        Dim iHeight As Integer = mImage.Height

                        Dim sResolution As String = String.Format("{0}x{1}", iWidth, iHeight)

                        Me.BeginInvoke(Sub()
                                           Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                           sColumnText(CONST_COLUMN_NUMB) = sResolution

                                           mImageNode.Tag = sColumnText

                                           If (mImageNode.TreeView IsNot Nothing) Then
                                               mImageNode.TreeView.Invalidate()
                                           End If
                                       End Sub)
                    Finally
                        If (mImage IsNot Nothing) Then
                            mImage.Dispose()
                            mImage = Nothing
                        End If
                    End Try
                Catch ex As Threading.ThreadAbortException
                    Throw
                Catch ex As Exception
                End Try
            End Sub)
        mThread.IsBackground = True
        mThread.Start()

        ' Cleanup
        For i = g_mImageResolutionThreads.Count - 1 To 0 Step -1
            If (g_mImageResolutionThreads(i).Value.IsAlive) Then
                Continue For
            End If

            g_mImageResolutionThreads.RemoveAt(i)
        Next

        ' Add to list
        g_mImageResolutionThreads.Add(New KeyValuePair(Of Object, Threading.Thread)(mSafeRegionLock, mThread))
    End Sub

    Private Sub SelectedOnlyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectedOnlyToolStripMenuItem.Click
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

        If (mTreeView.SelectedNode Is Nothing) Then
            Return
        End If

        Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
        If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
            Return
        End If

        RunImageQuality(mImageTreeNode, True)
    End Sub

    Private Sub SelectedParentNodesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectedParentNodesToolStripMenuItem.Click
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

        If (mTreeView.SelectedNode Is Nothing) Then
            Return
        End If

        Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
        If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
            Return
        End If

        Dim mRootNode = ClassHelpers.ClassTreeNodes.GetRootNode(mImageTreeNode)
        If (mRootNode Is Nothing) Then
            Return
        End If

        Dim mNodeList As New List(Of TreeNode)
        ClassHelpers.ClassTreeNodes.GetNodeChildren(mRootNode, mNodeList)
        For Each mNode As ClassImageTreeNode In mNodeList
            RunImageQuality(mNode, True)
        Next
    End Sub

    Private Sub ToolStripComboBox_ShowDiffPreview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ToolStripComboBox_ShowDiffPreview.SelectedIndexChanged
        Try
            Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

            If (mTreeView.SelectedNode Is Nothing) Then
                Return
            End If

            RunImagePreview(mTreeView.SelectedNode)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripComboBox_SortBy_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ToolStripComboBox_SortBy.SelectedIndexChanged
        If (Not ToolStripComboBox_SortBy.Enabled) Then
            Return
        End If

        If (TypeOf ToolStripComboBox_SortBy.SelectedItem IsNot ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE) Then
            Return
        End If

        Dim mSortBy = DirectCast(ToolStripComboBox_SortBy.SelectedItem, ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE)

        Try
            ClassTreeViewColumns_Images.Visible = False
            ClassHelpers.ClassTreeNodes.SortNodeCollection(ClassTreeViewColumns_Images.m_TreeView.Nodes, mSortBy, True)
        Finally
            ClassTreeViewColumns_Images.Visible = True
        End Try
    End Sub

    Private Sub ToolStripMenuItem_CalcResNodeAll_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_CalcResNodeAll.Click
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

        If (mTreeView.SelectedNode Is Nothing) Then
            Return
        End If

        Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
        If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
            Return
        End If

        Dim mRootNode = ClassHelpers.ClassTreeNodes.GetRootNode(mImageTreeNode)
        If (mRootNode Is Nothing) Then
            Return
        End If

        Dim mNodeList As New List(Of TreeNode)
        ClassHelpers.ClassTreeNodes.GetNodeChildren(mRootNode, mNodeList)
        For Each mNode As ClassImageTreeNode In mNodeList
            RunImageResolution(mNode, True)
        Next
    End Sub

    Private Sub ToolStripMenuItem_CalcResNodeOnly_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_CalcResNodeOnly.Click
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

        If (mTreeView.SelectedNode Is Nothing) Then
            Return
        End If

        Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
        If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
            Return
        End If

        RunImageResolution(mImageTreeNode, True)
    End Sub

    Private Sub ToolStripMenuItem_CalcTimeNodeAll_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_CalcTimeNodeAll.Click
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

        If (mTreeView.SelectedNode Is Nothing) Then
            Return
        End If

        Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
        If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
            Return
        End If

        Dim mRootNode = ClassHelpers.ClassTreeNodes.GetRootNode(mImageTreeNode)
        If (mRootNode Is Nothing) Then
            Return
        End If

        Dim mNodeList As New List(Of TreeNode)
        ClassHelpers.ClassTreeNodes.GetNodeChildren(mRootNode, mNodeList)
        For Each mNode As ClassImageTreeNode In mNodeList
            RunImageLastEdit(mNode, True)
        Next
    End Sub

    Private Sub ToolStripMenuItem_CalcTimeNodeOnly_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_CalcTimeNodeOnly.Click
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

        If (mTreeView.SelectedNode Is Nothing) Then
            Return
        End If

        Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
        If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
            Return
        End If

        RunImageLastEdit(mImageTreeNode, True)
    End Sub

    Private Sub ToolStripMenuItem_FileDelete_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_FileDelete.Click
        RemoveNodeFile()
    End Sub

    Private Sub ToolStripMenuItem_FileNext_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_FileNext.Click
        ClassTreeViewColumns_Images.m_TreeView.Focus()

        SendKeys.Send("{DOWN}")
    End Sub

    Private Sub ToolStripMenuItem_FilePrevious_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_FilePrevious.Click
        ClassTreeViewColumns_Images.m_TreeView.Focus()

        SendKeys.Send("{UP}")
    End Sub

    Private Sub ToolStripMenuItem_Open_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_Open.Click
        Try
            Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

            If (mTreeView.SelectedNode Is Nothing) Then
                Return
            End If

            Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
            If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
                Return
            End If

            Process.Start(mImageTreeNode.m_ImageInfo.sFile)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripMenuItem_OpenExplorer_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_OpenExplorer.Click
        Try
            Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

            If (mTreeView.SelectedNode Is Nothing) Then
                Return
            End If

            Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
            If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
                Return
            End If

            Process.Start("explorer.exe", String.Format("/select,""{0}""", mImageTreeNode.m_ImageInfo.sFile))
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripMenuItem_Remove_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_Remove.Click
        RemoveNodeFile()
    End Sub

    Private Sub TreeView_AfterNode(sender As Object, e As TreeViewEventArgs)
        Try
            RunImagePreview(e.Node)

            If (ToolStripMenuItem_CalcQualitySelected.Checked) Then
                If (e.Node IsNot Nothing) Then
                    Dim mImageTreeNode = DirectCast(e.Node, ClassImageTreeNode)
                    If (IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
                        RunImageQuality(mImageTreeNode, False)
                    End If
                End If
            End If

            If (ToolStripMenuItem_CalcResSelected.Checked) Then
                If (e.Node IsNot Nothing) Then
                    Dim mImageTreeNode = DirectCast(e.Node, ClassImageTreeNode)
                    If (IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
                        RunImageResolution(mImageTreeNode, False)
                    End If
                End If
            End If

            If (ToolStripMenuItem_CalcTimeSelected.Checked) Then
                If (e.Node IsNot Nothing) Then
                    Dim mImageTreeNode = DirectCast(e.Node, ClassImageTreeNode)
                    If (IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
                        RunImageLastEdit(mImageTreeNode, False)
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TreeView_NodeMouseDoubleClick(sender As Object, e As TreeNodeMouseClickEventArgs)
        Try
            If (e.Node Is Nothing) Then
                Return
            End If

            Dim mImageTreeNode = DirectCast(e.Node, ClassImageTreeNode)
            If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
                Return
            End If

            Process.Start(mImageTreeNode.m_ImageInfo.sFile)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
