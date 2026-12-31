// https://github.com/guitarrapc/FeatherQR

using FeatherQR;
using FeatherQR.SkiaSharp;
using SkiaSharp;

namespace BarcodeGenerator
{
    internal class ClassQRCodes
    {
        /// <summary>
        /// Generates a QR code image from the specified text asynchronously.
        /// </summary>
        /// <remarks>The generated QR code uses a fixed error correction level and version. The
        /// returned ImageSource can be used directly in UI elements that support image sources. The generated PNG and SVG image
        /// is also saved to disk for sharing or further processing.</remarks>
        /// <param name="text">The text to encode in the QR code. Cannot be null or empty.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an ImageSource representing the
        /// generated QR code, or null if the code could not be generated.</returns>
        /// <remarks>!!! Do not use '.WithSize(ClassBarcodes.nQRCodeSizePixels, ClassBarcodes.nQRCodeSizePixels)' for Rectangular Micro QR codes.!!!</remarks>

        internal static async Task<ImageSource?> GenerateQrCodeAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            try
            {
                // Generate the QR code
                QRCodeImageBuilder QrData = new QRCodeImageBuilder(text, QREccLevel.M, new QRCodeGeneratorOptions
                {
                    QuietZoneSize = ClassBarcodes.bBarcodeWithCircle ? ClassBarcodes.nQRCodeQuietZoneSizeCircle : ClassBarcodes.nQRCodeQuietZoneSize,
                    Segmentation = QRSegmentation.Single,
                })
                    .WithColors(ClassColors.SkColorFromHex(ClassBarcodes.cCodeColorFg), ClassColors.SkColorFromHex(ClassBarcodes.cCodeColorBg))
                    .WithClearColor(SKColors.Transparent)
                    .WithFillCanvas();

                // Only apply size if the user has not selected a variable size (to avoid overriding the variable size setting)
                if (!ClassBarcodes.bQRCodeSizeVariable)
                {
                    QrData = QrData.WithSize(ClassBarcodes.nQRCodeSizePixels, ClassBarcodes.nQRCodeSizePixels);
                }

                // Generate the QR code as a PNG byte array and SVG string
                byte[] pngBytes = QrData.ToByteArray();
                string qrCodeAsSvg = QrData.ToSvgString();

                // Save the byte array 'qrCodeImage' as a PNG file and SVG file
                await ClassFileUtilities.SavePngFromStreamAsync(new MemoryStream(pngBytes), ClassBarcodes.cFileBarcodePng);
                ClassFileUtilities.SaveStringAsFileSvg(qrCodeAsSvg, ClassBarcodes.cFileBarcodeSvg);

                // Return an ImageSource that opens a fresh stream when needed
                return ImageSource.FromStream(() => new MemoryStream(pngBytes));
            }
            catch (Exception ex)
            {
#if DEBUG
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync(CodeLang.Barcode_QR_CODE_Text, ex.Message, CodeLang.ButtonClose_Text);
#endif
                return null;
            }
        }

        /// <summary>
        /// Generates a Micro QR code image from the specified text asynchronously.
        /// </summary>
        /// <remarks>The generated Micro QR code uses a fixed error correction level and version. The
        /// returned ImageSource can be used directly in UI elements that support image sources. The generated PNG and SVG image
        /// is also saved to disk for sharing or further processing.</remarks>
        /// <param name="text">The text to encode in the Micro QR code. Cannot be null or empty.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an ImageSource representing the
        /// generated Micro QR code, or null if the code could not be generated.</returns>
        internal static async Task<ImageSource?> GenerateMicroQrCodeAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            try
            {
                // Generate the Micro QR code
                MicroQRCodeImageBuilder QrData = new MicroQRCodeImageBuilder(text, MicroQREccLevel.M, new MicroQRCodeGeneratorOptions
                {
                    QuietZoneSize = ClassBarcodes.bBarcodeWithCircle ? ClassBarcodes.nQRCodeQuietZoneSizeCircle : ClassBarcodes.nQRCodeQuietZoneSize2,
                    Segmentation = MicroQRSegmentation.Single,
                })
                    .WithColors(ClassColors.SkColorFromHex(ClassBarcodes.cCodeColorFg), ClassColors.SkColorFromHex(ClassBarcodes.cCodeColorBg))
                    .WithClearColor(SKColors.Transparent)
                    .WithFillCanvas();

                // Only apply size if the user has not selected a variable size (to avoid overriding the variable size setting)
                if (!ClassBarcodes.bQRCodeSizeVariable)
                {
                    QrData = QrData.WithSize(ClassBarcodes.nQRCodeSizePixels, ClassBarcodes.nQRCodeSizePixels);
                }

                // Generate the QR code as a PNG byte array and SVG string
                byte[] pngBytes = QrData.ToByteArray();
                string qrCodeAsSvg = QrData.ToSvgString();

                // Save the byte array 'qrCodeImage' as a PNG file and SVG file
                await ClassFileUtilities.SavePngFromStreamAsync(new MemoryStream(pngBytes), ClassBarcodes.cFileBarcodePng);
                ClassFileUtilities.SaveStringAsFileSvg(qrCodeAsSvg, ClassBarcodes.cFileBarcodeSvg);

                // Return an ImageSource that opens a fresh stream when needed
                return ImageSource.FromStream(() => new MemoryStream(pngBytes));
            }
            catch (Exception ex)
            {
#if DEBUG
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync(CodeLang.Barcode_MICRO_QR_CODE_Text, ex.Message, CodeLang.ButtonClose_Text);
#endif
                return null;
            }
        }

        /// <summary>
        /// Generates a Rectangular Micro QR code image from the specified text asynchronously.
        /// </summary>
        /// <remarks>The generated Rectangular Micro QR code uses a fixed error correction level and version. The
        /// returned ImageSource can be used directly in UI elements that support image sources. The generated PNG and SVG image
        /// is also saved to disk for sharing or further processing.</remarks>
        /// <param name="text">The text to encode in the Rectangular Micro QR code. Cannot be null or empty.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an ImageSource representing the
        /// generated Rectangular Micro QR code, or null if the code could not be generated.</returns>
        internal static async Task<ImageSource?> GenerateRMQRCodeAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            try
            {
                // Generate the rMQR code as a PNG byte array
                RmQRCodeImageBuilder QrData = new RmQRCodeImageBuilder(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions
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
                    .WithColors(ClassColors.SkColorFromHex(ClassBarcodes.cCodeColorFg), ClassColors.SkColorFromHex(ClassBarcodes.cCodeColorBg))
                    .WithClearColor(SKColors.Transparent)
                    .WithFillCanvas();

                // Generate the QR code as a PNG byte array and SVG string
                byte[] pngBytes = QrData.ToByteArray();
                string qrCodeAsSvg = QrData.ToSvgString();

                // Save the byte array 'qrCodeImage' as a PNG file and SVG file
                await ClassFileUtilities.SavePngFromStreamAsync(new MemoryStream(pngBytes), ClassBarcodes.cFileBarcodePng);
                ClassFileUtilities.SaveStringAsFileSvg(qrCodeAsSvg, ClassBarcodes.cFileBarcodeSvg);

                // Return an ImageSource that opens a fresh stream when needed
                return ImageSource.FromStream(() => new MemoryStream(pngBytes));
            }
            catch (Exception ex)
            {
#if DEBUG                
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync(CodeLang.Barcode_RMQR_CODE_Text, ex.Message, CodeLang.ButtonClose_Text);
#endif
                return null;
            }
        }
    }
}
