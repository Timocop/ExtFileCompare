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

        Public Shared Function CalculateImageQualityScore(mImage As Bitmap) As Double
            Dim sharpness As Double = CalculateEdgeSharpness(mImage)
            Dim blockiness As Double = CalculateBlockiness(mImage)
            Dim variance As Double = CalculateColorVariance(mImage)

            ' Sharpness and variance should be HIGH, blockiness should be LOW
            Dim qualityScore As Double = (sharpness * 0.5) + (variance * 0.3) - (blockiness * 0.2)
            Return qualityScore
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