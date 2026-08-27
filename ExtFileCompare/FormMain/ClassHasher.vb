Imports System.Text.RegularExpressions
Imports ExtFileCompare

Public Class ClassHasher

    Interface IImageHasher
        Function IsSupported(sFile As String) As Boolean

        Function TryGetImage(sFile As String, ByRef mImage As Image) As Boolean
        Function GetImage(sFile As String) As Image

        Function GetHash(sFile As String, iThumbSize As UInteger, bHighQuality As Boolean) As Byte()
        Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte()

        Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double
        Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double
    End Interface


    Class ClassVideoGdi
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

        Public Function TryGetImage(sFile As String, ByRef mImage As Image) As Boolean Implements IImageHasher.TryGetImage
            Try
                If (Not IsSupported(sFile)) Then
                    Return False
                End If

                SyncLock g_mChacedVideoImagesLock
                    Dim sCachedImageFile As String = Nothing
                    If (g_mChacedVideoImages.TryGetValue(sFile, sCachedImageFile)) Then
                        mImage = Image.FromFile(sCachedImageFile)
                        Return True
                    End If
                End SyncLock

                Dim mTotalLength As New TimeSpan
                If (Not GetTotalVideoLength(sFile, mTotalLength)) Then
                    Return False
                End If

                Dim sImageFile As String = ExtractVideoFrameToFile(sFile, TimeSpan.FromMilliseconds(mTotalLength.TotalMilliseconds * g_iTargetTime))
                If (sImageFile Is Nothing) Then
                    Return False
                End If

                mImage = Image.FromFile(sImageFile)
                Return True
            Catch ex As Exception
                Return False
            End Try

        End Function

        Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
            Dim mImage As Image = Nothing
            If (TryGetImage(sFile, mImage)) Then
                Return mImage
            End If

            Return Nothing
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
            Dim mHasher As New ClassGdi
            Return mHasher.GetHash(sFile, iThumbSize, bHighQuality)
        End Function

        Public Function GetHash(mImage As Byte(), iThumbSize As UInteger, bHighQuality As Boolean) As Byte() Implements IImageHasher.GetHash
            Throw New ArgumentException("Operation not supported")
        End Function

        Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte()) As Double Implements IImageHasher.GetSimilarity
            Dim mHasher As New ClassGdi
            Return mHasher.GetSimilarity(iHashA, iHashB)
        End Function

        Public Function GetSimilarity(iHashA As Byte(), iHashB As Byte(), iThreshold As Double) As Double Implements IImageHasher.GetSimilarity
            Dim mHasher As New ClassGdi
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

    Class ClassSHA256
        Implements IImageHasher

        Public Function IsSupported(sFile As String) As Boolean Implements IImageHasher.IsSupported
            Return True
        End Function

        Public Function TryGetImage(sFile As String, ByRef mImage As Image) As Boolean Implements IImageHasher.TryGetImage
            Try
                Using mNewImage As Image = Image.FromFile(sFile)
                    Using mStream As New IO.MemoryStream()
                        mNewImage.Save(mStream, Imaging.ImageFormat.Bmp)
                        mStream.Position = 0

                        mImage = Image.FromStream(mStream)
                        Return True
                    End Using
                End Using
            Catch ex As Exception
                Return False
            End Try
        End Function

        Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
            Dim mImage As Image = Nothing
            If (TryGetImage(sFile, mImage)) Then
                Return mImage
            End If

            Return Nothing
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

    Class ClassSkia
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

        Public Function TryGetImage(sFile As String, ByRef mImage As Image) As Boolean Implements IImageHasher.TryGetImage
            Try
                Using mNewImage = SkiaSharp.SKBitmap.Decode(sFile)
                    If (mNewImage Is Nothing) Then
                        Return False
                    End If

                    Using mStream As New IO.MemoryStream()
                        mNewImage.Encode(mStream, SkiaSharp.SKEncodedImageFormat.Bmp, 100)
                        mStream.Position = 0

                        mImage = Image.FromStream(mStream)
                        Return True
                    End Using
                End Using
            Catch ex As Exception
                Return False
            End Try
        End Function

        Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
            Dim mImage As Image = Nothing
            If (TryGetImage(sFile, mImage)) Then
                Return mImage
            End If

            Return Nothing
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

    Class ClassMagick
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

        Public Function TryGetImage(sFile As String, ByRef mImage As Image) As Boolean Implements IImageHasher.TryGetImage
            Try
                Using mNewImage As New ImageMagick.MagickImage(sFile)
                    Using mStream As New IO.MemoryStream()
                        mNewImage.Write(mStream, ImageMagick.MagickFormat.Bmp)
                        mStream.Position = 0

                        mImage = Image.FromStream(mStream)
                        Return True
                    End Using
                End Using
            Catch ex As Exception
                Return False
            End Try
        End Function

        Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
            Dim mImage As Image = Nothing
            If (TryGetImage(sFile, mImage)) Then
                Return mImage
            End If

            Return Nothing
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

    Class ClassGdi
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

        Public Function TryGetImage(sFile As String, ByRef mImage As Image) As Boolean Implements IImageHasher.TryGetImage
            Try
                Using mNewImage As Image = Image.FromFile(sFile)
                    Using mStream As New IO.MemoryStream()
                        mNewImage.Save(mStream, Imaging.ImageFormat.Bmp)
                        mStream.Position = 0

                        mImage = Image.FromStream(mStream)
                        Return True
                    End Using
                End Using
            Catch ex As Exception
                Return False
            End Try
        End Function

        Public Function GetImage(sFile As String) As Image Implements IImageHasher.GetImage
            Dim mImage As Image = Nothing
            If (TryGetImage(sFile, mImage)) Then
                Return mImage
            End If

            Return Nothing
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
                SyncLock ClassHelpers.ClassImage.g_mGdiLock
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

End Class
