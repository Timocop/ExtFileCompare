Public Class ClassHelpers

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

    Class ClassImage
        Public Shared g_mGdiLock As New Object

        Public Shared Function CalculateBlockiness(mImage As Bitmap) As Double
            Dim iBlockScore As Double = 0
            Dim iSampleCount As Integer = 0

            For iY As Integer = 0 To mImage.Height - 9 Step 8
                For iX As Integer = 0 To mImage.Width - 9 Step 8
                    Dim mLeftTop As Color = mImage.GetPixel(iX + 7, iY + 7)
                    Dim mRightTop As Color = mImage.GetPixel(iX + 8, iY + 7)
                    Dim mLeftBot As Color = mImage.GetPixel(iX + 7, iY + 8)
                    Dim mRightBot As Color = mImage.GetPixel(iX + 8, iY + 8)

                    Dim mLumLeftTop As Double = 0.299 * mLeftTop.R + 0.587 * mLeftTop.G + 0.114 * mLeftTop.B
                    Dim mLumRightTop As Double = 0.299 * mRightTop.R + 0.587 * mRightTop.G + 0.114 * mRightTop.B
                    Dim mLumLeftBot As Double = 0.299 * mLeftBot.R + 0.587 * mLeftBot.G + 0.114 * mLeftBot.B
                    Dim mLumRightBot As Double = 0.299 * mRightBot.R + 0.587 * mRightBot.G + 0.114 * mRightBot.B

                    Dim iHorEdge As Double = Math.Abs(mLumLeftTop - mLumRightTop)
                    Dim iVerEdge As Double = Math.Abs(mLumLeftBot - mLumRightBot)

                    iBlockScore += (iHorEdge + iVerEdge)
                    iSampleCount += 1
                Next
            Next

            Return If(iSampleCount > 0, iBlockScore / iSampleCount, 0)
        End Function

        Public Shared Function CalculateColorVariance(mImage As Bitmap) As Double
            Dim iTotalLum As Double = 0
            Dim iTotalPixelCount As Integer = (mImage.Width * mImage.Height)

            For iX = 0 To mImage.Width - 1
                For iY = 0 To mImage.Height - 1
                    Dim mColor As Color = mImage.GetPixel(iX, iY)
                    Dim iLum As Double = 0.299 * mColor.R + 0.587 * mColor.G + 0.114 * mColor.B

                    iTotalLum += iLum
                Next
            Next

            Dim iAvgLum As Double = iTotalLum / iTotalPixelCount

            Dim iTotalVariance As Double = 0
            For iX = 0 To mImage.Width - 1
                For iY = 0 To mImage.Height - 1
                    Dim mColor As Color = mImage.GetPixel(iX, iY)
                    Dim iLum As Double = 0.299 * mColor.R + 0.587 * mColor.G + 0.114 * mColor.B

                    iTotalVariance += (iLum - iAvgLum) ^ 2
                Next
            Next

            Return iTotalVariance / iTotalPixelCount
        End Function

        Public Shared Function CalculateEdgeSharpness(mImage As Bitmap) As Double
            Dim iTotalEdgeStrength As Double = 0
            Dim iPixelCount As Integer = 0

            For iY = 1 To mImage.Height - 2
                For iX = 1 To mImage.Width - 2
                    Dim mCenter As Color = mImage.GetPixel(iX, iY)
                    Dim mUp As Color = mImage.GetPixel(iX, iY - 1)
                    Dim mDown As Color = mImage.GetPixel(iX, iY + 1)
                    Dim mLeft As Color = mImage.GetPixel(iX - 1, iY)
                    Dim mRight As Color = mImage.GetPixel(iX + 1, iY)

                    Dim mLumCenter As Double = 0.299 * mCenter.R + 0.587 * mCenter.G + 0.114 * mCenter.B
                    Dim mLumUp As Double = 0.299 * mUp.R + 0.587 * mUp.G + 0.114 * mUp.B
                    Dim mLumDown As Double = 0.299 * mDown.R + 0.587 * mDown.G + 0.114 * mDown.B
                    Dim mLumLeft As Double = 0.299 * mLeft.R + 0.587 * mLeft.G + 0.114 * mLeft.B
                    Dim mLumRight As Double = 0.299 * mRight.R + 0.587 * mRight.G + 0.114 * mRight.B

                    Dim iLumX As Double = mLumRight - mLumLeft
                    Dim iLumY As Double = mLumDown - mLumUp

                    Dim iEdgeStrength As Double = Math.Sqrt(iLumX * iLumX + iLumY * iLumY)

                    iTotalEdgeStrength += iEdgeStrength
                    iPixelCount += 1
                Next
            Next

            Return If(iPixelCount > 0, iTotalEdgeStrength / iPixelCount, 0)
        End Function

        Public Shared Function CalculateImageQualityScore(mImage As Bitmap) As Double
            Dim iSharpness As Double = CalculateEdgeSharpness(mImage)
            Dim iBlockiness As Double = CalculateBlockiness(mImage)
            Dim iVariance As Double = CalculateColorVariance(mImage)

            Dim iNormSharpness As Double = iSharpness / 255.0
            Dim iNormBlockiness As Double = iBlockiness / 255.0
            Dim iNormVariance As Double = Math.Sqrt(iVariance) / 255.0

            Dim iQualityScore As Double = (iNormSharpness * 0.4) + (iNormVariance * 0.4) - (iNormBlockiness * 0.2)

            Return Math.Max(0, Math.Min(1, iQualityScore))
        End Function

    End Class

    Class ClassStream

        Class ClassBitReader
            Private g_iTotalByteCount As Integer = 0
            Private g_mStream As IO.Stream

            Sub New(_Stream As IO.Stream)
                g_mStream = _Stream
            End Sub

            ReadOnly Property m_TotalByteCount As Integer
                Get
                    Return g_iTotalByteCount
                End Get
            End Property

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

        End Class

        Class ClassBitWriter
            Private g_iBitIndex As Integer = 0
            Private g_iCurrentByte As Byte = 0
            Private g_iTotalByteCount As Integer = 0
            Private g_mStream As IO.Stream

            Sub New(_Stream As IO.Stream)
                g_mStream = _Stream
            End Sub

            ReadOnly Property m_TotalByteCount As Integer
                Get
                    Return g_iTotalByteCount
                End Get
            End Property

            Public Sub Flush()
                If (g_iBitIndex > 0) Then
                    g_mStream.WriteByte(g_iCurrentByte)
                    g_iTotalByteCount += 1
                    g_iCurrentByte = 0
                    g_iBitIndex = 0
                End If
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

        End Class

    End Class

    Class ClassTreeNodes

        Structure STRUC_SORT_BY_TYPE

            Enum ENUM_SORT_BY
                FILENAME_A
                FILENAME_Z
                FILESIZE_A
                FILESIZE_Z
                FILEDATE_A
                FILEDATE_Z

                FILECOMBSIZE_A
                FILECOMBSIZE_Z
                FILECOMBDATE_A
                FILECOMBDATE_Z
                FILECOMBDIFF_A
                FILECOMPDIFF_Z
            End Enum

            Dim iSortBy As ENUM_SORT_BY

            Sub New(_SortBy As ENUM_SORT_BY)
                iSortBy = _SortBy
            End Sub

            Public Overrides Function ToString() As String
                Select Case (iSortBy)
                    Case ENUM_SORT_BY.FILENAME_A
                        Return "Sort: Root File Name A-Z"
                    Case ENUM_SORT_BY.FILENAME_Z
                        Return "Sort: Root File Name Z-A"
                    Case ENUM_SORT_BY.FILESIZE_A
                        Return "Sort: Root File Size A-Z"
                    Case ENUM_SORT_BY.FILESIZE_Z
                        Return "Sort: Root File Size Z-A"
                    Case ENUM_SORT_BY.FILEDATE_A
                        Return "Sort: Root File Date A-Z"
                    Case ENUM_SORT_BY.FILEDATE_Z
                        Return "Sort: Root File Date Z-A"

                    Case ENUM_SORT_BY.FILECOMBSIZE_A
                        Return "Sort: Combined File Size A-Z"
                    Case ENUM_SORT_BY.FILECOMBSIZE_Z
                        Return "Sort: Combined File Size Z-A"
                    Case ENUM_SORT_BY.FILECOMBDATE_A
                        Return "Sort: Combined File Date A-Z"
                    Case ENUM_SORT_BY.FILECOMBDATE_Z
                        Return "Sort: Combined File Date Z-A"
                    Case ENUM_SORT_BY.FILECOMBDIFF_A
                        Return "Sort: Combined File Difference A-Z"
                    Case ENUM_SORT_BY.FILECOMPDIFF_Z
                        Return "Sort: Combined File Difference Z-A"
                End Select

                Return "Unknown"
            End Function

        End Structure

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

        Public Shared Sub SortNodeCollection(mNodes As TreeNodeCollection, mSortBy As STRUC_SORT_BY_TYPE, bIsRoot As Boolean)
            If (mNodes.Count < 1) Then
                Return
            End If

            Dim mSortedNodes As New List(Of ClassImageTreeNode)
            For Each mNode As ClassImageTreeNode In mNodes
                mSortedNodes.Add(mNode)
            Next

            If (bIsRoot) Then
                Select Case (mSortBy.iSortBy)
                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILENAME_A
                        mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                              Return x.m_ImageInfo.sFile.CompareTo(y.m_ImageInfo.sFile)
                                          End Function)

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILENAME_Z
                        mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                              Return -x.m_ImageInfo.sFile.CompareTo(y.m_ImageInfo.sFile)
                                          End Function)

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILESIZE_A
                        mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                              Return x.m_ImageInfo.iFileSize.CompareTo(y.m_ImageInfo.iFileSize)
                                          End Function)

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILESIZE_Z
                        mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                              Return -x.m_ImageInfo.iFileSize.CompareTo(y.m_ImageInfo.iFileSize)
                                          End Function)

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILEDATE_A
                        mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                              Return x.m_ImageInfo.mFileEditedDate.CompareTo(y.m_ImageInfo.mFileEditedDate)
                                          End Function)

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILEDATE_Z
                        mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                              Return -x.m_ImageInfo.mFileEditedDate.CompareTo(y.m_ImageInfo.mFileEditedDate)
                                          End Function)

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBSIZE_A, STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBSIZE_Z
                        Dim mNodeSizes As New Dictionary(Of ClassImageTreeNode, Double)

                        For Each mItem In mSortedNodes
                            Dim iSize As Double

                            If (mSortBy.iSortBy = STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBSIZE_A) Then
                                iSize = mItem.m_ImageInfo.iFileSize
                                GetNodesSizesRange(mItem.Nodes, iSize, True)
                            Else
                                iSize = mItem.m_ImageInfo.iFileSize
                                GetNodesSizesRange(mItem.Nodes, iSize, False)
                            End If

                            mNodeSizes(mItem) = iSize
                        Next

                        If (mSortBy.iSortBy = STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBSIZE_A) Then
                            mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                                  Return mNodeSizes(x).CompareTo(mNodeSizes(y))
                                              End Function)
                        Else
                            mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                                  Return -mNodeSizes(x).CompareTo(mNodeSizes(y))
                                              End Function)
                        End If

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDATE_A, STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDATE_Z
                        Dim mNodeDates As New Dictionary(Of ClassImageTreeNode, Date)

                        For Each mItem In mSortedNodes
                            Dim mDate As Date

                            If (mSortBy.iSortBy = STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDATE_A) Then
                                mDate = mItem.m_ImageInfo.mFileEditedDate
                                GetNodesDatesRange(mItem.Nodes, mDate, True)
                            Else
                                mDate = mItem.m_ImageInfo.mFileEditedDate
                                GetNodesDatesRange(mItem.Nodes, mDate, False)
                            End If

                            mNodeDates(mItem) = mDate
                        Next

                        If (mSortBy.iSortBy = STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDATE_A) Then
                            mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                                  Return mNodeDates(x).CompareTo(mNodeDates(y))
                                              End Function)
                        Else
                            mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                                  Return -mNodeDates(x).CompareTo(mNodeDates(y))
                                              End Function)
                        End If

                    Case STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDIFF_A, STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMPDIFF_Z
                        Dim mNodeDiffs As New Dictionary(Of ClassImageTreeNode, Double)

                        For Each mItem In mSortedNodes
                            Dim mDiff As Double

                            If (mSortBy.iSortBy = STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDATE_A) Then
                                mDiff = Double.MinValue
                                GetNodesScoreRange(mItem.Nodes, mDiff, True)
                            Else
                                mDiff = Double.MinValue
                                GetNodesScoreRange(mItem.Nodes, mDiff, False)
                            End If

                            mNodeDiffs(mItem) = mDiff
                        Next

                        If (mSortBy.iSortBy = STRUC_SORT_BY_TYPE.ENUM_SORT_BY.FILECOMBDIFF_A) Then
                            mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                                  Return mNodeDiffs(x).CompareTo(mNodeDiffs(y))
                                              End Function)
                        Else
                            mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                                  Return -mNodeDiffs(x).CompareTo(mNodeDiffs(y))
                                              End Function)
                        End If
                End Select
            Else
                mSortedNodes.Sort(Function(x As ClassImageTreeNode, y As ClassImageTreeNode)
                                      Return y.m_ImageInfo.iDifference.CompareTo(x.m_ImageInfo.iDifference)
                                  End Function)
            End If

            mNodes.Clear()
            For Each mNode As ClassImageTreeNode In mSortedNodes
                mNodes.Add(mNode)

                SortNodeCollection(mNode.Nodes, mSortBy, False)
            Next
        End Sub

        Private Shared Sub GetNodesDatesRange(mNodes As TreeNodeCollection, ByRef mDate As Date, bMax As Boolean)
            If (mNodes Is Nothing) Then
                Return
            End If

            For Each mNode As ClassImageTreeNode In mNodes
                If (bMax) Then
                    If (mDate = Date.MinValue OrElse mDate = Date.MaxValue OrElse
                        mNode.m_ImageInfo.mFileEditedDate > mDate) Then

                        mDate = mNode.m_ImageInfo.mFileEditedDate
                    End If
                Else
                    If (mDate = Date.MinValue OrElse mDate = Date.MaxValue OrElse
                        mNode.m_ImageInfo.mFileEditedDate < mDate) Then

                        mDate = mNode.m_ImageInfo.mFileEditedDate
                    End If
                End If
            Next

            For Each mNode As ClassImageTreeNode In mNodes
                GetNodesDatesRange(mNode.Nodes, mDate, bMax)
            Next
        End Sub

        Private Shared Sub GetNodesScoreRange(mNodes As TreeNodeCollection, ByRef iDiff As Double, bMax As Boolean)
            If (mNodes Is Nothing) Then
                Return
            End If

            For Each mNode As ClassImageTreeNode In mNodes
                If (bMax) Then
                    If (iDiff = Double.MinValue OrElse iDiff = Double.MaxValue OrElse
                        mNode.m_ImageInfo.iDifference > iDiff) Then

                        iDiff = mNode.m_ImageInfo.iDifference
                    End If
                Else
                    If (iDiff = Double.MinValue OrElse iDiff = Double.MaxValue OrElse
                        mNode.m_ImageInfo.iDifference < iDiff) Then

                        iDiff = mNode.m_ImageInfo.iDifference
                    End If
                End If
            Next

            For Each mNode As ClassImageTreeNode In mNodes
                GetNodesScoreRange(mNode.Nodes, iDiff, bMax)
            Next
        End Sub

        Private Shared Sub GetNodesSizesRange(mNodes As TreeNodeCollection, ByRef iSize As Double, bMax As Boolean)
            If (mNodes Is Nothing) Then
                Return
            End If

            For Each mNode As ClassImageTreeNode In mNodes
                If (bMax) Then
                    If (iSize = Double.MinValue OrElse iSize = Double.MaxValue OrElse
                        mNode.m_ImageInfo.iFileSize > iSize) Then

                        iSize = mNode.m_ImageInfo.iFileSize
                    End If
                Else
                    If (iSize = Double.MinValue OrElse iSize = Double.MaxValue OrElse
                        mNode.m_ImageInfo.iFileSize < iSize) Then

                        iSize = mNode.m_ImageInfo.iFileSize
                    End If
                End If
            Next

            For Each mNode As ClassImageTreeNode In mNodes
                GetNodesSizesRange(mNode.Nodes, iSize, bMax)
            Next
        End Sub

    End Class

End Class
