// Scanning Micro QR code and Rectangular QR code are not yet supported by the Android, iOS and Windows native libraries,
// but can be implemented with the FeatherQR.SkiaSharp decoder.
// https://www.nuget.org/packages/FeatherQR.SkiaSharp/2.0.0

using FeatherQR;
using FeatherQR.SkiaSharp;
using SkiaSharp;

namespace BarcodeGenerator
{
    internal class ClassQRCodeScanning
    {
        /// <summary>
        /// Decodes a QR code from an image file and returns the decoded text.
        /// </summary>
        /// <param name="cImageFile"></param>
        /// <returns></returns>
        internal static string QRCodeDecoderImage(string cImageFile)
        {
            using SKBitmap bitmap = SKBitmap.Decode(cImageFile);
            
            if (QRCodeDecoder.TryDecode(bitmap, out var decodedText, out var info))
            {
                Debug.WriteLine($"Result QR Code image: {decodedText} (version {info.Version}, ECC {info.EccLevel})");
                return decodedText;
            }

            return string.Empty;
        }

        /// <summary>
        /// Decodes a Micro QR code from an image file and returns the decoded text.
        /// </summary>
        /// <param name="cImageFile"></param>
        /// <returns></returns>
        internal static string MicroQRCodeDecoderImage(string cImageFile)
        {
            using SKBitmap bitmap = SKBitmap.Decode(cImageFile);

            if (MicroQRCodeDecoder.TryDecode(bitmap, out var decodedText, out var info))
            {
                Debug.WriteLine($"Result Micro QR Code image: {decodedText} (version {info.Version}, ECC {info.EccLevel})");
                return decodedText;
            }

            return string.Empty;
        }

        /// <summary>
        /// Decodes a Rectangular QR code from an image file and returns the decoded text.
        /// </summary>
        /// <param name="cImageFile"></param>
        /// <returns></returns>
        internal static string RectangularQRCodeDecoderImage(string cImageFile)
        {
            using SKBitmap bitmap = SKBitmap.Decode(cImageFile);

            if (RmQRCodeDecoder.TryDecode(bitmap, out var decodedText, out var info))
            {
                Debug.WriteLine($"Result rMQR Code image: {decodedText} (version {info.Version}, ECC {info.EccLevel})");
                return decodedText;
            }

            return string.Empty;
        }
    }
}
