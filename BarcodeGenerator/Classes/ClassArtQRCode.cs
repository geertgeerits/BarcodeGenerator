// https://github.com/guitarrapc/FeatherQR
// https://github.com/guitarrapc/FeatherQR/blob/2.0.0/docs/migration.md
// https://www.nuget.org/packages/FeatherQR.SkiaSharp/2.0.0

using CommunityToolkit.Maui.Extensions;
using FeatherQR;
using FeatherQR.SkiaSharp;
using SkiaSharp;

namespace BarcodeGenerator
{
    internal class ClassArtQRCode
    {
        private static readonly bool bImageStretched = false;  // Whether to stretch the background image to fill the QR code dimensions (true) or fit within while preserving aspect ratio (false)

        /// <summary>
        /// Generates an artistic QR code image from the provided text and saves it as a PNG file.
        /// The QR code is styled with custom colors, circular modules, and high error correction level to ensure it remains
        /// scannable even with the artistic modifications.
        /// </summary>
        /// <param name="text">The text to encode in the QR code.</param>
        /// <returns>An ImageSource pointing to the generated QR code PNG file, or null if the input text is invalid.</returns>
        /// <remarks>!!! Do not use '.WithSize(ClassBarcodes.nQRCodeSizePixels, ClassBarcodes.nQRCodeSizePixels)' for Rectangular Micro QR codes.!!!</remarks>
        internal static async Task<ImageSource?> GenerateArtQrCodeAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            // Show a modal popup with information about the Art QR code features before opening the file pickers
            Page? currentPage = Application.Current?.Windows.Count > 0 ? Application.Current.Windows[0]?.Page : null;
            if (currentPage != null)
            {
                _ = await currentPage.ShowPopupAsync(new PopupSettingsArtQRCode());

                // Check if the popup was canceled by the user before proceeding to open the file picker
                if (Globals.bPopupCanceled)
                {
                    return null;
                }
            }

            // Create a gradient for the QR code if enabled in settings - Requires at least two colors to create a gradient, otherwise fallback to a single color
            GradientOptions? gradient = null;

            if (ClassBarcodes.bQRCodeGradientColor)
            {
                //gradient = new([SKColor.Parse(ClassBarcodes.cQRCodeGradientColor1), SKColor.Parse(ClassBarcodes.cQRCodeGradientColor2), SKColor.Parse(ClassBarcodes.cQRCodeGradientColor3)],
                //    Enum.Parse<GradientDirection>(ClassBarcodes.cQRCodeGradientDirection),
                //    [0f, 0.5f, 1f]);

                List<SKColor> colors = [];
                if (ClassBarcodes.bQRCodeGradientColor1Selected) colors.Add(SKColor.Parse(ClassBarcodes.cQRCodeGradientColor1));
                if (ClassBarcodes.bQRCodeGradientColor2Selected) colors.Add(SKColor.Parse(ClassBarcodes.cQRCodeGradientColor2));
                if (ClassBarcodes.bQRCodeGradientColor3Selected) colors.Add(SKColor.Parse(ClassBarcodes.cQRCodeGradientColor3));
                if (ClassBarcodes.bQRCodeGradientColor4Selected) colors.Add(SKColor.Parse(ClassBarcodes.cQRCodeGradientColor4));
                if (ClassBarcodes.bQRCodeGradientColor5Selected) colors.Add(SKColor.Parse(ClassBarcodes.cQRCodeGradientColor5));
                if (ClassBarcodes.bQRCodeGradientColor6Selected) colors.Add(SKColor.Parse(ClassBarcodes.cQRCodeGradientColor6));

                switch (colors.Count)
                {
                    case < 2:
                        // Fallback color to avoid empty array
                        colors.Add(SKColor.Parse(ClassBarcodes.cCodeColorFgArtQRCode));
                        break;
                    case 2:
                        // Adjust the positions for a two-color gradient
                        gradient = new GradientOptions(
                            [.. colors],
                            Enum.Parse<GradientDirection>(ClassBarcodes.cQRCodeGradientDirection),
                            [0f, 1f]);
                        break;
                    case 3:
                        // Adjust the positions for a three-color gradient
                        gradient = new GradientOptions(
                            [.. colors],
                            Enum.Parse<GradientDirection>(ClassBarcodes.cQRCodeGradientDirection),
                            [0f, 0.5f, 1f]);
                        break;
                    case 4:
                        // Adjust the positions for a four-color gradient
                        gradient = new GradientOptions(
                            [.. colors],
                            Enum.Parse<GradientDirection>(ClassBarcodes.cQRCodeGradientDirection),
                            [0f, 0.33f, 0.66f, 1f]);
                        break;
                    case 5:
                        // Adjust the positions for a five-color gradient
                        gradient = new GradientOptions(
                            [.. colors],
                            Enum.Parse<GradientDirection>(ClassBarcodes.cQRCodeGradientDirection),
                            [0f, 0.25f, 0.5f, 0.75f, 1f]);
                        break;
                    case 6:
                        // Adjust the positions for a six-color gradient
                        gradient = new GradientOptions(
                            [.. colors],
                            Enum.Parse<GradientDirection>(ClassBarcodes.cQRCodeGradientDirection),
                            [0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f]);
                        break;
                }
            }

            // Show a modal popup to inform the user about the recommended foreground image size before opening the file picker
            FileResult? fileForeground = null;

            if (ClassBarcodes.bQRCodeForegroundImage)
            {
                // Calculate the recommended foreground image size based on the QR code size and a percentage defined in ClassBarcodes
                int nRecommendedImageSize = (int)(ClassBarcodes.nQRCodeSizePixels * ClassBarcodes.nQRCodeImageSizePercent / 100f);

                currentPage = Application.Current?.Windows.Count > 0 ? Application.Current.Windows[0]?.Page : null;
                if (currentPage != null)
                {
                    _ = await currentPage.ShowPopupAsync(new PopupMessage(20, CodeLang.QRCodeImageForegroundTitle_Text, $"{CodeLang.QRCodeRecommendedImageSize_Text}:\n\n{nRecommendedImageSize:N0} x {nRecommendedImageSize:N0} {CodeLang.Pixels_Text}"));

                    // Check if the popup was canceled by the user before proceeding to open the file picker
                    if (Globals.bPopupCanceled)
                    {
                        Globals.bPopupCanceled = false;
                    }
                    else
                    {
                        // Open the file picker to select an image file for the foreground of the Art QR code
                        fileForeground = await ClassFileUtilities.PickImage();
                    }
                }
            }

            // Show a modal popup to inform the user about the recommended background image size before opening the file picker
            FileResult? fileBackground = null;

            if (ClassBarcodes.bQRCodeBackgroundImage)
            {
                currentPage = Application.Current?.Windows.Count > 0 ? Application.Current.Windows[0]?.Page : null;
                if (currentPage != null)
                {
                    _ = await currentPage.ShowPopupAsync(new PopupMessage(20, CodeLang.QRCodeImageBackgroundTitle_Text, $"{CodeLang.QRCodeRecommendedImageSize_Text}:\n\n{ClassBarcodes.nQRCodeSizePixels:N0} x {ClassBarcodes.nQRCodeSizePixels:N0} {CodeLang.Pixels_Text}"));

                    // Check if the popup was canceled by the user before proceeding to open the file picker
                    if (Globals.bPopupCanceled)
                    {
                        Globals.bPopupCanceled = false;
                    }
                    else
                    {
                        // Open the file picker to select an image file for the background of the Art QR code
                        fileBackground = await ClassFileUtilities.PickImage();
                    }
                }
            }

            // Load the foreground image (if any) into an SKBitmap and create an IconData for the QR code builder.
            // The IconData will be embedded in the center of the QR code and should be sized appropriately (e.g. 20-30% of the QR code size)
            // to ensure the QR code remains scannable.
            SKBitmap? logo = null;
            IconData? icon = null;

            try
            {
                if (fileForeground != null)
                {
                    // Read foreground image bytes (async) and apply EXIF orientation
                    byte[] fgBytes;
                    await using (Stream fgStream = await fileForeground.OpenReadAsync())
                    {
                        using MemoryStream ms = new();
                        await fgStream.CopyToAsync(ms);
                        fgBytes = ms.ToArray();
                    }

                    logo = DecodeAndOrientBitmap(fgBytes);
                    if (logo != null)
                    {
                        icon = IconData.FromImage(logo, IconSize.Percent((int)ClassBarcodes.nQRCodeImageSizePercent, borderPixels: ClassBarcodes.nQRCodeImageSizeBorder, maxCoreOccupancyPercent: 100));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClassArtQRCode.GenerateArtQrCodeAsync (foreground): {ex.Message}");
            }

            // Declare qrData before the if-else block so it's accessible afterwards
            RmQRCodeImageBuilder? rmqrData = null;
            MicroQRCodeImageBuilder? microQrData = null;
            QRCodeImageBuilder? standardQrData = null;

            // Create a rMQR code with custom styling
            if (ClassBarcodes.cQRCodeType == ClassBarcodes.cBarcode_ART_RMQR_CODE)
            {
                rmqrData = new RmQRCodeImageBuilder(text, RmQREccLevel.H, new RmQRCodeGeneratorOptions
                {
                    QuietZoneSize = ClassBarcodes.nQRCodeQuietZoneSize2,
                    Segmentation = RmQRSegmentation.Single,
                    Height = ClassBarcodes.nQRCodeSizeModulesHeight switch
                    {
                        7 => RmQRHeight.H7,
                        11 => RmQRHeight.H11,
                        13 => RmQRHeight.H13,
                        15 => RmQRHeight.H15,
                        17 => RmQRHeight.H17,
                        _ => RmQRHeight.H9,
                    },
                })
                    .WithColors(SKColor.Parse(ClassBarcodes.cCodeColorFgArtQRCode), SKColor.Parse(ClassBarcodes.cCodeColorBgArtQRCode))
                    .WithClearColor(SKColors.Transparent)
                    .WithGradient(gradient)
                    .WithFillCanvas();

                // Apply module shape if a non-default shape is selected
                rmqrData = ClassBarcodes.cQRCodeModuleShape switch
                {
                    "Rounded" => rmqrData.WithModuleShape(RoundedRectangleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                    "Circle" => rmqrData.WithModuleShape(CircleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                    _ => rmqrData.WithModuleShape(RectangleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                };

                rmqrData = ClassBarcodes.cQRCodeModuleShape switch
                {
                    "Rounded" => rmqrData.WithFinderPatternShape(RoundedRectangleFinderPatternShape.Default),
                    "Circle" => rmqrData.WithFinderPatternShape(CircleFinderPatternShape.Default),
                    _ => rmqrData.WithFinderPatternShape(RectangleFinderPatternShape.Default),
                };
            }

            // Create a Micro QR code with custom styling
            else if (ClassBarcodes.cQRCodeType == ClassBarcodes.cBarcode_ART_MICRO_QR_CODE)
            {
                microQrData = new MicroQRCodeImageBuilder(text, MicroQREccLevel.M, new MicroQRCodeGeneratorOptions
                {
                    QuietZoneSize = ClassBarcodes.bBarcodeWithCircle ? ClassBarcodes.nQRCodeQuietZoneSizeCircle : ClassBarcodes.nQRCodeQuietZoneSize2,
                    Segmentation = MicroQRSegmentation.Single,
                })
                    .WithColors(SKColor.Parse(ClassBarcodes.cCodeColorFgArtQRCode), SKColor.Parse(ClassBarcodes.cCodeColorBgArtQRCode))
                    .WithClearColor(SKColors.Transparent)
                    .WithGradient(gradient)
                    .WithFillCanvas();

                // Only apply size if the user has not selected a variable size (to avoid overriding the variable size setting)
                if (!ClassBarcodes.bQRCodeSizeVariable)
                {
                    microQrData = microQrData.WithSize(ClassBarcodes.nQRCodeSizePixels, ClassBarcodes.nQRCodeSizePixels);
                }

                // Apply module shape if a non-default shape is selected
                microQrData = ClassBarcodes.cQRCodeModuleShape switch
                {
                    "Rounded" => microQrData.WithModuleShape(RoundedRectangleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                    "Circle" => microQrData.WithModuleShape(CircleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                    _ => microQrData.WithModuleShape(RectangleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                };

                microQrData = ClassBarcodes.cQRCodeModuleShape switch
                {
                    "Rounded" => microQrData.WithFinderPatternShape(RoundedRectangleFinderPatternShape.Default),
                    "Circle" => microQrData.WithFinderPatternShape(CircleFinderPatternShape.Default),
                    _ => microQrData.WithFinderPatternShape(RectangleFinderPatternShape.Default),
                };
            }

            // Create a standard QR code with custom styling
            else
            {
                standardQrData = new QRCodeImageBuilder(text, QREccLevel.H, new QRCodeGeneratorOptions
                {
                    QuietZoneSize = ClassBarcodes.bBarcodeWithCircle ? ClassBarcodes.nQRCodeQuietZoneSizeCircle : ClassBarcodes.nQRCodeQuietZoneSize,
                    Segmentation = QRSegmentation.Single,
                })
                    .WithColors(SKColor.Parse(ClassBarcodes.cCodeColorFgArtQRCode), SKColor.Parse(ClassBarcodes.cCodeColorBgArtQRCode))
                    .WithClearColor(SKColors.Transparent)
                    .WithGradient(gradient)
                    .WithIcon(icon)
                    .WithFillCanvas();

                // Only apply size if the user has not selected a variable size (to avoid overriding the variable size setting)
                if (!ClassBarcodes.bQRCodeSizeVariable)
                {
                    standardQrData = standardQrData.WithSize(ClassBarcodes.nQRCodeSizePixels, ClassBarcodes.nQRCodeSizePixels);
                }

                // Apply module shape if a non-default shape is selected
                standardQrData = ClassBarcodes.cQRCodeModuleShape switch
                {
                    "Rounded" => standardQrData.WithModuleShape(RoundedRectangleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                    "Circle" => standardQrData.WithModuleShape(CircleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                    _ => standardQrData.WithModuleShape(RectangleModuleShape.Default, moduleScalePercent: ClassBarcodes.nQRCodeModuleSizePercent),
                };

                // Apply finder pattern shape independently from module shape
                standardQrData = ClassBarcodes.cQRCodeFinderPatternShape switch
                {
                    "Rounded" => standardQrData.WithFinderPatternShape(RoundedRectangleFinderPatternShape.Default),
                    "Circle" => standardQrData.WithFinderPatternShape(CircleFinderPatternShape.Default),
                    "RoundedCircle" => standardQrData.WithFinderPatternShape(RoundedRectangleCircleFinderPatternShape.Default),
                    _ => standardQrData.WithFinderPatternShape(RectangleFinderPatternShape.Default),
                };

                // Apply a version if the user has selected a specific version (to avoid overriding the variable version setting)
                //int nQRCodeVersion = -1;    // Default to -1 (automatic version selection) else 1 to 40 (specific version)
                //standardQrData = standardQrData.WithVersion(nQRCodeVersion);
            }

            // Add a null check before using qrData
            if (rmqrData == null && microQrData == null && standardQrData == null)
            {
                Debug.WriteLine("Invalid QR code module shape");
                return null;
            }

            // Generate PNG bytes off the UI thread (QRCode creation can be heavy)
            byte[]? pngBytes = null;
            try
            {
                if (rmqrData != null)
                {
                    pngBytes = await Task.Run(() => rmqrData.ToByteArray());
                }
                else if (microQrData != null)
                {
                    pngBytes = await Task.Run(() => microQrData.ToByteArray());
                }
                else
                {
                    pngBytes = await Task.Run(() => standardQrData!.ToByteArray());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error generating QR bytes: {ex.Message}");
                return null;
            }

            if (pngBytes == null || pngBytes.Length == 0)
            {
                return null;
            }

            // Generate SVG bytes off the UI thread (QRCode creation can be heavy)
            // Only generate SVG if no background image was selected and the background color is fully opaque (i.e., starts with "FF")
            // This is because SVG does not support transparent backgrounds well, and we want to avoid generating an SVG with a transparent background.
            if (fileBackground == null && ClassBarcodes.cCodeColorBgArtQRCode.StartsWith("FF"))
            {
                byte[]? svgBytes = null;
                try
                {
                    string svgString;

                    if (rmqrData != null)
                    {
                        svgString = await Task.Run(() => rmqrData.ToSvgString());
                    }
                    
                    else if (microQrData != null)
                    {
                        svgString = await Task.Run(() => microQrData.ToSvgString());
                    }
                    
                    else
                    {
                        svgString = await Task.Run(() => standardQrData!.ToSvgString());
                    }

                    svgBytes = System.Text.Encoding.UTF8.GetBytes(svgString);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error generating SVG bytes: {ex.Message}");
                    return null;
                }

                // Save SVG to file if no background image was selected
                if (svgBytes != null && svgBytes.Length > 0)
                {
                    try
                    {
                        await File.WriteAllBytesAsync(ClassBarcodes.cFileBarcodeSvg, svgBytes);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error saving SVG file: {ex.Message}");
                        return null;
                    }
                }
            }

            // Dispose of the logo bitmap to free resources
            logo?.Dispose();

            // If a background image was selected, composite the QR code on top of the background on a background thread
            if (fileBackground != null)
            {
                try
                {
                    // Read background image into memory first (safe to pass bytes into Task.Run)
                    byte[] bgBytes;
                    await using (Stream bgStream = await fileBackground.OpenReadAsync())
                    {
                        using MemoryStream ms = new();
                        await bgStream.CopyToAsync(ms);
                        bgBytes = ms.ToArray();
                    }

                    // Offload decoding + scaling + compositing to a background thread
                    byte[] composedBytes = await Task.Run(() =>
                    {
                        try
                        {
                            using SKBitmap? bgBitmap = DecodeAndOrientBitmap(bgBytes);
                            using SKBitmap? qrBitmap = SKBitmap.Decode(pngBytes);

                            if (bgBitmap == null || qrBitmap == null)
                            {
                                Debug.WriteLine("Decode failed for bgBitmap or qrBitmap.");
                                return pngBytes;
                            }

                            int targetWidth = qrBitmap.Width;
                            int targetHeight = qrBitmap.Height;

                            // Create a scaled background with the same size as the QR code
                            SKImageInfo info = new(targetWidth, targetHeight, bgBitmap.ColorType, bgBitmap.AlphaType);
                            using SKBitmap scaledBg = new(info);
                            using (SKCanvas bgCanvas = new(scaledBg))
                            {
                                bgCanvas.Clear(SKColors.Transparent);

                                if (bImageStretched)
                                {
                                    // Draw bgBitmap stretched to the target size (preserves no aspect ratio)
                                    using SKPaint paint = new() { IsAntialias = true };
                                    SKRect srcRect = new(0, 0, bgBitmap.Width, bgBitmap.Height);
                                    SKRect dstRect = new(0, 0, targetWidth, targetHeight);
                                    bgCanvas.DrawBitmap(bgBitmap, srcRect, dstRect, new SKSamplingOptions(SKFilterMode.Linear), paint);
                                }
                                
                                else
                                {
                                    // Draw bgBitmap scaled to fit within the target size while preserving aspect ratio, centered on the canvas
                                    float scale = Math.Min((float)targetWidth / bgBitmap.Width, (float)targetHeight / bgBitmap.Height);
                                    float scaledWidth = bgBitmap.Width * scale;
                                    float scaledHeight = bgBitmap.Height * scale;
                                    float left = (targetWidth - scaledWidth) / 2;
                                    float top = (targetHeight - scaledHeight) / 2;
                                    using SKPaint paint = new() { IsAntialias = true };
                                    SKRect srcRect = new(0, 0, bgBitmap.Width, bgBitmap.Height);
                                    SKRect dstRect = new(left, top, left + scaledWidth, top + scaledHeight);
                                    bgCanvas.DrawBitmap(bgBitmap, srcRect, dstRect, new SKSamplingOptions(SKFilterMode.Linear), paint);
                                }
                            }

                            // Compose scaled background and QR onto an SKSurface (CPU-backed)
                            SKImageInfo infoSurface = new(targetWidth, targetHeight, SKColorType.Rgba8888, SKAlphaType.Premul);
                            using SKSurface surface = SKSurface.Create(infoSurface);
                            if (surface == null)
                            {
                                Debug.WriteLine("SKSurface.Create returned null.");
                                return pngBytes;
                            }

                            SKCanvas canvas = surface.Canvas;
                            canvas.Clear(SKColors.Transparent);

                            // Draw scaled background then QR
                            canvas.DrawBitmap(scaledBg, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                            canvas.DrawBitmap(qrBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));

                            // Snapshot and encode to PNG
                            canvas.Flush();
                            using SKImage image = surface.Snapshot();
                            using SKData pngData = image.Encode(SKEncodedImageFormat.Png, 100);

                            if (pngData != null)
                            {
                                return pngData.ToArray();
                            }

                            return pngBytes;
                        }
                        catch (Exception innerEx)
                        {
                            Debug.WriteLine($"Error composing art QR on background thread: {innerEx.Message}");
                            return pngBytes;
                        }
                    }).ConfigureAwait(false);

                    // Replace pngBytes with the composed bytes
                    if (composedBytes != null && composedBytes.Length > 0)
                    {
                        pngBytes = composedBytes;
                    }

                    Debug.WriteLine("Art QR: composite finished (background thread)");
                }
                catch (Exception e)
                {
                    Debug.WriteLine($"Error processing background image: {e.Message}");
                }
            }
            
            // Save PNG to file
            try
            {
                await File.WriteAllBytesAsync(ClassBarcodes.cFileBarcodePng, pngBytes);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving PNG file: {ex.Message}");
                return null;
            }
            
            // Return ImageSource for the generated PNG file
            return ImageSource.FromStream(() => new MemoryStream(pngBytes, writable: false));
        }

        /// <summary>
        /// Decode image bytes and apply EXIF orientation (if any) so the returned bitmap is oriented "top-left"
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        private static SKBitmap? DecodeAndOrientBitmap(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return null;
            }

            SKEncodedOrigin origin = SKEncodedOrigin.TopLeft;
            try
            {
                using SKMemoryStream codecStream = new(bytes);
                using SKCodec codec = SKCodec.Create(codecStream);
                
                if (codec != null)
                {
                    origin = codec.EncodedOrigin;
                }
            }
            catch
            {
                origin = SKEncodedOrigin.TopLeft;
            }

            // Decode original bitmap
            SKBitmap? srcBitmap = SKBitmap.Decode(bytes);
            
            if (srcBitmap == null)
            {
                return null;
            }

            // If already top-left, return as-is
            if (origin == SKEncodedOrigin.TopLeft)
            {
                return srcBitmap;
            }

            int w = srcBitmap.Width;
            int h = srcBitmap.Height;

            // Determine result size for rotations that swap dims
            int resultW = (origin == SKEncodedOrigin.RightTop || origin == SKEncodedOrigin.RightBottom || origin == SKEncodedOrigin.LeftTop || origin == SKEncodedOrigin.LeftBottom) ? h : w;
            int resultH = (origin == SKEncodedOrigin.RightTop || origin == SKEncodedOrigin.RightBottom || origin == SKEncodedOrigin.LeftTop || origin == SKEncodedOrigin.LeftBottom) ? w : h;

            SKImageInfo info = new(resultW, resultH, srcBitmap.ColorType, srcBitmap.AlphaType);
            SKBitmap result = new(info);

            using (SKCanvas canvas = new(result))
            {
                canvas.Clear(SKColors.Transparent);

                switch (origin)
                {
                    case SKEncodedOrigin.TopRight:
                        // Flip horizontal
                        canvas.Scale(-1, 1);
                        canvas.Translate(-w, 0);
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;

                    case SKEncodedOrigin.BottomRight:
                        // Rotate 180
                        canvas.RotateDegrees(180);
                        canvas.Translate(-w, -h);
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;

                    case SKEncodedOrigin.BottomLeft:
                        // Flip vertical
                        canvas.Scale(1, -1);
                        canvas.Translate(0, -h);
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;

                    case SKEncodedOrigin.RightTop:
                        // Rotate 90 CW
                        canvas.Translate(resultW, 0);
                        canvas.RotateDegrees(90);
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;

                    case SKEncodedOrigin.LeftBottom:
                        // Rotate 270 CW (or 90 CCW)
                        canvas.Translate(0, resultH);
                        canvas.RotateDegrees(270);
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;

                    case SKEncodedOrigin.LeftTop:
                        // Transpose (mirror across top-left to bottom-right axis)
                        // Implement as rotate 90 CW then flip horizontal
                        canvas.Translate(resultW, 0);
                        canvas.RotateDegrees(90);
                        canvas.Scale(-1, 1);
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;

                    case SKEncodedOrigin.RightBottom:
                        // Transverse (mirror across top-right to bottom-left axis)
                        // Implement as rotate 270 CW then flip horizontal
                        canvas.Translate(0, resultH);
                        canvas.RotateDegrees(270);
                        canvas.Scale(-1, 1);
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;

                    default:
                        canvas.DrawBitmap(srcBitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
                        break;
                }
            }

            srcBitmap.Dispose();
            return result;
        }
    }
}
