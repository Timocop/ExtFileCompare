Imports System.Text.RegularExpressions

Public Class FormMain
    Public Const HASH_CACHE_VERSION As Integer = 1

    Private g_ClassScanner As ClassScanner

    Private g_mImageQualityThreads As New List(Of KeyValuePair(Of Object, Threading.Thread))

    Private g_bIgnoreSelection As Boolean = False
    Private Shared g_mImageSyncLock As New Object

    Private g_bInitFinished As Boolean = False

    Enum ENUM_HASHING_METHOD
        GDI
        MAGICK
        SKIA

        SHA256
        VIDEO_GDI

        __MAX
    End Enum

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

    Structure STRUC_IMAGE_INFO
        Dim sFile As String
        Dim iDifference As Double
        Dim iFileSize As Double

        Dim iHash As Byte()

        Dim bIsValid As Boolean

        Sub New(_File As String, _Difference As Double, _FileSize As Double, _Hash As Byte())
            sFile = _File
            iDifference = _Difference
            iFileSize = _FileSize

            iHash = _Hash

            bIsValid = True
        End Sub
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

    Structure STRUC_HASHING_METHOD_ITEM
        Dim iMethod As ENUM_HASHING_METHOD

        Sub New(_Method As ENUM_HASHING_METHOD)
            iMethod = _Method
        End Sub

        Public Overrides Function ToString() As String
            Select Case (iMethod)
                Case ENUM_HASHING_METHOD.GDI
                    Return "Image GDI"

                Case ENUM_HASHING_METHOD.MAGICK
                    Return "Image Magick"

                Case ENUM_HASHING_METHOD.SKIA
                    Return "Image Skia"

                Case ENUM_HASHING_METHOD.SHA256
                    Return "File SHA256"

                Case ENUM_HASHING_METHOD.VIDEO_GDI
                    Return "Video FFmpeg (GDI)"
            End Select

            Return "Unknown"
        End Function
    End Structure

    Class ClassImageTreeNode
        Inherits TreeNode

        Property m_ImageInfo As STRUC_IMAGE_INFO
    End Class

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ClassTreeViewColumns_Images.m_Columns.Add("File", 250)
        ClassTreeViewColumns_Images.m_Columns.Add("Similarity", 75)
        ClassTreeViewColumns_Images.m_Columns.Add("Size", 75)
        ClassTreeViewColumns_Images.m_Columns.Add("Quality Score", 100)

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
        For i As Integer = 0 To ENUM_HASHING_METHOD.__MAX - 1
            ComboBox_HashingMethod.Items.Add(New STRUC_HASHING_METHOD_ITEM(CType(i, ENUM_HASHING_METHOD)))
        Next
        ComboBox_HashingMethod.SelectedIndex = ENUM_HASHING_METHOD.SKIA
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

        ImageMagick.MagickNET.Initialize()
        ImageMagick.OpenCL.IsEnabled = False

        AddHandler ClassTreeViewColumns_Images.m_TreeView.AfterSelect, AddressOf TreeView_AfterNode
        AddHandler ClassTreeViewColumns_Images.m_TreeView.NodeMouseDoubleClick, AddressOf TreeView_NodeMouseDoubleClick

        g_bInitFinished = True
    End Sub

    Private Sub ComboBox_HashingMethod_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_HashingMethod.SelectedIndexChanged
        Select Case (ComboBox_HashingMethod.SelectedIndex)
            Case ENUM_HASHING_METHOD.SHA256
                NumericUpDown_MaxImageDiff.Enabled = False
                ComboBox_HashingSize.Enabled = False
                ComboBox_HashingQuality.Enabled = False

            Case Else
                NumericUpDown_MaxImageDiff.Enabled = True
                ComboBox_HashingSize.Enabled = True
                ComboBox_HashingQuality.Enabled = True
        End Select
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

    Private Sub TreeView_AfterNode(sender As Object, e As TreeViewEventArgs)
        Try
            ShowPreviewFromNode(e.Node)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ShowPreviewFromNode(mSelectedNode As TreeNode)
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView
        Dim mFileNode = DirectCast(mSelectedNode, ClassImageTreeNode)
        Dim mParentFileNode = DirectCast(mFileNode.Parent, ClassImageTreeNode)

        Dim iDifferenceAlpha As Single = DirectCast(ToolStripComboBox_ShowDiffPreview.SelectedItem, STRUC_DIFF_MARKING_ITEM).iAlpha

        ResetTreeNodeColor()

        If (mFileNode Is Nothing) Then
            Return
        End If

        SetTreeNodeColor(mFileNode, Color.FromKnownColor(KnownColor.Highlight), Color.FromKnownColor(KnownColor.HighlightText), False)

        Dim mHasersList As New List(Of ClassScanner.IImageHasher)
        mHasersList.Add(New ClassScanner.ClassHasherVideoGdi) ' Do first. Simple format type checking, fastest.
        mHasersList.Add(New ClassScanner.ClassHasherGdi)
        mHasersList.Add(New ClassScanner.ClassHasherSkia)
        mHasersList.Add(New ClassScanner.ClassHasherMagick)

        ' Show preview 
        If (mFileNode IsNot Nothing) Then
            SetTreeNodeColor(mFileNode.m_ImageInfo.sFile, Color.FromKnownColor(KnownColor.PaleGreen), Color.FromKnownColor(KnownColor.Black))

            If (IO.File.Exists(mFileNode.m_ImageInfo.sFile)) Then
                Dim mImageA As Image = Nothing

                Try
                    For Each mHasher In mHasersList
                        Try
                            If (mHasher.IsSupported(mFileNode.m_ImageInfo.sFile)) Then
                                mImageA = mHasher.GetImage(mFileNode.m_ImageInfo.sFile)

                                If (mImageA IsNot Nothing) Then
                                    Exit For
                                End If
                            End If
                        Catch ex As Exception
                        End Try
                    Next

                    SetPreviewImage(PictureBox_ImageAPreview, mImageA, mFileNode, mParentFileNode, iDifferenceAlpha)
                Finally
                    If (mImageA IsNot Nothing) Then
                        mImageA.Dispose()
                        mImageA = Nothing
                    End If
                End Try

            Else
                SetPreviewImage(PictureBox_ImageAPreview, Nothing, New STRUC_IMAGE_INFO(), New STRUC_IMAGE_INFO(), 0.0F)
            End If
        Else
            SetPreviewImage(PictureBox_ImageAPreview, Nothing, New STRUC_IMAGE_INFO(), New STRUC_IMAGE_INFO(), 0.0F)
        End If

        If (mParentFileNode IsNot Nothing) Then
            SetTreeNodeColor(mParentFileNode, Color.FromKnownColor(KnownColor.Yellow), Color.FromKnownColor(KnownColor.Black), True)

            If (IO.File.Exists(mParentFileNode.m_ImageInfo.sFile)) Then
                Dim mImageB As Image = Nothing

                Try
                    For Each mHasher In mHasersList
                        Try
                            If (mHasher.IsSupported(mParentFileNode.m_ImageInfo.sFile)) Then
                                mImageB = mHasher.GetImage(mParentFileNode.m_ImageInfo.sFile)

                                If (mImageB IsNot Nothing) Then
                                    Exit For
                                End If
                            End If
                        Catch ex As Exception
                        End Try
                    Next

                    SetPreviewImage(PictureBox_ImageBPreview, mImageB, mParentFileNode, mFileNode, iDifferenceAlpha)
                Finally
                    If (mImageB IsNot Nothing) Then
                        mImageB.Dispose()
                        mImageB = Nothing
                    End If
                End Try
            Else
                SetPreviewImage(PictureBox_ImageBPreview, Nothing, New STRUC_IMAGE_INFO(), New STRUC_IMAGE_INFO(), 0.0F)
            End If
        Else
            SetPreviewImage(PictureBox_ImageBPreview, Nothing, New STRUC_IMAGE_INFO(), New STRUC_IMAGE_INFO(), 0.0F)
        End If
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

    Private Sub Button_Select_Click(sender As Object, e As EventArgs) Handles Button_Select.Click
        Try
            If (g_ClassScanner Is Nothing OrElse Not g_ClassScanner.m_Scanning) Then
                Dim sDirectory As String
                Dim bIncludeSubDirectories As Boolean = CheckBox_CheckSubDirectorys.Checked
                Dim iMaxImageDiff As Integer = CInt(NumericUpDown_MaxImageDiff.Value)
                Dim iThreads As Integer = CInt(NumericUpDown_Threads.Value)
                Dim iThumbSize As Integer = DirectCast(ComboBox_HashingSize.SelectedItem, STRUC_HASHING_SIZE_ITEM).iSize
                Dim iHashingMethod As ENUM_HASHING_METHOD = DirectCast(ComboBox_HashingMethod.SelectedItem, STRUC_HASHING_METHOD_ITEM).iMethod
                Dim bHighQualityHashing As Boolean = (ComboBox_HashingQuality.SelectedIndex = 0)
                Dim bUseCaching As Boolean = CheckBox_Caching.Checked
                Dim iMaxFileSize As Long = CLng(NumericUpDown_FileMaxSize.Value) * 1024 * 1024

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

                If (iHashingMethod = ENUM_HASHING_METHOD.SHA256) Then
                    iThumbSize = CInt(Math.Sqrt(256))
                    iMaxImageDiff = 100
                End If

                g_ClassScanner = New ClassScanner(Me, sDirectory, bIncludeSubDirectories, iMaxImageDiff, iThreads, iThumbSize, iHashingMethod, bHighQualityHashing, bUseCaching, iMaxFileSize)
                g_ClassScanner.Start()
            Else
                g_ClassScanner.Abort()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

            Dim mPreview As New UCFullPreview(mImages.ToArray)
            mPreview.Parent = Me
            mPreview.Dock = DockStyle.Fill
            mPreview.BringToFront()
            mPreview.Show()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

    Private Sub SelectedOnlyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectedOnlyToolStripMenuItem.Click
        Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

        If (mTreeView.SelectedNode Is Nothing) Then
            Return
        End If

        Dim mImageTreeNode = DirectCast(mTreeView.SelectedNode, ClassImageTreeNode)
        If (Not IO.File.Exists(mImageTreeNode.m_ImageInfo.sFile)) Then
            Return
        End If

        RunImageQuality(mImageTreeNode)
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
            RunImageQuality(mNode)
        Next
    End Sub

    Private Sub RunImageQuality(mImageNode As ClassImageTreeNode)
        Dim sFile As String = mImageNode.m_ImageInfo.sFile
        Dim mSafeRegionLock As New Object

        Dim mThread As New Threading.Thread(
            Sub()
                Try
                    Me.BeginInvoke(Sub()
                                       Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                       sColumnText(3) = "Calculating..."

                                       mImageNode.Tag = sColumnText

                                       If (mImageNode.TreeView IsNot Nothing) Then
                                           mImageNode.TreeView.Invalidate()
                                       End If
                                   End Sub)

                    Dim mHasersList As New List(Of ClassScanner.IImageHasher)
                    mHasersList.Add(New ClassScanner.ClassHasherVideoGdi) ' Do first. Simple format type checking, fastest.
                    mHasersList.Add(New ClassScanner.ClassHasherGdi)
                    mHasersList.Add(New ClassScanner.ClassHasherSkia)
                    mHasersList.Add(New ClassScanner.ClassHasherMagick)

                    Dim mImage As Image = Nothing
                    Try
                        For Each mHasher In mHasersList
                            Try
                                SyncLock mSafeRegionLock
                                    If (mHasher.IsSupported(mImageNode.m_ImageInfo.sFile)) Then
                                        mImage = mHasher.GetImage(mImageNode.m_ImageInfo.sFile)

                                        If (mImage IsNot Nothing) Then
                                            Exit For
                                        End If
                                    End If
                                End SyncLock
                            Catch ex As Exception
                            End Try
                        Next

                        If (mImage Is Nothing) Then
                            Return
                        End If

                        Dim iImageScore As Double = ClassHelpers.ClassImage.CalculateImageQualityScore(New Bitmap(mImage))

                        Me.BeginInvoke(Sub()
                                           Dim sColumnText As String() = CType(mImageNode.Tag, String())

                                           sColumnText(3) = CStr(CInt(iImageScore))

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

                    SyncLock mSafeRegionLock

                    End SyncLock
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

    Private Sub ToolStripComboBox_ShowDiffPreview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ToolStripComboBox_ShowDiffPreview.SelectedIndexChanged
        Try
            Dim mTreeView = ClassTreeViewColumns_Images.m_TreeView

            If (mTreeView.SelectedNode Is Nothing) Then
                Return
            End If

            ShowPreviewFromNode(mTreeView.SelectedNode)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub SetPreviewImage(mImageControl As PictureBox, mImage As Image, mMainImageInfo As ClassImageTreeNode, mSecondImageInfo As ClassImageTreeNode, iDifferenceAlpha As Single)
        SetPreviewImage(mImageControl,
                        mImage,
                        If(mMainImageInfo Is Nothing, New STRUC_IMAGE_INFO(), mMainImageInfo.m_ImageInfo),
                        If(mSecondImageInfo Is Nothing, New STRUC_IMAGE_INFO(), mSecondImageInfo.m_ImageInfo),
                        iDifferenceAlpha)
    End Sub

    Public Sub SetPreviewImage(mImageControl As PictureBox, mImage As Image, mMainImageInfo As STRUC_IMAGE_INFO, mSecondImageInfo As STRUC_IMAGE_INFO, iDifferenceAlpha As Single)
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
    End Sub

    Private g_mPreviousSelectedColoredNodes As New List(Of Tuple(Of TreeNode, Color, Color))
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

    Class ClassScanner
        Private g_fFormMain As FormMain

        Private g_mScannerThread As Threading.Thread = Nothing

        Property m_Directory As String
        Property m_IncludeSubDirectories As Boolean
        Property m_MaxImageDiff As Integer
        Property m_Threads As Integer
        Property m_ThumbSize As Integer
        Property m_HashingMethod As ENUM_HASHING_METHOD
        Property m_HighQualityHashing As Boolean
        Property m_UseCaching As Boolean
        Property m_MaxFileSize As Long

        Private g_mThreadLock As New Object
        Private g_mHashCache As New Dictionary(Of String, Byte())(StringComparer.InvariantCultureIgnoreCase)
        Private g_mHashCacheLock As New Object
        Private g_bHashCacheChanged As Boolean = False

        Public Sub New(_FormMain As FormMain,
                       _Directory As String,
                       _IncludeSubDirectories As Boolean,
                       _MaxImageDiff As Integer,
                       _Threads As Integer,
                       _ThumbSize As Integer,
                       _HashingMethod As ENUM_HASHING_METHOD,
                       _HighQualityHashing As Boolean,
                       _UseCaching As Boolean,
                       _MaxFileSize As Long)
            g_fFormMain = _FormMain
            m_Directory = _Directory
            m_IncludeSubDirectories = _IncludeSubDirectories
            m_MaxImageDiff = _MaxImageDiff
            m_Threads = _Threads
            m_ThumbSize = _ThumbSize
            m_HashingMethod = _HashingMethod
            m_HighQualityHashing = _HighQualityHashing
            m_UseCaching = _UseCaching
            m_MaxFileSize = _MaxFileSize
        End Sub

        Public Sub Start()
            If (m_Scanning) Then
                Return
            End If

            g_mScannerThread = New Threading.Thread(AddressOf ThreadMainScanner)
            g_mScannerThread.IsBackground = True
            g_mScannerThread.Start()
        End Sub

        Public Sub Abort()
            If (m_Scanning) Then
                g_mScannerThread.Abort()
            End If
        End Sub

        Public Sub Join()
            If (m_Scanning) Then
                g_mScannerThread.Join()
            End If
        End Sub

        ReadOnly Property m_Scanning As Boolean
            Get
                Return (g_mScannerThread IsNot Nothing AndAlso g_mScannerThread.IsAlive)
            End Get
        End Property

        Private Property m_HashCache(sFile As String) As Byte()
            Get
                SyncLock g_mHashCacheLock
                    Dim i As Byte() = {}
                    If (g_mHashCache.TryGetValue(sFile, i)) Then
                        Return i
                    Else
                        Return {}
                    End If
                End SyncLock
            End Get
            Set(value As Byte())
                If (value Is Nothing) Then
                    Return
                End If

                SyncLock g_mHashCacheLock
                    g_mHashCache(sFile) = value
                    g_bHashCacheChanged = True
                End SyncLock
            End Set
        End Property

        Public Function GetHashCacheItems() As KeyValuePair(Of String, Byte())()
            SyncLock g_mHashCacheLock
                Return g_mHashCache.ToArray
            End SyncLock
        End Function

        Public Function GetHashCacheItems(bOnlyDirectory As Boolean) As KeyValuePair(Of String, Byte())()
            SyncLock g_mHashCacheLock
                If (Not bOnlyDirectory) Then
                    Return GetHashCacheItems()
                End If

                Dim mItems As New List(Of KeyValuePair(Of String, Byte()))

                Dim sDirectory As String = m_Directory

                For Each mItem In g_mHashCache
                    Dim sFileDirectory As String = IO.Path.GetDirectoryName(mItem.Key)

                    If (m_IncludeSubDirectories) Then
                        If (Not sFileDirectory.StartsWith(sDirectory, StringComparison.InvariantCultureIgnoreCase)) Then
                            Continue For
                        End If
                    Else
                        If (Not sFileDirectory.Equals(sDirectory, StringComparison.InvariantCultureIgnoreCase)) Then
                            Continue For
                        End If
                    End If

                    mItems.Add(mItem)
                Next

                Return mItems.ToArray
            End SyncLock
        End Function

        Private Sub ThreadMainScanner()
            Try
                Dim sDirectory As String = m_Directory
                Dim bIncludeSubDirectories As Boolean = m_IncludeSubDirectories
                Dim iMaxImageDiff As Integer = m_MaxImageDiff
                Dim iThreads As Integer = m_Threads
                Dim iThumbSize As Integer = m_ThumbSize
                Dim iHashingMethod As ENUM_HASHING_METHOD = m_HashingMethod
                Dim bUseCaching As Boolean = m_UseCaching
                Dim iMaxFileSize As Long = m_MaxFileSize

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.Button_Select.Text = "Abort")

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = "Searching files...")
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Minimum = 0)
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Maximum = 100)
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Value = 0)

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Visible = True)
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Visible = True)

                Dim sFiles = IO.Directory.GetFiles(sDirectory, "*.*", If(bIncludeSubDirectories, IO.SearchOption.AllDirectories, IO.SearchOption.TopDirectoryOnly))
                Dim mImagePairs As New Dictionary(Of String, Dictionary(Of String, STRUC_IMAGE_INFO))(StringComparison.InvariantCultureIgnoreCase)
                Dim mThreads As New List(Of KeyValuePair(Of Object, Threading.Thread))
                Dim mFilesQueue As New Queue(Of String)
                Dim mThreadData As New Dictionary(Of String, Object)

                Dim mTimeTaken As New Stopwatch
                mTimeTaken.Start()

                Try
                    If (sFiles.Length > 0) Then
                        g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Maximum = sFiles.Length)

                        Dim j As Integer
                        For j = 0 To 1
                            Dim mLastFilesPerSec As New Queue(Of Integer)
                            Dim iFilesLast As Integer = 0
                            Dim iFilesPerSec As Double = 0.0

                            If (bUseCaching) Then
                                Try
                                    Select Case (j)
                                        Case 0
                                            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = "Loading cache...")

                                            LoadCache()
                                        Case 1
                                            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = "Saving cache...")

                                            SaveCache()
                                    End Select
                                Catch ex As Threading.ThreadAbortException
                                    Throw
                                Catch ex As Exception
                                    MessageBox.Show(ex.Message, "Unable to use save/load hash cache", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                End Try
                            End If

                            SyncLock g_mThreadLock
                                mThreadData("Files") = 0
                            End SyncLock

                            For i = 0 To sFiles.Length - 1
                                mFilesQueue.Enqueue(sFiles(i))
                            Next

                            For i = 0 To iThreads - 1
                                Dim mData As New Dictionary(Of String, Object)
                                Dim mSafeRegionLock As New Object

                                mData("FilesQueue") = mFilesQueue
                                mData("ImagePairs") = mImagePairs
                                mData("ThreadData") = mThreadData
                                mData("SafeRegionLock") = mSafeRegionLock


                                mData("MaxImageDiff") = iMaxImageDiff
                                mData("IsPreHashing") = (j = 0)
                                mData("HashingMethod") = iHashingMethod
                                mData("ThumbSize") = iThumbSize
                                mData("MaxFileSize") = iMaxFileSize

                                Dim mThread As New Threading.Thread(AddressOf ThreadSubScanner)
                                mThread.IsBackground = True
                                mThread.Start(mData)

                                mThreads.Add(New KeyValuePair(Of Object, Threading.Thread)(mSafeRegionLock, mThread))
                            Next

                            Try
                                While True
                                    Threading.Thread.Sleep(1000)

                                    Dim iFiles As Integer

                                    SyncLock g_mThreadLock
                                        iFiles = CInt(mThreadData("Files"))
                                    End SyncLock

                                    ' Calculate time left and rate per seconds
                                    mLastFilesPerSec.Enqueue(iFiles - iFilesLast)
                                    iFilesPerSec = mLastFilesPerSec.Average()
                                    iFilesLast = iFiles

                                    Dim mTimeLeft As New TimeSpan(0, 0, CInt((sFiles.Length - iFiles) / Math.Max(iFilesPerSec, 1)))

                                    While (mLastFilesPerSec.Count > 30)
                                        mLastFilesPerSec.Dequeue()
                                    End While


                                    g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Value = iFiles)
                                    g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = String.Format("{0} files {1}/{2} - {3}/s - {4} left - {5}%...",
                                                                                                                                 If(j = 0, "Hashing", "Comparing"),
                                                                                                                                 iFiles,
                                                                                                                                 sFiles.Length,
                                                                                                                                 CInt(iFilesPerSec),
                                                                                                                                 mTimeLeft.ToString,
                                                                                                                                 CInt(Math.Floor((iFiles / sFiles.Length) * 100))))

                                    For Each mThread In mThreads
                                        If (mThread.Value.IsAlive) Then
                                            Continue While
                                        End If
                                    Next

                                    Exit While
                                End While
                            Catch ex As Threading.ThreadAbortException
                                Throw
                            End Try
                        Next
                    End If
                Finally
                    For Each mThread In mThreads
                        ' Avoid aborting at unsafe regions.
                        ' Skia for example uses its own locking. This does not work with unsafe aborting causing dead-locks.
                        SyncLock mThread.Key
                            mThread.Value.Abort()
                        End SyncLock
                    Next

                    For Each mThread In mThreads
                        mThread.Value.Join()
                    Next
                End Try

                mTimeTaken.Stop()

                ' Get failed files to display later
                Dim mFailedFiles As New List(Of ListViewItem)
                For Each sFile As String In sFiles
                    If (m_HashCache(sFile).Length > 0) Then
                        Continue For
                    End If

                    mFailedFiles.Add(New ListViewItem(New String() {sFile}))
                Next


                g_fFormMain.BeginInvoke(Sub()
                                            g_fFormMain.ClassListViewEx_FailedFiles.Items.Clear()

                                            g_fFormMain.ClassListViewEx_FailedFiles.Items.AddRange(mFailedFiles.ToArray)
                                        End Sub)

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = "Preparing...")

                Dim mRootNodeCollection As New ClassImageTreeNode

                Dim mImageInfoTotal = mImagePairs.ToArray
                For Each mInfoItem In mImageInfoTotal
                    If (mInfoItem.Value Is Nothing OrElse mInfoItem.Value.Count < 2) Then
                        Continue For
                    End If

                    Dim mRootFileItem = mInfoItem.Value.Values(0)

                    Dim mRootTreeNode As New ClassImageTreeNode

                    mRootTreeNode.BackColor = Color.FromKnownColor(KnownColor.GradientActiveCaption)
                    mRootTreeNode.Name = mRootFileItem.sFile.ToLowerInvariant
                    mRootTreeNode.Tag = New String() {
                                                        mRootFileItem.sFile,
                                                        String.Format("{0} %", CStr(Math.Floor(mRootFileItem.iDifference * 100))),
                                                        ClassHelpers.ClassFormating.FormatBytes(mRootFileItem.iFileSize),
                                                        ""}
                    mRootTreeNode.m_ImageInfo = mRootFileItem


                    For i = 1 To mInfoItem.Value.Values.Count - 1
                        Dim mSubFileItem = mInfoItem.Value.Values(i)

                        Dim mSubTreeNode As New ClassImageTreeNode
                        mSubTreeNode.Name = mSubFileItem.sFile.ToLowerInvariant
                        mSubTreeNode.Tag = New String() {
                                                        mSubFileItem.sFile,
                                                        String.Format("{0} %", CStr(Math.Floor(mSubFileItem.iDifference * 100))),
                                                        ClassHelpers.ClassFormating.FormatBytes(mSubFileItem.iFileSize),
                                                        ""}
                        mSubTreeNode.m_ImageInfo = mSubFileItem

                        mRootTreeNode.Nodes.Add(mSubTreeNode)
                    Next

                    mRootNodeCollection.Nodes.Add(mRootTreeNode)
                Next

                ClassHelpers.ClassTreeNodes.CompactNodeCollection(mRootNodeCollection.Nodes)
                ClassHelpers.ClassTreeNodes.SortNodeCollection(mRootNodeCollection.Nodes)

                g_fFormMain.BeginInvoke(Sub()
                                            g_fFormMain.ClassTreeViewColumns_Images.m_TreeView.Visible = False
                                            g_fFormMain.ClassTreeViewColumns_Images.m_TreeView.Nodes.Clear()

                                            For Each mNode As ClassImageTreeNode In mRootNodeCollection.Nodes
                                                g_fFormMain.ClassTreeViewColumns_Images.m_TreeView.Nodes.Add(mNode)
                                            Next

                                            g_fFormMain.ClassTreeViewColumns_Images.m_TreeView.ExpandAll()

                                            If (g_fFormMain.ClassTreeViewColumns_Images.m_TreeView.Nodes.Count > 0) Then
                                                g_fFormMain.ClassTreeViewColumns_Images.m_TreeView.Nodes(0).EnsureVisible()
                                            End If

                                            g_fFormMain.ClassTreeViewColumns_Images.m_TreeView.Visible = True
                                        End Sub)

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Value = g_fFormMain.ToolStripProgressBar_Progress.Maximum)
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = String.Format("Comparing Finished! Time taken: {0}", New TimeSpan(mTimeTaken.Elapsed.Hours, mTimeTaken.Elapsed.Minutes, mTimeTaken.Elapsed.Seconds).ToString))

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Visible = False)

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.Button_Select.Text = "Select")
            Catch ex As Threading.ThreadAbortException
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Visible = False)
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Visible = False)

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.Button_Select.Text = "Select")

                Throw
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Visible = False)
                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Visible = False)

                g_fFormMain.BeginInvoke(Sub() g_fFormMain.Button_Select.Text = "Select")
            End Try
        End Sub

        Private Sub ThreadSubScanner(mObject As Object)
            Try
                Dim mData = DirectCast(mObject, Dictionary(Of String, Object))

                Dim mFilesQueue = DirectCast(mData("FilesQueue"), Queue(Of String))
                Dim mImagePairs = DirectCast(mData("ImagePairs"), Dictionary(Of String, Dictionary(Of String, STRUC_IMAGE_INFO)))
                Dim mThreadData = DirectCast(mData("ThreadData"), Dictionary(Of String, Object))
                Dim mSafeRegionLock = DirectCast(mData("SafeRegionLock"), Object)

                Dim iMaxImageDiff = DirectCast(mData("MaxImageDiff"), Integer)
                Dim bIsPreHashing = DirectCast(mData("IsPreHashing"), Boolean)
                Dim iHashingMethod = DirectCast(mData("HashingMethod"), ENUM_HASHING_METHOD)
                Dim iThumbSize = DirectCast(mData("ThumbSize"), Integer)
                Dim iMaxFileSize = DirectCast(mData("MaxFileSize"), Long)

                Dim mHashCacheItems As New Dictionary(Of String, KeyValuePair(Of Integer, Byte()))(StringComparison.InvariantCultureIgnoreCase)

                If (Not bIsPreHashing) Then
                    Dim mCachedItems = GetHashCacheItems(True)
                    For Each mItem In mCachedItems
                        Dim iPositiveBits As Integer = 0

                        For i = 0 To mItem.Value.Length - 1
                            If (mItem.Value(i) > 0) Then
                                iPositiveBits += 1
                            End If
                        Next

                        mHashCacheItems(mItem.Key) = New KeyValuePair(Of Integer, Byte())(iPositiveBits, mItem.Value)
                    Next
                End If

                While True
                    Try
                        Dim sFileA As String

                        SyncLock g_mThreadLock
                            If (mFilesQueue.Count < 1) Then
                                Exit While
                            End If

                            sFileA = mFilesQueue.Dequeue()

                            mThreadData("Files") = CInt(mThreadData("Files")) + 1
                        End SyncLock

                        If (bIsPreHashing) Then
                            If (Not IO.File.Exists(sFileA)) Then
                                Continue While
                            End If

                            Dim mHashA As Byte() = m_HashCache(sFileA)
                            If (mHashA.Length > 0) Then
                                Continue While
                            End If

                            Dim mFileAInfo As New IO.FileInfo(sFileA)
                            If (mFileAInfo.Length > iMaxFileSize) Then
                                Continue While
                            End If

                            Select Case (iHashingMethod)
                                Case ENUM_HASHING_METHOD.SKIA
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherSkia
                                        If (Not mHasher.IsSupported(sFileA)) Then
                                            Continue While
                                        End If
                                    End SyncLock

                                Case ENUM_HASHING_METHOD.MAGICK
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherMagick
                                        If (Not mHasher.IsSupported(sFileA)) Then
                                            Continue While
                                        End If
                                    End SyncLock

                                Case ENUM_HASHING_METHOD.GDI
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherGdi
                                        If (Not mHasher.IsSupported(sFileA)) Then
                                            Continue While
                                        End If
                                    End SyncLock

                                Case ENUM_HASHING_METHOD.SHA256
                                        ' Always supported

                                Case ENUM_HASHING_METHOD.VIDEO_GDI
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherVideoGdi
                                        If (Not mHasher.IsSupported(sFileA)) Then
                                            Continue While
                                        End If

                                        ' Try to get frames
                                        'Dim mVideoLength As New TimeSpan
                                        'If (Not mHasher.GetTotalVideoLength(sFileA, mVideoLength)) Then
                                        '    Continue While
                                        'End If
                                    End SyncLock

                                Case Else
                                    Continue While
                            End Select

                            Select Case (iHashingMethod)
                                Case ENUM_HASHING_METHOD.SKIA
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherSkia
                                        m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                    End SyncLock

                                Case ENUM_HASHING_METHOD.MAGICK
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherMagick
                                        m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                    End SyncLock

                                Case ENUM_HASHING_METHOD.GDI
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherGdi
                                        m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                    End SyncLock

                                Case ENUM_HASHING_METHOD.SHA256
                                    SyncLock mSafeRegionLock
                                        Dim mHasher As New ClassHasherSHA256
                                        m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                    End SyncLock

                                Case ENUM_HASHING_METHOD.VIDEO_GDI
                                    ' Dont use ClassHasherVideoGdi.GetHash() here.
                                    ' Possible dead-lock when aborting the thread when FFmpeg is hanging.
                                    Dim mHasher As New ClassHasherVideoGdi
                                    Dim sVideoImageFile As String = mHasher.ExtractVideoFrameToFile(sFileA)
                                    If (sVideoImageFile Is Nothing) Then
                                        Continue While
                                    End If

                                    SyncLock mSafeRegionLock
                                        m_HashCache(sFileA) = mHasher.GetHashEx(sVideoImageFile, CUInt(iThumbSize), m_HighQualityHashing)
                                    End SyncLock

                                Case Else
                                    Continue While
                            End Select
                        Else
                            Dim mHashA As KeyValuePair(Of Integer, Byte()) = Nothing
                            If (Not mHashCacheItems.TryGetValue(sFileA, mHashA)) Then
                                Continue While
                            End If

                            mHashCacheItems.Remove(sFileA)

                            Dim iHashA As Byte() = mHashA.Value
                            If (iHashA.Length = 0) Then
                                Continue While
                            End If

                            Dim iMaxThreshold As Double = (iMaxImageDiff / 100)

                            For Each mFileB In mHashCacheItems
                                Try
                                    Dim mHashB = mFileB.Value
                                    Dim sFileB As String = mFileB.Key

                                    Dim iHashB As Byte() = mHashB.Value
                                    If (iHashB.Length = 0) Then
                                        Continue For
                                    End If

                                    ' Check possible thresholds
                                    If (True) Then
                                        Dim iHashADiff As Double = mHashA.Key / iHashA.Length
                                        Dim iHashBDiff As Double = mHashB.Key / iHashB.Length

                                        If (iHashADiff > 0 AndAlso iHashADiff > iHashBDiff) Then
                                            If ((iHashBDiff / iHashADiff) < iMaxThreshold) Then
                                                Continue For
                                            End If
                                        End If

                                        If (iHashBDiff > 0 AndAlso iHashBDiff > iHashADiff) Then
                                            If ((iHashADiff / iHashBDiff) < iMaxThreshold) Then
                                                Continue For
                                            End If
                                        End If
                                    End If

                                    Dim iAvgDiff As Double = 0.0

                                    Select Case (iHashingMethod)
                                        Case ENUM_HASHING_METHOD.SKIA
                                            SyncLock mSafeRegionLock
                                                Dim mHasher As New ClassHasherSkia
                                                iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                            End SyncLock

                                        Case ENUM_HASHING_METHOD.MAGICK
                                            SyncLock mSafeRegionLock
                                                Dim mHasher As New ClassHasherMagick
                                                iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                            End SyncLock

                                        Case ENUM_HASHING_METHOD.GDI
                                            SyncLock mSafeRegionLock
                                                Dim mHasher As New ClassHasherGdi
                                                iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                            End SyncLock

                                        Case ENUM_HASHING_METHOD.SHA256
                                            SyncLock mSafeRegionLock
                                                Dim mHasher As New ClassHasherSHA256
                                                iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                            End SyncLock

                                        Case ENUM_HASHING_METHOD.VIDEO_GDI
                                            SyncLock mSafeRegionLock
                                                Dim mHasher As New ClassHasherVideoGdi
                                                iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                            End SyncLock

                                        Case Else
                                            Continue For
                                    End Select

                                    If (iAvgDiff < iMaxThreshold) Then
                                        Continue For
                                    End If

                                    SyncLock g_mThreadLock
                                        ' Skip if the pair already exists
                                        If (mImagePairs.ContainsKey(sFileB) AndAlso mImagePairs(sFileB).ContainsKey(sFileA)) Then
                                            Continue For
                                        End If

                                        ' Skip if the pair already exists
                                        If (mImagePairs.ContainsKey(sFileA) AndAlso mImagePairs(sFileA).ContainsKey(sFileB)) Then
                                            Continue For
                                        End If

                                        If (Not mImagePairs.ContainsKey(sFileA)) Then
                                            mImagePairs(sFileA) = New Dictionary(Of String, STRUC_IMAGE_INFO)
                                            mImagePairs(sFileA)(sFileA) = New STRUC_IMAGE_INFO(sFileA, 1.0, New IO.FileInfo(sFileA).Length, iHashA)
                                        End If

                                        mImagePairs(sFileA)(sFileB) = New STRUC_IMAGE_INFO(sFileB, iAvgDiff, New IO.FileInfo(sFileB).Length, iHashB)
                                    End SyncLock

                                Catch ex As Threading.ThreadAbortException
                                    Throw
                                Catch ex As Exception
                                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                End Try
                            Next
                        End If
                    Catch ex As Threading.ThreadAbortException
                        Throw
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End While
            Catch ex As Threading.ThreadAbortException
                Throw
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Interface IImageHasher
            Function IsSupported(sFile As String) As Boolean
            Function GetImage(sFile As String) As Image

            Function GetHash(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte()
            Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte()

            Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double
            Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double
        End Interface


        Class ClassHasherVideoGdi
            Implements IImageHasher

            Shared g_mChacedVideoImages As New Dictionary(Of String, String)(StringComparison.InvariantCultureIgnoreCase)
            Shared g_mChacedVideoImagesLock As New Object

            Private ReadOnly g_iTargetTime As Single = 0.5F
            Private ReadOnly g_sFFmpegFile As String = IO.Path.Combine(Application.StartupPath, "third-party\ffmpeg.exe")
            Private g_sSupportedFileTypes As String() = New String() {
                        ".mp4", ".mov", ".3gp", ".3g2", ".f4v", ".ipod", ".psp", ' MPEG-4 / QuickTime / ISOMBFF
                        ".mpg", ".mpeg", ".vob", ".dvd", ".svcd", ' MPEG-2 / MPEG-1
                        ".flv", ".webm", ' Web / Streaming
                        ".mkv", ".avi", ".wmv", ".asf"}

            Public Function IsSupported(sFile As String) As Boolean Implements IImageHasher.IsSupported
                Dim sFileType As String = IO.Path.GetExtension(sFile)

                For i = 0 To g_sSupportedFileTypes.Length - 1
                    If (String.Equals(sFileType, g_sSupportedFileTypes(i), StringComparison.InvariantCultureIgnoreCase)) Then
                        Return True
                    End If
                Next

                Return False
            End Function

            Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
                If (Not IsSupported(sFile)) Then
                    Return Nothing
                End If

                SyncLock g_mChacedVideoImagesLock
                    Dim sCachedImageFile As String = Nothing
                    If (g_mChacedVideoImages.TryGetValue(sFile, sCachedImageFile)) Then
                        Return Image.FromFile(sCachedImageFile)
                    End If
                End SyncLock

                Dim mTotalLength As New TimeSpan
                If (Not GetTotalVideoLength(sFile, mTotalLength)) Then
                    Return Nothing
                End If

                Dim sImageFile As String = ExtractVideoFrameToFile(sFile, TimeSpan.FromMilliseconds(mTotalLength.TotalMilliseconds * g_iTargetTime))
                If (sImageFile Is Nothing) Then
                    Return Nothing
                End If

                Return Image.FromFile(sImageFile)
            End Function

            Public Function GetHash(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                If (Not IsSupported(sFile)) Then
                    Return Nothing
                End If

                SyncLock g_mChacedVideoImagesLock
                    Dim sCachedImageFile As String = Nothing
                    If (g_mChacedVideoImages.TryGetValue(sFile, sCachedImageFile)) Then
                        Return GetHashEx(sCachedImageFile, iThumbSize, bHighQuality)
                    End If
                End SyncLock

                Dim mTotalLength As New TimeSpan
                If (Not GetTotalVideoLength(sFile, mTotalLength)) Then
                    Return Nothing
                End If

                Dim sImageFile As String = ExtractVideoFrameToFile(sFile, TimeSpan.FromMilliseconds(mTotalLength.TotalMilliseconds * g_iTargetTime))
                If (sImageFile Is Nothing) Then
                    Return Nothing
                End If

                Return GetHashEx(sImageFile, iThumbSize, bHighQuality)
            End Function

            Public Function GetHashEx(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte()
                Dim mHasher As New ClassHasherGdi
                Return mHasher.GetHash(sFile, iThumbSize, bHighQuality)
            End Function

            Public Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Throw New ArgumentException("Operation not supported")
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double Implements IImageHasher.GetSimilarity
                Dim mHasher As New ClassHasherGdi
                Return mHasher.GetSimilarity(iHashA, iHashB)
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double Implements IImageHasher.GetSimilarity
                Dim mHasher As New ClassHasherGdi
                Return mHasher.GetSimilarity(iHashA, iHashB, iThreshold)
            End Function

            Public Function GetTotalVideoLength(sFile As String, ByRef mVideoLength As TimeSpan) As Boolean
                Dim mNewVideoLength As New TimeSpan
                Dim bNewVideoLengthSucess As Boolean = False

                Using mProcess As New Process
                    Dim sArguments As New List(Of String)
                    sArguments.Add(String.Format("-i ""{0}""", sFile))
                    sArguments.Add(String.Format("-map 0:v:0"))
                    sArguments.Add(String.Format("-c copy"))
                    sArguments.Add(String.Format("-f null -"))

                    Try
                        mProcess.StartInfo.FileName = g_sFFmpegFile
                        mProcess.StartInfo.Arguments = String.Join(" ", sArguments)
                        mProcess.StartInfo.WorkingDirectory = IO.Path.GetTempPath()

                        mProcess.StartInfo.UseShellExecute = False
                        mProcess.StartInfo.CreateNoWindow = True
                        mProcess.StartInfo.RedirectStandardError = True

                        mProcess.Start()

                        Dim sOutput As String = mProcess.StandardError.ReadToEnd()

                        'Fix newlines
                        sOutput = String.Join(Environment.NewLine, sOutput.Split(New String() {vbCrLf, vbCr, vbLf}, StringSplitOptions.None))

                        Dim mMatches = Regex.Matches(sOutput, "time=(?<H>[0-9]+):(?<M>[0-9]+):(?<S>[0-9]+)", RegexOptions.Multiline)

                        If (mMatches.Count > 0) Then
                            Dim mLastMatch = mMatches(mMatches.Count - 1)
                            If (mLastMatch.Success) Then
                                Dim sHour As String = mLastMatch.Groups("H").Value
                                Dim sMinute As String = mLastMatch.Groups("M").Value
                                Dim sSecond As String = mLastMatch.Groups("S").Value

                                mNewVideoLength = New TimeSpan(CInt(sHour), CInt(sMinute), CInt(sSecond))
                                bNewVideoLengthSucess = True
                            End If
                        End If

                        'mProcess.WaitForExit dead-lock because BeginErrorReadLine()
                        While (Not mProcess.HasExited)
                            Threading.Thread.Sleep(10)
                        End While

                        If (mProcess.ExitCode <> 0) Then
                            Return False
                        End If
                    Finally
                        Try
                            mProcess.Kill()
                        Catch ex As Exception
                        End Try
                    End Try
                End Using

                mVideoLength = mNewVideoLength

                Return bNewVideoLengthSucess
            End Function

            Public Function ExtractVideoFrameToFile(sFile As String) As String
                If (Not IsSupported(sFile)) Then
                    Return Nothing
                End If

                SyncLock g_mChacedVideoImagesLock
                    Dim sCachedImageFile As String = Nothing
                    If (g_mChacedVideoImages.TryGetValue(sFile, sCachedImageFile)) Then
                        Return sCachedImageFile
                    End If
                End SyncLock

                Dim mTotalLength As New TimeSpan
                If (Not GetTotalVideoLength(sFile, mTotalLength)) Then
                    Return Nothing
                End If

                Dim sImageFile As String = ExtractVideoFrameToFile(sFile, TimeSpan.FromMilliseconds(mTotalLength.TotalMilliseconds * g_iTargetTime))
                If (sImageFile Is Nothing) Then
                    Return Nothing
                End If

                Return sImageFile
            End Function

            Public Function ExtractVideoFrameToFile(sFile As String, mTime As TimeSpan, Optional bUseCache As Boolean = True) As String
                If (bUseCache) Then
                    SyncLock g_mChacedVideoImagesLock
                        Dim sCachedImageFile As String = Nothing
                        If (g_mChacedVideoImages.TryGetValue(sFile, sCachedImageFile)) Then
                            Return sCachedImageFile
                        End If
                    End SyncLock
                End If

                ' FFmpeg adds lossy comrpession to JPG. Maybe PNG is better? Should not really matter.
                Dim sImageFile As String = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid.ToString & ".bmp")

                Using mProcess As New Process
                    Dim sArguments As New List(Of String)
                    sArguments.Add(String.Format("-ss {0}:{1}:{2}", mTime.Hours + (mTime.Days * 24), mTime.Minutes.ToString("00"), mTime.Seconds.ToString("00")))
                    sArguments.Add(String.Format("-i ""{0}""", sFile))
                    sArguments.Add(String.Format("-frames:v 1"))
                    sArguments.Add(String.Format("""{0}""", sImageFile))

                    Try
                        mProcess.StartInfo.FileName = g_sFFmpegFile
                        mProcess.StartInfo.Arguments = String.Join(" ", sArguments)
                        mProcess.StartInfo.WorkingDirectory = IO.Path.GetTempPath()

                        mProcess.StartInfo.UseShellExecute = False
                        mProcess.StartInfo.CreateNoWindow = True
                        mProcess.StartInfo.RedirectStandardError = True

                        mProcess.Start()

                        Dim sOutput As String = mProcess.StandardError.ReadToEnd()

                        'Fix newlines
                        sOutput = String.Join(Environment.NewLine, sOutput.Split(New String() {vbCrLf, vbCr, vbLf}, StringSplitOptions.None))

                        'mProcess.WaitForExit dead-lock because BeginErrorReadLine()
                        While (Not mProcess.HasExited)
                            Threading.Thread.Sleep(10)
                        End While

                        If (mProcess.ExitCode <> 0) Then
                            Return Nothing
                        End If
                    Finally
                        Try
                            mProcess.Kill()
                        Catch ex As Exception
                        End Try
                    End Try
                End Using

                If (Not IO.File.Exists(sImageFile)) Then
                    Return Nothing
                End If

                SyncLock g_mChacedVideoImagesLock
                    g_mChacedVideoImages(sFile) = sImageFile
                End SyncLock

                Return sImageFile
            End Function

            Public Function GetCachedTempFiles() As String()
                Dim mFiles As New List(Of String)

                For Each mItem In g_mChacedVideoImages
                    mFiles.Add(mItem.Value)
                Next

                Return mFiles.ToArray
            End Function
        End Class

        Class ClassHasherSHA256
            Implements IImageHasher

            Public Function IsSupported(sFile As String) As Boolean Implements IImageHasher.IsSupported
                Return True
            End Function

            Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
                Using mNewImage As Image = Image.FromFile(sFile)
                    Using mStream As New IO.MemoryStream()
                        mNewImage.Save(mStream, Imaging.ImageFormat.Bmp)
                        mStream.Position = 0

                        Return Image.FromStream(mStream)
                    End Using
                End Using
            End Function

            Public Function GetHash(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mStream As New IO.FileStream(sFile, IO.FileMode.Open, IO.FileAccess.Read)
                    Using mHash As New Security.Cryptography.SHA256Managed()
                        Return HashToBit(mHash.ComputeHash(mStream))
                    End Using
                End Using
            End Function

            Public Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mStream As New IO.MemoryStream(mImage)
                    Using mHash As New Security.Cryptography.SHA256Managed()
                        Return HashToBit(mHash.ComputeHash(mStream))
                    End Using
                End Using
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, 1.0)
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, iThreshold)
            End Function

            Public Function GetSimilarityInternal(iHashA As Byte(), iHashB As Byte(), iThreshhold As Double) As Double
                If (iHashA.Length <> iHashB.Length) Then
                    Return 0.0
                End If

                For i = 0 To iHashA.Length - 1
                    If (iHashA(i) <> iHashB(i)) Then
                        Return 0.0
                    End If
                Next

                Return 1.0
            End Function

            Private Function HashToBit(iHash As Byte()) As Byte()
                Dim iHashBits(iHash.Length * 8 - 1) As Byte

                Dim l As Integer = 0

                For i = 0 To iHash.Length - 1
                    For j = 0 To 8 - 1
                        If ((iHash(i) And (1 << j)) = (1 << j)) Then
                            iHashBits(l) = 1
                        Else
                            iHashBits(l) = 0
                        End If

                        l += 1
                    Next
                Next

                Return iHashBits
            End Function
        End Class

        Class ClassHasherSkia
            Implements IImageHasher

            Public Function IsSupported(sFile As String) As Boolean Implements IImageHasher.IsSupported
                Try
                    Using mImage = SkiaSharp.SKBitmap.Decode(sFile)
                        If (mImage Is Nothing) Then
                            Return False
                        End If

                        Return True
                    End Using
                Catch ex As Threading.ThreadAbortException
                    Throw
                Catch ex As Exception
                    Return False
                End Try
            End Function

            Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
                Using mNewImage = SkiaSharp.SKBitmap.Decode(sFile)
                    Using mStream As New IO.MemoryStream()
                        mNewImage.Encode(mStream, SkiaSharp.SKEncodedImageFormat.Bmp, 100)
                        mStream.Position = 0

                        Return Image.FromStream(mStream)
                    End Using
                End Using
            End Function

            Public Function GetHash(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mThumbImage = SkiaSharp.SKBitmap.Decode(sFile)
                    Return CalculateHashInternal(mThumbImage, iThumbSize, bHighQuality)
                End Using
            End Function

            Public Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mThumbImage = SkiaSharp.SKBitmap.Decode(mImage)
                    Return CalculateHashInternal(mThumbImage, iThumbSize, bHighQuality)
                End Using
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, 1.0)
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, iThreshold)
            End Function

            Public Function GetSimilarityInternal(iHashA As Byte(), iHashB As Byte(), iThreshhold As Double) As Double
                If (iHashA.Length <> iHashB.Length) Then
                    Return 0.0
                End If

                Dim iTotalBits As Integer = iHashA.Length
                Dim iMatchingBits As Integer = 0
                Dim iMinRequiredMatches As Integer = CInt(Math.Ceiling(iTotalBits * iThreshhold))
                Dim iMaxAllowedMismatches As Integer = iTotalBits - iMinRequiredMatches

                For i = 0 To iHashA.Length - 1
                    If (iHashA(i) = iHashB(i)) Then
                        iMatchingBits += 1
                    End If

                    Dim iCount As Integer = i + 1
                    Dim iCurrentMatches As Integer = iCount - iMatchingBits
                    Dim iRemainingBits As Integer = iTotalBits - iCount

                    If (iCurrentMatches > iMaxAllowedMismatches) Then
                        Return 0.0
                    End If

                    If (iMatchingBits + iRemainingBits < iMinRequiredMatches) Then
                        Return 0.0
                    End If
                Next

                Return iMatchingBits / iHashA.Length
            End Function

            Private Function CalculateHashInternal(mThumbImage As SkiaSharp.SKBitmap, iThumbSize As UInteger, bHighQuality As Boolean) As Byte()
                Dim mResizedThumb As SkiaSharp.SKBitmap = Nothing
                Try
                    If (bHighQuality) Then
                        mResizedThumb = ResizeImage(mThumbImage, iThumbSize, iThumbSize, bHighQuality)
                    Else
                        mResizedThumb = ResizeImage(mThumbImage, iThumbSize, iThumbSize, bHighQuality)
                    End If

                    Using mGrayImage = ConvertToGrayscale(mResizedThumb, bHighQuality)
                        Dim mPixelVal As New List(Of Byte)()
                        For y As Integer = 0 To mGrayImage.Height - 1
                            For x As Integer = 0 To mGrayImage.Width - 1
                                Dim mPixel = mGrayImage.GetPixel(x, y)
                                mPixelVal.Add(mPixel.Red)
                            Next
                        Next

                        Dim iTotal As ULong = 0
                        For Each i As Byte In mPixelVal
                            iTotal += i
                        Next
                        Dim iAvg As Double = (iTotal / mPixelVal.Count)

                        Dim iHash(mPixelVal.Count - 1) As Byte
                        For i = 0 To mPixelVal.Count - 1
                            If (mPixelVal(i) >= iAvg) Then
                                iHash(i) = 1
                            Else
                                iHash(i) = 0
                            End If
                        Next

                        Return iHash
                    End Using
                Finally
                    If (mResizedThumb IsNot Nothing AndAlso mResizedThumb IsNot mThumbImage) Then
                        mResizedThumb.Dispose()
                    End If
                End Try
            End Function

            Private Function ResizeImage(mSource As SkiaSharp.SKBitmap, iWidth As UInteger, iHeight As UInteger, bHighQuality As Boolean) As SkiaSharp.SKBitmap
                Dim mSampling As SkiaSharp.SKSamplingOptions

                If (bHighQuality) Then
                    mSampling = New SkiaSharp.SKSamplingOptions(SkiaSharp.SKCubicResampler.Mitchell)
                Else
                    mSampling = New SkiaSharp.SKSamplingOptions(SkiaSharp.SKFilterMode.Linear)
                End If

                Dim mDest As New SkiaSharp.SKBitmap(CInt(iWidth), CInt(iHeight))
                Using mSurface As New SkiaSharp.SKCanvas(mDest)
                    mSurface.DrawBitmap(
                        mSource,
                        New SkiaSharp.SKRect(0, 0, iWidth, iHeight),
                        mSampling
                    )
                End Using
                Return mDest
            End Function

            Private Function ConvertToGrayscale(mSource As SkiaSharp.SKBitmap, bHighQuality As Boolean) As SkiaSharp.SKBitmap
                Dim mSampling As SkiaSharp.SKSamplingOptions

                If (bHighQuality) Then
                    mSampling = New SkiaSharp.SKSamplingOptions(SkiaSharp.SKCubicResampler.Mitchell)
                Else
                    mSampling = New SkiaSharp.SKSamplingOptions(SkiaSharp.SKFilterMode.Linear)
                End If

                Dim mDest As New SkiaSharp.SKBitmap(mSource.Width, mSource.Height)
                Using mCanvas As New SkiaSharp.SKCanvas(mDest)
                    Using mColorFilter As SkiaSharp.SKColorFilter = SkiaSharp.SKColorFilter.CreateColorMatrix(New Single() {
                            0.333F, 0.333F, 0.333F, 0, 0,   ' Red channel
                            0.333F, 0.333F, 0.333F, 0, 0,   ' Green channel  
                            0.333F, 0.333F, 0.333F, 0, 0,   ' Blue channel
                            0, 0, 0, 1, 0                    ' Alpha channel
                        })
                        Using paint As New SkiaSharp.SKPaint()
                            paint.ColorFilter = mColorFilter

                            mCanvas.DrawBitmap(mSource, 0, 0, mSampling, paint)
                        End Using
                    End Using
                End Using
                Return mDest
            End Function
        End Class

        Class ClassHasherMagick
            Implements IImageHasher

            Public Function IsSupported(sFile As String) As Boolean Implements IImageHasher.IsSupported
                Try
                    Using mImage As New ImageMagick.MagickImage(sFile)
                        Return True
                    End Using
                Catch ex As Threading.ThreadAbortException
                    Throw
                Catch ex As Exception
                    Return False
                End Try
            End Function

            Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
                Using mNewImage As New ImageMagick.MagickImage(sFile)
                    Using mStream As New IO.MemoryStream()
                        mNewImage.Write(mStream, ImageMagick.MagickFormat.Bmp)
                        mStream.Position = 0

                        Return Image.FromStream(mStream)
                    End Using
                End Using
            End Function

            Public Function GetHash(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mThumbImage As New ImageMagick.MagickImage(sFile)
                    Return CalculateHashInternal(mThumbImage, iThumbSize, bHighQuality)
                End Using
            End Function

            Public Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mThumbImage As New ImageMagick.MagickImage(mImage)
                    Return CalculateHashInternal(mThumbImage, iThumbSize, bHighQuality)
                End Using
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, 1.0)
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, iThreshold)
            End Function

            Public Function GetSimilarityInternal(iHashA As Byte(), iHashB As Byte(), iThreshhold As Double) As Double
                If (iHashA.Length <> iHashB.Length) Then
                    Return 0.0
                End If

                Dim iTotalBits As Integer = iHashA.Length
                Dim iMatchingBits As Integer = 0
                Dim iMinRequiredMatches As Integer = CInt(Math.Ceiling(iTotalBits * iThreshhold))
                Dim iMaxAllowedMismatches As Integer = iTotalBits - iMinRequiredMatches

                For i = 0 To iHashA.Length - 1
                    If (iHashA(i) = iHashB(i)) Then
                        iMatchingBits += 1
                    End If

                    Dim iCount As Integer = i + 1
                    Dim iCurrentMatches As Integer = iCount - iMatchingBits
                    Dim iRemainingBits As Integer = iTotalBits - iCount

                    If (iCurrentMatches > iMaxAllowedMismatches) Then
                        Return 0.0
                    End If

                    If (iMatchingBits + iRemainingBits < iMinRequiredMatches) Then
                        Return 0.0
                    End If
                Next

                Return iMatchingBits / iHashA.Length
            End Function

            Private Function CalculateHashInternal(mThumbImage As ImageMagick.MagickImage, iThumbSize As UInteger, bHighQuality As Boolean) As Byte()
                Dim mThumbGeo As New ImageMagick.MagickGeometry(iThumbSize, iThumbSize)
                mThumbGeo.IgnoreAspectRatio = True

                If (bHighQuality) Then
                    mThumbImage.Resize(mThumbGeo, ImageMagick.FilterType.Lanczos)
                Else
                    mThumbImage.Resize(mThumbGeo, ImageMagick.FilterType.Triangle)
                End If

                mThumbImage.Grayscale(ImageMagick.PixelIntensityMethod.Average)

                Dim mPixels = mThumbImage.GetPixels()

                Dim mPixelVal As New List(Of UShort)()

                For y As Integer = 0 To CInt(mThumbImage.Height - 1)
                    For x As Integer = 0 To CInt(mThumbImage.Width - 1)
                        Dim pixel = mPixels.GetPixel(x, y)
                        mPixelVal.Add(pixel.GetChannel(0))
                    Next
                Next

                Dim iTotal As ULong = 0
                For Each i As UShort In mPixelVal
                    iTotal += i
                Next
                Dim iAverage As Double = iTotal / mPixelVal.Count

                Dim iHashBits(mPixelVal.Count - 1) As Byte
                For i = 0 To mPixelVal.Count - 1
                    If (mPixelVal(i) >= iAverage) Then
                        iHashBits(i) = 1
                    Else
                        iHashBits(i) = 0
                    End If
                Next

                Return iHashBits
            End Function
        End Class

        Class ClassHasherGdi
            Implements IImageHasher

            Public Function IsSupported(sFile As String) As Boolean Implements IImageHasher.IsSupported
                Try
                    Using mImage As Image = Image.FromFile(sFile)
                        Return True
                    End Using
                Catch ex As Threading.ThreadAbortException
                    Throw
                Catch ex As Exception
                    Return False
                End Try
            End Function

            Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
                Using mNewImage As Image = Image.FromFile(sFile)
                    Using mStream As New IO.MemoryStream()
                        mNewImage.Save(mStream, Imaging.ImageFormat.Bmp)
                        mStream.Position = 0

                        Return Image.FromStream(mStream)
                    End Using
                End Using
            End Function

            Public Function GetHash(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mThumbImage As Image = Image.FromFile(sFile)
                    Return CalculateHashInternal(mThumbImage, iThumbSize, bHighQuality)
                End Using
            End Function

            Public Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
                Using mMemorySteam As New IO.MemoryStream(mImage)
                    Using mThumbImage As Image = Image.FromStream(mMemorySteam)
                        Return CalculateHashInternal(mThumbImage, iThumbSize, bHighQuality)
                    End Using
                End Using
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, 1.0)
            End Function

            Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double Implements IImageHasher.GetSimilarity
                Return GetSimilarityInternal(iHashA, iHashB, iThreshold)
            End Function

            Public Function GetSimilarityInternal(iHashA As Byte(), iHashB As Byte(), iThreshhold As Double) As Double
                If (iHashA.Length <> iHashB.Length) Then
                    Return 0.0
                End If

                Dim iTotalBits As Integer = iHashA.Length
                Dim iMatchingBits As Integer = 0
                Dim iMinRequiredMatches As Integer = CInt(Math.Ceiling(iTotalBits * iThreshhold))
                Dim iMaxAllowedMismatches As Integer = iTotalBits - iMinRequiredMatches

                For i = 0 To iHashA.Length - 1
                    If (iHashA(i) = iHashB(i)) Then
                        iMatchingBits += 1
                    End If

                    Dim iCount As Integer = i + 1
                    Dim iCurrentMatches As Integer = iCount - iMatchingBits
                    Dim iRemainingBits As Integer = iTotalBits - iCount

                    If (iCurrentMatches > iMaxAllowedMismatches) Then
                        Return 0.0
                    End If

                    If (iMatchingBits + iRemainingBits < iMinRequiredMatches) Then
                        Return 0.0
                    End If
                Next

                Return iMatchingBits / iHashA.Length
            End Function

            Private Function CalculateHashInternal(mThumbImage As Image, iThumbSize As UInteger, bHighQuality As Boolean) As Byte()
                Using mThumbBitmap As New Bitmap(CInt(iThumbSize), CInt(iThumbSize))
                    SyncLock g_mImageSyncLock
                        Using mG As Graphics = Graphics.FromImage(mThumbBitmap)
                            If (bHighQuality) Then
                                mG.InterpolationMode = Drawing.Drawing2D.InterpolationMode.HighQualityBicubic
                            Else
                                mG.InterpolationMode = Drawing.Drawing2D.InterpolationMode.Bilinear
                            End If
                            mG.DrawImage(mThumbImage, 0, 0, iThumbSize, iThumbSize)
                        End Using
                    End SyncLock

                    Dim iAvgBrightness As Double = GetAverageBrightness(mThumbBitmap)

                    Dim iHashBits(CInt(iThumbSize * iThumbSize) - 1) As Byte
                    Dim iHashBitCount As Integer = 0

                    For iX As Integer = 0 To CInt(iThumbSize - 1)
                        For iY As Integer = 0 To CInt(iThumbSize - 1)
                            Dim mPB As Color = mThumbBitmap.GetPixel(iY, iX)
                            Dim iBB As Double = (CInt(mPB.R) + CInt(mPB.G) + CInt(mPB.B)) / 3.0

                            If (iBB >= iAvgBrightness) Then
                                iHashBits(iHashBitCount) = 1
                                iHashBitCount += 1
                            Else
                                iHashBits(iHashBitCount) = 0
                                iHashBitCount += 1
                            End If
                        Next
                    Next

                    Return iHashBits
                End Using
            End Function

            Private Function GetAverageBrightness(mImage As Bitmap) As Double
                Dim iTotal As Integer = 0
                For iY As Integer = 0 To mImage.Height - 1
                    For iX As Integer = 0 To mImage.Width - 1
                        Dim mColor As Color = mImage.GetPixel(iX, iY)
                        iTotal += CInt((CInt(mColor.R) + CInt(mColor.G) + CInt(mColor.B)) / 3)
                    Next
                Next
                Return iTotal / (mImage.Width * mImage.Height)
            End Function
        End Class

        Private Sub LoadCache()
            Dim iHashingMethod As Integer = m_HashingMethod
            Dim iHashSize As Integer = m_ThumbSize
            Dim bHighQualityHashing As Boolean = m_HighQualityHashing
            Dim sCacheFile As String = IO.Path.Combine(Application.StartupPath, String.Format("hash_cache_{0}_{1}_{2}.dat", iHashingMethod, iHashSize, If(bHighQualityHashing, 1, 0)))

            If (Not IO.File.Exists(sCacheFile)) Then
                Return
            End If

            SyncLock g_mHashCacheLock
                g_mHashCache.Clear()

                Using mStream As New IO.MemoryStream()
                    Using mBinWriter As New IO.BinaryReader(mStream)
                        Using mFileStream As New IO.FileStream(sCacheFile, IO.FileMode.Open, IO.FileAccess.Read)
                            mFileStream.CopyTo(mStream)

                            mStream.Position = 0

                            '[Checksum:Int32][Version:Int32]
                            ' ... [FilePathLength:Int32][FilePath:Byte()][HashMethod:Int32][FileModified:Int64][HashSize:Int32][Hash:Byte()]

                            Dim iConfigChecksum As Integer = mBinWriter.ReadInt32() '[Checksum:Int32]

                            ' Check checksum
                            If (True) Then
                                Dim iPostChecksumPos As Long = mStream.Position
                                Dim iChecksum As Integer = 0

                                While (mStream.Position < mStream.Length)
                                    iChecksum = (iChecksum * 101) + mStream.ReadByte
                                End While

                                If (iConfigChecksum <> iChecksum) Then
                                    Throw New ArgumentException("Hash cache checksum failed")
                                End If

                                mStream.Position = iPostChecksumPos
                            End If

                            Dim iConfigVersion As Integer = mBinWriter.ReadInt32() '[Version:Int32]
                            If (HASH_CACHE_VERSION <> iConfigVersion) Then
                                Return
                            End If

                            While (mStream.Position < mStream.Length)
                                Dim iFilePathLen As Integer = mBinWriter.ReadInt32() '[FilePathLength:Int32]
                                If (iFilePathLen < 1) Then
                                    Throw New ArgumentException("File path size cant be zero")
                                End If

                                Dim sFilePath As String = System.Text.Encoding.UTF8.GetString(mBinWriter.ReadBytes(iFilePathLen)) '[FilePath:Byte()]
                                Dim iFileHashMethod As Integer = mBinWriter.ReadInt32() '[HashMethod:Int32]
                                Dim iFileModifiedTimestamp As Long = mBinWriter.ReadInt64() '[FileModified:Int64]
                                Dim iHashByteCount As Integer = mBinWriter.ReadInt32() '[HashSize:Int32]

                                Dim iByteCount As Integer = 0
                                Dim iHashBytes As New List(Of Byte)
                                Dim mBitReader As New ClassBitReader(mStream)
                                For i = 0 To iHashByteCount - 1
                                    iHashBytes.AddRange(mBitReader.ReadBit()) '[Hash:Byte()]
                                Next
                                iByteCount = mBitReader.m_TotalByteCount

                                If (iHashingMethod <> iFileHashMethod) Then
                                    Continue While
                                End If

                                If (iHashByteCount <> iByteCount) Then
                                    Continue While
                                End If

                                If ((iHashSize * iHashSize) <> iHashBytes.Count) Then
                                    Continue While
                                End If

                                If (Not IO.File.Exists(sFilePath)) Then
                                    Continue While
                                End If

                                Dim iFileLastModified As Long = New IO.FileInfo(sFilePath).LastWriteTime.Ticks
                                If (iFileLastModified <> iFileModifiedTimestamp) Then
                                    Continue While
                                End If

                                g_mHashCache(sFilePath) = iHashBytes.ToArray
                            End While
                        End Using
                    End Using
                End Using

                g_bHashCacheChanged = False
            End SyncLock
        End Sub

        Private Sub SaveCache()
            Dim iHashingMethod As Integer = m_HashingMethod
            Dim iHashSize As Integer = m_ThumbSize
            Dim bHighQualityHashing As Boolean = m_HighQualityHashing
            Dim sCacheFile As String = IO.Path.Combine(Application.StartupPath, String.Format("hash_cache_{0}_{1}_{2}.dat", iHashingMethod, iHashSize, If(bHighQualityHashing, 1, 0)))

            SyncLock g_mHashCacheLock
                If (Not g_bHashCacheChanged) Then
                    Return
                End If

                Using mStream As New IO.MemoryStream()
                    Using mBinReader As New IO.BinaryWriter(mStream)
                        Using mFileStream As New IO.FileStream(sCacheFile, IO.FileMode.Create, IO.FileAccess.ReadWrite)
                            '[Checksum:Int32][Version:Int32]
                            ' ... [FilePathLength:Int32][FilePath:Byte()][HashMethod:Int32][FileModified:Int64][HashSize:Int32][Hash:Byte()]

                            'Checksum not yet known
                            Dim iChecksum As Integer = 0
                            mBinReader.Write(iChecksum) '[Checksum:Int32] 
                            Dim iPostChecksumPos As Long = mStream.Position

                            mBinReader.Write(HASH_CACHE_VERSION) '[Version:Int32]

                            For Each mItem In g_mHashCache
                                Dim sFile As String = mItem.Key
                                Dim iHash As Byte() = mItem.Value

                                If (Not IO.File.Exists(sFile)) Then
                                    Continue For
                                End If

                                If (sFile.Length < 1) Then
                                    Continue For
                                End If

                                If (iHash.Length < 1) Then
                                    Continue For
                                End If

                                Dim iFilePath As Byte() = System.Text.Encoding.UTF8.GetBytes(sFile)
                                Dim iFilePathLen As Integer = iFilePath.Length
                                Dim iFileLastModified As Long = New IO.FileInfo(sFile).LastWriteTime.Ticks

                                mBinReader.Write(iFilePathLen) '[FilePathLength:Int32]
                                mBinReader.Write(iFilePath) '[FilePath:Byte()]
                                mBinReader.Write(iHashingMethod) '[HashMethod:Int32]
                                mBinReader.Write(iFileLastModified) '[FileModified:Int64]

                                Dim iPreHashPos As Long = mStream.Position

                                ' We dont know the bits yet
                                Dim iByteCount As Integer = 0
                                mBinReader.Write(iByteCount) ' [HashSize:Int32]

                                ' Compress byte array into bool
                                Dim mBitWriter As New ClassBitWriter(mStream)
                                For i = 0 To iHash.Length - 1
                                    mBitWriter.WriteBit(iHash(i)) '[Hash:Byte()]
                                Next
                                mBitWriter.Flush()
                                iByteCount = mBitWriter.m_TotalByteCount

                                ' Go back and set bit count
                                If (True) Then
                                    Dim iCurrentPos = mStream.Position

                                    mStream.Position = iPreHashPos

                                    mBinReader.Write(iByteCount) ' [HashSize:Int32]

                                    mStream.Position = iCurrentPos
                                End If
                            Next

                            ' Calculate the checksum 
                            If (True) Then
                                mStream.Position = iPostChecksumPos

                                iChecksum = 0
                                While (mStream.Position < mStream.Length)
                                    iChecksum = (iChecksum * 101) + mStream.ReadByte()
                                End While

                                mStream.Position = 0

                                ' Go back and set checksum
                                mBinReader.Write(iChecksum) '[Checksum:Int32] 
                            End If

                            mStream.Position = 0

                            mStream.CopyTo(mFileStream)
                        End Using
                    End Using
                End Using
            End SyncLock
        End Sub

        Class ClassBitWriter
            Private g_mStream As IO.Stream
            Private g_iCurrentByte As Byte = 0
            Private g_iBitIndex As Integer = 0
            Private g_iTotalByteCount As Integer = 0

            Sub New(_Stream As IO.Stream)
                g_mStream = _Stream
            End Sub

            Public Sub WriteBit(iValue As Byte)
                If (iValue > 0) Then
                    g_iCurrentByte = g_iCurrentByte Or CByte(1 << g_iBitIndex)
                End If

                g_iBitIndex += 1

                If (g_iBitIndex = 8) Then
                    g_mStream.WriteByte(g_iCurrentByte)
                    g_iTotalByteCount += 1
                    g_iCurrentByte = 0
                    g_iBitIndex = 0
                End If
            End Sub

            Public Sub Flush()
                If (g_iBitIndex > 0) Then
                    g_mStream.WriteByte(g_iCurrentByte)
                    g_iTotalByteCount += 1
                    g_iCurrentByte = 0
                    g_iBitIndex = 0
                End If
            End Sub

            ReadOnly Property m_TotalByteCount As Integer
                Get
                    Return g_iTotalByteCount
                End Get
            End Property
        End Class

        Class ClassBitReader
            Private g_mStream As IO.Stream
            Private g_iTotalByteCount As Integer = 0

            Sub New(_Stream As IO.Stream)
                g_mStream = _Stream
            End Sub

            Public Function ReadBit() As Byte()
                Dim iByteSize = 8
                Dim iCompressedByte As Byte = CByte(g_mStream.ReadByte)
                Dim iByte(iByteSize - 1) As Byte

                For i = 0 To iByte.Length - 1
                    If ((iCompressedByte And (1 << i)) = (1 << i)) Then
                        iByte(i) = 1
                    Else
                        iByte(i) = 0
                    End If
                Next

                g_iTotalByteCount += 1

                Return iByte
            End Function

            ReadOnly Property m_TotalByteCount As Integer
                Get
                    Return g_iTotalByteCount
                End Get
            End Property
        End Class
    End Class

    Class ClassHelpers
        Class ClassImage
            Public Shared Function CalculateImageQualityScore(mImage As Bitmap) As Double
                Dim sharpness As Double = CalculateEdgeSharpness(mImage)
                Dim blockiness As Double = CalculateBlockiness(mImage)
                Dim variance As Double = CalculateColorVariance(mImage)

                ' Sharpness and variance should be HIGH, blockiness should be LOW
                Dim qualityScore As Double = (sharpness * 0.5) + (variance * 0.3) - (blockiness * 0.2)
                Return qualityScore
            End Function

            Public Shared Function CalculateEdgeSharpness(mImage As Bitmap) As Double
                Dim iTotalEdgeStength As Double = 0
                Dim iPixelCount As Integer = 0

                For iX = 1 To mImage.Width - 2
                    For iY = 1 To mImage.Height - 2
                        Dim mColor As Color = mImage.GetPixel(iX, iY)

                        Dim mPixUp As Color = mImage.GetPixel(iX, iY - 1)
                        Dim mPixDown As Color = mImage.GetPixel(iX, iY + 1)
                        Dim mPixLeft As Color = mImage.GetPixel(iX - 1, iY)
                        Dim mPixRight As Color = mImage.GetPixel(iX + 1, iY)

                        Dim iGradX As Integer = Math.Abs(mColor.R - mPixLeft.R) + Math.Abs(mColor.R - mPixRight.R)
                        Dim iGradY As Integer = Math.Abs(mColor.R - mPixUp.R) + Math.Abs(mColor.R - mPixDown.R)
                        Dim iEdgeStrength As Double = Math.Sqrt(iGradX ^ 2 + iGradY ^ 2)

                        iTotalEdgeStength += iEdgeStrength
                        iPixelCount += 1
                    Next
                Next

                Return (iTotalEdgeStength / iPixelCount)
            End Function

            Public Shared Function CalculateBlockiness(mImage As Bitmap) As Double
                Dim iBlockScore As Double = 0
                Dim iSampleCount As Integer = 0

                For iX = 0 To mImage.Width - 9 Step 8
                    For iY = 0 To mImage.Height - 9 Step 8
                        Dim iHorEdge As Integer = Math.Abs(mImage.GetPixel(iX + 7, iY).R - mImage.GetPixel(iX + 8, iY).R)
                        Dim iVerEdge As Integer = Math.Abs(mImage.GetPixel(iX, iY + 7).R - mImage.GetPixel(iX, iY + 8).R)

                        iBlockScore += (iHorEdge + iVerEdge)
                        iSampleCount += 1
                    Next
                Next

                Return (iBlockScore / iSampleCount)
            End Function

            Public Shared Function CalculateColorVariance(mImage As Bitmap) As Double
                Dim iTotalVariance As Double = 0
                Dim iAverageRed As Double = 0
                Dim iAverageGreen As Double = 0
                Dim iAverageBlue As Double = 0
                Dim iTotalPixelCount As Integer = (mImage.Width * mImage.Height)

                For iX = 0 To mImage.Width - 1
                    For iY = 0 To mImage.Height - 1
                        Dim mColor As Color = mImage.GetPixel(iX, iY)

                        iAverageRed += mColor.R
                        iAverageGreen += mColor.G
                        iAverageBlue += mColor.B
                    Next
                Next

                iAverageRed /= iTotalPixelCount
                iAverageGreen /= iTotalPixelCount
                iAverageBlue /= iTotalPixelCount

                For iX = 0 To mImage.Width - 1
                    For iY = 0 To mImage.Height - 1
                        Dim mColor As Color = mImage.GetPixel(iX, iY)

                        iTotalVariance +=
                            (mColor.R - iAverageRed) ^ 2 +
                            (mColor.G - iAverageGreen) ^ 2 +
                            (mColor.B - iAverageBlue) ^ 2
                    Next
                Next

                Return (iTotalVariance / iTotalPixelCount)
            End Function

        End Class

        Class ClassFormating
            Public Shared Function FormatBytes(lBytes As Double) As String
                Try
                    Dim aPosForm() As String = {"Bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB"}
                    For i = aPosForm.Length - 1 To 0 Step -1
                        If lBytes > 1024 ^ i Then
                            lBytes = lBytes / (1024 ^ i)
                            Return lBytes.ToString("0.00") & " " & aPosForm(i)
                        End If
                    Next
                Catch ex As Exception
                End Try

                Return lBytes.ToString("N") & " Bytes"
            End Function
        End Class

        Class ClassTreeNodes
            Public Shared Sub CompactNodeCollection(mNodes As TreeNodeCollection)
                If (mNodes.Count < 1) Then
                    Return
                End If

                Dim mAllNodes As New List(Of TreeNode)
                For Each node As TreeNode In mNodes
                    mAllNodes.Add(node)
                Next

                For i = 0 To mAllNodes.Count - 1
                    Dim mCurrentNode As TreeNode = mAllNodes(i)

                    If (mCurrentNode Is Nothing) Then
                        Continue For
                    End If

                    ' If we are the only parents node, ignore
                    If (mCurrentNode.Parent IsNot Nothing AndAlso mCurrentNode.Parent.Nodes.Count = 1) Then
                        Continue For
                    End If

                    Dim mRootNode As TreeNode = GetRootNode(mCurrentNode)
                    If (mRootNode Is Nothing) Then
                        Continue For
                    End If

                    Dim mFoundNodes As New List(Of TreeNode)
                    FindNodesByName(mRootNode, mCurrentNode.Name, mFoundNodes)

                    ' Skep when none or itself is found
                    If (mFoundNodes.Count <= 1) Then
                        Continue For
                    End If

                    Dim mTargetNode As TreeNode = Nothing
                    For Each mFoundNode As TreeNode In mFoundNodes
                        If (mFoundNode Is mCurrentNode) Then
                            Continue For
                        End If

                        ' Avoid circular references
                        If (IsAncestorOf(mCurrentNode, mFoundNode)) Then
                            Continue For
                        End If

                        mTargetNode = mFoundNode
                        Exit For
                    Next

                    If (mTargetNode Is Nothing) Then
                        Continue For
                    End If

                    Dim mNodesToMove As New List(Of TreeNode)
                    For Each mNode As TreeNode In mCurrentNode.Nodes
                        mNodesToMove.Add(mNode)
                    Next

                    For Each mNode As TreeNode In mNodesToMove
                        mNode.Remove()
                        mTargetNode.Nodes.Add(mNode)
                    Next

                    mCurrentNode.Remove()
                Next

                For Each mNode As TreeNode In mNodes
                    If (mNode Is Nothing) Then
                        Continue For
                    End If

                    If (mNode.Nodes.Count < 1) Then
                        Continue For
                    End If

                    CompactNodeCollection(mNode.Nodes)
                Next
            End Sub

            Public Shared Function GetRootNode(mNode As TreeNode) As TreeNode
                If (mNode Is Nothing) Then
                    Return Nothing
                End If

                Dim mCurrentNode As TreeNode = mNode

                While (mCurrentNode.Parent IsNot Nothing)
                    mCurrentNode = mCurrentNode.Parent
                End While

                Return mCurrentNode
            End Function

            Public Shared Function IsAncestorOf(mAncestor As TreeNode, mDescendant As TreeNode) As Boolean
                Dim mCurrentNode As TreeNode = mDescendant.Parent

                While (mCurrentNode IsNot Nothing)
                    If (mCurrentNode Is mAncestor) Then
                        Return True
                    End If

                    mCurrentNode = mCurrentNode.Parent
                End While

                Return False
            End Function

            Public Shared Sub FindNodesByName(mRootNode As TreeNode, sName As String, mFoundNodes As List(Of TreeNode))
                If (mRootNode Is Nothing) Then
                    Return
                End If

                If (mRootNode.Name = sName) Then
                    mFoundNodes.Add(mRootNode)
                End If

                For Each mNode As TreeNode In mRootNode.Nodes
                    FindNodesByName(mNode, sName, mFoundNodes)
                Next
            End Sub

            Public Shared Sub GetNodeChildren(mCurrentNode As TreeNode, mFoundNodes As List(Of TreeNode))
                If (mCurrentNode Is Nothing) Then
                    Return
                End If

                mFoundNodes.Add(mCurrentNode)

                For Each mNode As TreeNode In mCurrentNode.Nodes
                    GetNodeChildren(mNode, mFoundNodes)
                Next
            End Sub

            Public Shared Sub SortNodeCollection(mNodes As TreeNodeCollection)
                If (mNodes.Count < 1) Then
                    Return
                End If

                Dim mSortedNodes As New List(Of ClassImageTreeNode)
                For Each mNode As ClassImageTreeNode In mNodes
                    mSortedNodes.Add(mNode)
                Next

                mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                      Return y.m_ImageInfo.iDifference.CompareTo(x.m_ImageInfo.iDifference)
                                  End Function)

                mNodes.Clear()
                For Each mNode As ClassImageTreeNode In mSortedNodes
                    mNodes.Add(mNode)

                    SortNodeCollection(mNode.Nodes)
                Next
            End Sub

        End Class
    End Class

    Private Sub FormMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        CleanUp()
    End Sub

    Private Sub CleanUp()
        RemoveHandler ClassTreeViewColumns_Images.m_TreeView.AfterSelect, AddressOf TreeView_AfterNode
        RemoveHandler ClassTreeViewColumns_Images.m_TreeView.NodeMouseDoubleClick, AddressOf TreeView_NodeMouseDoubleClick

        For Each mThread In g_mImageQualityThreads
            SyncLock mThread.Key
                mThread.Value.Abort()
            End SyncLock
        Next
        For Each mThread In g_mImageQualityThreads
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

        Dim mHasher As New ClassScanner.ClassHasherVideoGdi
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
End Class
