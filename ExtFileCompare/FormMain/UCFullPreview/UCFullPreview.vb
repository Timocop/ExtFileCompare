Public Class UCFullPreview
    Private g_mClassImageControl As ClassImageControl = Nothing

    Private g_mImages As New List(Of STRUC_IMAGE_INFO_ITEM)
    Private g_iImageIndex As Integer = 0

    Private g_bInit As Boolean = False

    Structure STRUC_IMAGE_INFO_ITEM
        Dim sFile As String
        Dim mImage As Image

        Sub New(_File As String, _Image As Image)
            sFile = _File
            mImage = New Bitmap(_Image)
        End Sub
    End Structure

    Public Sub New(_Images As STRUC_IMAGE_INFO_ITEM())
        g_mImages.AddRange(_Images)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        g_mClassImageControl = New ClassImageControl(SplitContainer1.Panel2)

        If (g_mImages.Count > 0) Then
            g_mClassImageControl.m_Image = g_mImages(0).mImage
            TextBox_File.Text = String.Format("({0}) - {1}", 0, g_mImages(0).sFile)
        End If
    End Sub

    Protected Overrides Sub SetVisibleCore(value As Boolean)
        MyBase.SetVisibleCore(value)

        If (Not value) Then
            Return
        End If

        If (g_bInit) Then
            Return
        End If

        g_bInit = True

        ' Load event firest too early for ClientSize properties
        g_mClassImageControl.FitZoom()
        g_mClassImageControl.CenterImage()
    End Sub

    Private Sub Button_Close_Click(sender As Object, e As EventArgs) Handles Button_Close.Click
        Me.Dispose()
    End Sub

    Private Sub Button_ImageSwitch_Click(sender As Object, e As EventArgs) Handles Button_ImageSwitch.Click
        If (g_mImages.Count < 1) Then
            g_mClassImageControl.m_Image = Nothing
            Return
        End If

        g_iImageIndex = (g_iImageIndex + 1) Mod g_mImages.Count

        g_mClassImageControl.m_Image = g_mImages(g_iImageIndex).mImage
        TextBox_File.Text = String.Format("({0}) - {1}", g_iImageIndex, g_mImages(g_iImageIndex).sFile)
    End Sub

    Private Sub Button_ImageFitView_Click(sender As Object, e As EventArgs) Handles Button_ImageFitView.Click
        g_mClassImageControl.FitZoom()
        g_mClassImageControl.CenterImage()
    End Sub

    Private Sub Cleanup()
        If (g_mClassImageControl IsNot Nothing) Then
            g_mClassImageControl.Dispose()
            g_mClassImageControl = Nothing
        End If
    End Sub

    Class ClassImageControl
        Implements IDisposable

        Private g_mPictureBox As PictureBox

        Public Sub New(_Parent As Control)
            g_mPictureBox = New PictureBox
            g_mPictureBox.Parent = _Parent
            g_mPictureBox.Anchor = AnchorStyles.None
            g_mPictureBox.BorderStyle = BorderStyle.FixedSingle

            AddHandler g_mPictureBox.MouseMove, AddressOf OnMoveImage
            AddHandler g_mPictureBox.MouseDown, AddressOf OnMoveImageBegin
            AddHandler g_mPictureBox.MouseUp, AddressOf OnMoveImageEnd
            AddHandler g_mPictureBox.Parent.MouseWheel, AddressOf OnZoomImage

            g_mPictureBox.Show()
        End Sub

        Property m_Image As Image
            Get
                Return g_mPictureBox.Image
            End Get
            Set(value As Image)
                g_mPictureBox.Image = value
            End Set
        End Property

        Public Sub CenterImage()
            If (g_mPictureBox Is Nothing OrElse g_mPictureBox.IsDisposed) Then
                Return
            End If

            g_mPictureBox.Location = New Point(CInt((g_mPictureBox.Parent.ClientSize.Width / 2) - (g_mPictureBox.Width / 2)),
                                                    CInt((g_mPictureBox.Parent.ClientSize.Height / 2) - (g_mPictureBox.Height / 2)))
        End Sub

        Public Sub AutosizeZoom()
            If (g_mPictureBox Is Nothing OrElse g_mPictureBox.IsDisposed) Then
                Return
            End If

            If (g_mPictureBox.Image Is Nothing) Then
                Return
            End If

            g_mPictureBox.SuspendLayout()
            Try
                g_mPictureBox.SizeMode = PictureBoxSizeMode.Zoom
                g_mPictureBox.Size = Squere(g_mPictureBox.Image.Size)
            Finally
                g_mPictureBox.ResumeLayout()
            End Try
        End Sub

        Public Sub FitZoom()
            If (g_mPictureBox Is Nothing OrElse g_mPictureBox.IsDisposed) Then
                Return
            End If

            If (g_mPictureBox.Image Is Nothing) Then
                Return
            End If

            If (g_mPictureBox.Parent Is Nothing OrElse g_mPictureBox.Parent.IsDisposed) Then
                Return
            End If

            g_mPictureBox.SuspendLayout()
            Try
                g_mPictureBox.SizeMode = PictureBoxSizeMode.Zoom

                Dim iAspectRatio As Double = 1.0
                If (g_mPictureBox.Image.Size.Width > g_mPictureBox.Parent.ClientSize.Width) Then
                    If (g_mPictureBox.Image.Size.Width < 1) Then
                        Return
                    End If

                    iAspectRatio = (g_mPictureBox.Parent.ClientSize.Width / g_mPictureBox.Image.Size.Width)
                Else
                    If (g_mPictureBox.Image.Size.Height < 1) Then
                        Return
                    End If

                    iAspectRatio = (g_mPictureBox.Parent.ClientSize.Height / g_mPictureBox.Image.Size.Height)
                End If

                g_mPictureBox.Size = Squere(New Size(CInt(g_mPictureBox.Image.Size.Width * iAspectRatio), CInt(g_mPictureBox.Image.Size.Height * iAspectRatio)))
            Finally
                g_mPictureBox.ResumeLayout()
            End Try

        End Sub

        'TODO: Fix zoom and remove this
        Private Function Squere(i As Size) As Size
            If (i.Width > i.Height) Then
                i.Height = i.Width
            End If

            If (i.Height > i.Width) Then
                i.Width = i.Height
            End If

            Return i
        End Function

        Private g_bDragging As Boolean = False
        Private g_iDragPoint As Point
        Private Sub OnMoveImageBegin(sender As Object, e As MouseEventArgs)
            If (g_mPictureBox Is Nothing OrElse g_mPictureBox.IsDisposed) Then
                Return
            End If

            If (e.Button <> MouseButtons.Left) Then
                Return
            End If

            g_bDragging = True
            g_iDragPoint = New Point(e.X, e.Y)
            g_mPictureBox.Cursor = Cursors.SizeAll
        End Sub

        Private Sub OnMoveImageEnd(sender As Object, e As MouseEventArgs)
            If (g_mPictureBox Is Nothing OrElse g_mPictureBox.IsDisposed) Then
                Return
            End If

            If (e.Button <> MouseButtons.Left) Then
                Return
            End If

            g_bDragging = False
            g_mPictureBox.Cursor = Cursors.Default
        End Sub

        Private Sub OnMoveImage(sender As Object, e As MouseEventArgs)
            If (g_mPictureBox Is Nothing OrElse g_mPictureBox.IsDisposed) Then
                Return
            End If

            If (Not g_bDragging) Then
                Return
            End If

            g_mPictureBox.Top = g_mPictureBox.Top + e.Y - g_iDragPoint.Y
            g_mPictureBox.Left = g_mPictureBox.Left + e.X - g_iDragPoint.X
        End Sub

        Private Sub OnZoomImage(sender As Object, e As MouseEventArgs)
            If (g_mPictureBox Is Nothing OrElse g_mPictureBox.IsDisposed) Then
                Return
            End If

            If (e.Delta = 0) Then
                Return
            End If

            Dim iImageSize = g_mPictureBox.Size
            Dim iFactor = CInt(e.Delta / 2) * Math.Max(CInt(iImageSize.Width / 360), 1)
            Dim iNewImageSize = iImageSize + New Size(iFactor, iFactor)
            Dim iDiffImageSize = iNewImageSize - iImageSize

            'Min/Max size
            If (iNewImageSize.Width > (1 << 14) OrElse iNewImageSize.Height > (1 << 14)) Then
                Return
            End If

            If (iNewImageSize.Width < 16 OrElse iNewImageSize.Height < 16) Then
                Return
            End If

            g_mPictureBox.SuspendLayout()
            g_mPictureBox.Size = iNewImageSize
            g_mPictureBox.Location -= New Size(CInt(iDiffImageSize.Width / 2), CInt(iDiffImageSize.Height / 2))
            g_mPictureBox.ResumeLayout()
        End Sub

#Region "IDisposable Support"
        Private disposedValue As Boolean ' To detect redundant calls

        ' IDisposable
        Protected Overridable Sub Dispose(disposing As Boolean)
            If Not disposedValue Then
                If disposing Then
                    ' TODO: dispose managed state (managed objects).
                    If (g_mPictureBox IsNot Nothing) Then
                        RemoveHandler g_mPictureBox.MouseMove, AddressOf OnMoveImage
                        RemoveHandler g_mPictureBox.MouseDown, AddressOf OnMoveImageBegin
                        RemoveHandler g_mPictureBox.MouseUp, AddressOf OnMoveImageEnd

                        If (g_mPictureBox.Parent IsNot Nothing AndAlso Not g_mPictureBox.Parent.IsDisposed) Then
                            RemoveHandler g_mPictureBox.Parent.MouseWheel, AddressOf OnZoomImage
                        End If
                    End If

                    If (g_mPictureBox IsNot Nothing AndAlso Not g_mPictureBox.IsDisposed) Then
                        g_mPictureBox.Dispose()
                        g_mPictureBox = Nothing
                    End If
                End If

                ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
                ' TODO: set large fields to null.
            End If
            disposedValue = True
        End Sub

        ' TODO: override Finalize() only if Dispose(disposing As Boolean) above has code to free unmanaged resources.
        'Protected Overrides Sub Finalize()
        '    ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        '    Dispose(False)
        '    MyBase.Finalize()
        'End Sub

        ' This code added by Visual Basic to correctly implement the disposable pattern.
        Public Sub Dispose() Implements IDisposable.Dispose
            ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
            Dispose(True)
            ' TODO: uncomment the following line if Finalize() is overridden above.
            ' GC.SuppressFinalize(Me)
        End Sub
#End Region
    End Class
End Class
