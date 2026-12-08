Public Class ClassScanner

    Enum ENUM_HASHING_METHOD
        GDI
        MAGICK
        SKIA

        SHA256
        VIDEO_GDI

        __MAX
    End Enum

    Structure STRUC_IMAGE_INFO
        Dim bIsValid As Boolean
        Dim iDifference As Double
        Dim iFileSize As Double
        Dim iHash As Byte()
        Dim mFileEditedDate As Date
        Dim sFile As String

        Sub New(_File As String, _Difference As Double, _FileSize As Double, _FileEditedDate As Date, _Hash As Byte())
            sFile = _File
            iDifference = _Difference
            iFileSize = _FileSize
            mFileEditedDate = _FileEditedDate

            iHash = _Hash

            bIsValid = True
        End Sub

    End Structure

    Public Const HASH_CACHE_VERSION As Integer = 1
    Private g_bHashCacheChanged As Boolean = False
    Private g_fFormMain As FormMain
    Private g_mHashCache As New Dictionary(Of String, Byte())(StringComparer.InvariantCultureIgnoreCase)
    Private g_mHashCacheLock As New Object
    Private g_mScannerThread As Threading.Thread = Nothing

    Private g_mThreadLock As New Object

    Public Sub New(_FormMain As FormMain,
                   _Directory As String,
                   _IncludeSubDirectories As Boolean,
                   _MaxImageDiff As Integer,
                   _Threads As Integer,
                   _ThumbSize As Integer,
                   _HashingMethod As ENUM_HASHING_METHOD,
                   _HighQualityHashing As Boolean,
                   _UseCaching As Boolean,
                   _MaxFileSize As Long,
                   _SortBy As ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE)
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
        m_SortBy = _SortBy
    End Sub

    ReadOnly Property m_Scanning As Boolean
        Get
            Return (g_mScannerThread IsNot Nothing AndAlso g_mScannerThread.IsAlive)
        End Get
    End Property

    Property m_Directory As String
    Property m_HashingMethod As ENUM_HASHING_METHOD
    Property m_HighQualityHashing As Boolean
    Property m_IncludeSubDirectories As Boolean
    Property m_MaxFileSize As Long
    Property m_MaxImageDiff As Integer
    Property m_SortBy As ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE
    Property m_Threads As Integer
    Property m_ThumbSize As Integer
    Property m_UseCaching As Boolean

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

    Public Sub Abort()
        If (m_Scanning) Then
            g_mScannerThread.Abort()
        End If
    End Sub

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

            Dim sDirectory As String = m_Directory & "\"

            For Each mItem In g_mHashCache
                Dim sFileDirectory As String = IO.Path.GetDirectoryName(mItem.Key) & "\"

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

    Public Sub Join()
        If (m_Scanning) Then
            g_mScannerThread.Join()
        End If
    End Sub

    Public Sub Start()
        If (m_Scanning) Then
            Return
        End If

        g_mScannerThread = New Threading.Thread(AddressOf ThreadMainScanner)
        g_mScannerThread.IsBackground = True
        g_mScannerThread.Start()
    End Sub

    Private Sub GetFiles(sDirectory As String, bTopOnly As Boolean, mFilesList As List(Of String))
        Try
            Dim sFiles As String() = IO.Directory.GetFiles(sDirectory)

            mFilesList.AddRange(sFiles)
        Catch ex As Threading.ThreadAbortException
            Throw
        Catch ex As Exception
        End Try

        If (bTopOnly) Then
            Return
        End If

        Try
            Dim sNextDirectories As String() = IO.Directory.GetDirectories(sDirectory)

            For Each sNextDirectory As String In sNextDirectories
                GetFiles(sNextDirectory, bTopOnly, mFilesList)
            Next
        Catch ex As Threading.ThreadAbortException
            Throw
        Catch ex As Exception
        End Try
    End Sub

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
                            Dim mBitReader As New ClassHelpers.ClassStream.ClassBitReader(mStream)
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
                            Dim mBitWriter As New ClassHelpers.ClassStream.ClassBitWriter(mStream)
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
            Dim mSortBy As ClassHelpers.ClassTreeNodes.STRUC_SORT_BY_TYPE = m_SortBy

            g_fFormMain.BeginInvoke(Sub() g_fFormMain.Button_Select.Text = "Abort")

            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = "Searching files...")
            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Minimum = 0)
            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Maximum = 100)
            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Value = 0)

            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Visible = True)
            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Visible = True)

            Dim mFiles As New List(Of String)
            GetFiles(sDirectory, Not bIncludeSubDirectories, mFiles)
            Dim iFileCount = mFiles.Count

            Dim mImagePairs As New Dictionary(Of String, Dictionary(Of String, STRUC_IMAGE_INFO))(StringComparison.InvariantCultureIgnoreCase)
            Dim mThreads As New List(Of KeyValuePair(Of Object, Threading.Thread))
            Dim mFilesQueue As New Queue(Of String)
            Dim mThreadData As New Dictionary(Of String, Object)

            Dim mTimeTaken As New Stopwatch
            mTimeTaken.Start()

            Try
                If (iFileCount > 0) Then
                    g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Maximum = iFileCount)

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

                        For i = 0 To iFileCount - 1
                            mFilesQueue.Enqueue(mFiles(i))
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

                                Dim mTimeLeft As New TimeSpan(0, 0, CInt((iFileCount - iFiles) / Math.Max(iFilesPerSec, 1)))

                                While (mLastFilesPerSec.Count > 30)
                                    mLastFilesPerSec.Dequeue()
                                End While

                                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripProgressBar_Progress.Value = iFiles)
                                g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = String.Format("{0} files {1}/{2} - {3}/s - {4} left - {5}%...",
                                                                                                                             If(j = 0, "Hashing", "Comparing"),
                                                                                                                             iFiles,
                                                                                                                             iFileCount,
                                                                                                                             CInt(iFilesPerSec),
                                                                                                                             mTimeLeft.ToString,
                                                                                                                             CInt(Math.Floor((iFiles / iFileCount) * 100))))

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

            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = "Preparing list...")

            ' Get failed files to display later
            Dim mFailedFiles As New List(Of ListViewItem)
            For Each sFile As String In mFiles
                If (m_HashCache(sFile).Length > 0) Then
                    Continue For
                End If

                mFailedFiles.Add(New ListViewItem(New String() {sFile}))
            Next

            g_fFormMain.BeginInvoke(Sub()
                                        g_fFormMain.ClassListViewEx_FailedFiles.Items.Clear()

                                        g_fFormMain.ClassListViewEx_FailedFiles.Items.AddRange(mFailedFiles.ToArray)
                                    End Sub)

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
                                                    "",
                                                    "",
                                                    "",
                                                    "", "", "", "", "", "", "", ""}
                mRootTreeNode.m_ImageInfo = mRootFileItem

                For i = 1 To mInfoItem.Value.Values.Count - 1
                    Dim mSubFileItem = mInfoItem.Value.Values(i)

                    Dim mSubTreeNode As New ClassImageTreeNode
                    mSubTreeNode.Name = mSubFileItem.sFile.ToLowerInvariant
                    mSubTreeNode.Tag = New String() {
                                                    mSubFileItem.sFile,
                                                    String.Format("{0} %", CStr(Math.Floor(mSubFileItem.iDifference * 100))),
                                                    ClassHelpers.ClassFormating.FormatBytes(mSubFileItem.iFileSize),
                                                    "",
                                                    "",
                                                    "",
                                                    "", "", "", "", "", "", "", ""}
                    mSubTreeNode.m_ImageInfo = mSubFileItem

                    mRootTreeNode.Nodes.Add(mSubTreeNode)
                Next

                mRootNodeCollection.Nodes.Add(mRootTreeNode)
            Next

            ClassHelpers.ClassTreeNodes.CompactNodeCollection(mRootNodeCollection.Nodes)
            ClassHelpers.ClassTreeNodes.SortNodeCollection(mRootNodeCollection.Nodes, m_SortBy, True)

            g_fFormMain.BeginInvoke(Sub() g_fFormMain.ToolStripStatusLabel_Progress.Text = "Populating list...")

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
                                    Dim mHasher As New ClassHasher.ClassSkia
                                    If (Not mHasher.IsSupported(sFileA)) Then
                                        Continue While
                                    End If
                                End SyncLock

                            Case ENUM_HASHING_METHOD.MAGICK
                                SyncLock mSafeRegionLock
                                    Dim mHasher As New ClassHasher.ClassMagick
                                    If (Not mHasher.IsSupported(sFileA)) Then
                                        Continue While
                                    End If
                                End SyncLock

                            Case ENUM_HASHING_METHOD.GDI
                                SyncLock mSafeRegionLock
                                    Dim mHasher As New ClassHasher.ClassGdi
                                    If (Not mHasher.IsSupported(sFileA)) Then
                                        Continue While
                                    End If
                                End SyncLock

                            Case ENUM_HASHING_METHOD.SHA256
                                        ' Always supported

                            Case ENUM_HASHING_METHOD.VIDEO_GDI
                                SyncLock mSafeRegionLock
                                    Dim mHasher As New ClassHasher.ClassVideoGdi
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
                                    Dim mHasher As New ClassHasher.ClassSkia
                                    m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                End SyncLock

                            Case ENUM_HASHING_METHOD.MAGICK
                                SyncLock mSafeRegionLock
                                    Dim mHasher As New ClassHasher.ClassMagick
                                    m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                End SyncLock

                            Case ENUM_HASHING_METHOD.GDI
                                SyncLock mSafeRegionLock
                                    Dim mHasher As New ClassHasher.ClassGdi
                                    m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                End SyncLock

                            Case ENUM_HASHING_METHOD.SHA256
                                SyncLock mSafeRegionLock
                                    Dim mHasher As New ClassHasher.ClassSHA256
                                    m_HashCache(sFileA) = mHasher.GetHash(sFileA, CUInt(iThumbSize), m_HighQualityHashing)
                                End SyncLock

                            Case ENUM_HASHING_METHOD.VIDEO_GDI
                                ' Dont use ClassHasherVideoGdi.GetHash() here.
                                ' Possible dead-lock when aborting the thread when FFmpeg is hanging.
                                Dim mHasher As New ClassHasher.ClassVideoGdi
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
                                            Dim mHasher As New ClassHasher.ClassSkia
                                            iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                        End SyncLock

                                    Case ENUM_HASHING_METHOD.MAGICK
                                        SyncLock mSafeRegionLock
                                            Dim mHasher As New ClassHasher.ClassMagick
                                            iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                        End SyncLock

                                    Case ENUM_HASHING_METHOD.GDI
                                        SyncLock mSafeRegionLock
                                            Dim mHasher As New ClassHasher.ClassGdi
                                            iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                        End SyncLock

                                    Case ENUM_HASHING_METHOD.SHA256
                                        SyncLock mSafeRegionLock
                                            Dim mHasher As New ClassHasher.ClassSHA256
                                            iAvgDiff = mHasher.GetSimilarity(iHashA, iHashB, iMaxThreshold)
                                        End SyncLock

                                    Case ENUM_HASHING_METHOD.VIDEO_GDI
                                        SyncLock mSafeRegionLock
                                            Dim mHasher As New ClassHasher.ClassVideoGdi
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
                                        mImagePairs(sFileA)(sFileA) = New STRUC_IMAGE_INFO(sFileA, 1.0, New IO.FileInfo(sFileA).Length, New IO.FileInfo(sFileA).LastWriteTime, iHashA)
                                    End If

                                    mImagePairs(sFileA)(sFileB) = New STRUC_IMAGE_INFO(sFileB, iAvgDiff, New IO.FileInfo(sFileB).Length, New IO.FileInfo(sFileB).LastWriteTime, iHashB)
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

End Class
