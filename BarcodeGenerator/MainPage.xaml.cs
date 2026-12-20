/* Program .....: BarcodeGenerator.sln
 * Author ......: Geert Geerits - E-mail: geertgeerits@gmail.com
 * Copyright ...: (C) 2022-2026
 * Version .....: 1.0.55
 * Date ........: 2026-12-20 (YYYY-MM-DD)
 * Language ....: Microsoft Visual Studio 2026: .NET 11.0 MAUI C# 15.0
 * Description .: Barcode Generator: ZXing - Barcode Scanner: Native Android and iOS
 * Note ........: zxing:CameraBarcodeReaderView -> ex. WidthRequest="300" -> Grid RowDefinitions="400" (300 x 1.3333) = 3:4 aspect ratio
 *                Apple Vision framework: https://developer.apple.com/documentation/vision
 *                Google Vision: https://developers.google.com/android/reference/com/google/android/gms/vision/CameraSource.Builder
 *                Google ML Kit: https://developers.google.com/ml-kit
 * Dependencies : NuGet Package: CommunityToolkit.Maui
 *                NuGet Package: ZXing.Net.Maui by Redth - https://github.com/redth/ZXing.Net.Maui
 *                NuGet Package: ZXing.Net.Maui.Controls by Redth
 *                NuGet Package: ZXingCpp by Axxel - https://github.com/zxing-cpp/zxing-cpp ; https://www.nuget.org/packages/ZXingCpp#readme-body-tab ;https://www.nuget.org/packages/ZXingCpp
 *                NuGet Package: QRCoder by Raffael Herrmann, Shane Krueger - https://github.com/Shane32/QRCoder - https://github.com/Shane32/QRCoder/wiki
 *                NuGet Package: SkiaSharp by Microsoft - https://github.com/mono/SkiaSharp
 *                NuGet Package: SkiaSharp.QrCode by Ikiru Yoshizaki - https://github.com/guitarrapc/FeatherQR - https://github.com/guitarrapc/FeatherQR/releases - https://github.com/guitarrapc/FeatherQR/releases/tag/2.0.0-rc.2
 *                NuGet Package: BarcodeScanner.Native.Maui by Alen Friščić - https://github.com/afriscic/BarcodeScanning.Native.Maui
 *                NuGet Package: Solidsoft.Reply.Gs1DigitalLinkLib by cnayoung - https://github.com/Solidsoft-Reply/Gs1DigitalLinkLib
 *                NuGet Package: Sentry.Maui - https://sentry.io ; https://geerits.sentry.io/issues/ ; https://www.youtube.com/watch?v=9-50zH8fqYA
 * Thanks to ...: Gerald Versluis, Alen Friščić, Redth, Jimmy Pun, Raffael Herrmann, Shane Krueger, Ikiru Yoshizaki, Charles Cnayoung, Copilot */

using CommunityToolkit.Maui.Extensions;
using System.Collections;
using ZXing.Net.Maui;

namespace BarcodeGenerator
{
    public sealed partial class MainPage : ContentPage
    {
        // Local variables
        private string cLicense = string.Empty;
        private const string cAllowedCharactersHex = "0123456789ABCDEF";
        private const string cAllowedCharactersCode39_93 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -.$/+%*";
        private const string cAllowedCharactersCodabar = "0123456789-$:/.+ABCD";
        private static string cBarcodeType = string.Empty;      // Type of the barcode - used for the generating the barcode with caption
        private static string cBarcodeCaption = string.Empty;   // Caption text for the barcode - used for sharing the barcode with the caption in the text and for the option to include the caption in the generated barcode image
        private static bool bCompressionAllowed;                // Flag to indicate if compression is allowed for the input text based on the selected barcode format
        private static bool bPayloadTypeAllowed;                // Flag to indicate if a specific payload type is allowed for the selected barcode format

        public MainPage()
        {
#if ANDROID
            // !!!BUG!!! On some Android versions the software keyboard covers the UI when it is opened and the editor is focused
            // Workaround: set WindowSoftInputModeAdjust.Resize in MainActivity and here in the constructor of the MainPage
            // Setting WindowSoftInputModeAdjust.Resize on app start (without it - soft keyboard covers UI)
            // https://github.com/dotnet/maui/issues/33922#issuecomment-4338782788
            Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.Application.SetWindowSoftInputModeAdjust(
                App.Current,
                Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.WindowSoftInputModeAdjust.Resize
            );

            // MainActivity set ConfigChanges.Density, without it on some android versions still software keyboard covers UI
            //Android.Views.SoftInput WindowSoftInputMode = Android.Views.SoftInput.AdjustNothing;
            // On ContentPage "SafeAreaEdges" = "All"
#endif
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                SentrySdk.CaptureException(ex);
#if DEBUG
                DisplayAlertAsync("InitializeComponent: MainPage", $"{ex.Message}\n\n{ex.StackTrace}", "OK");
#endif
                return;
            }

            // Disable Sentry for testing - https://github.com/getsentry/sentry-dotnet/discussions/3325
            //SentrySdk.Close();
#if IOS
            // !!!BUG!!! in iOS.  AutoSize has to be disabled for iOS, otherwise scrolling is more difficult when in landscape mode.
            edtTextToCode.AutoSize = EditorAutoSizeOption.Disabled;
            
            // The height of the title bar is lower when an iPhone is in horizontal position
            if (DeviceInfo.Idiom == DeviceIdiom.Phone)
            {
                imgbtnAbout.VerticalOptions = LayoutOptions.Start;
                lblTitle.VerticalOptions = LayoutOptions.Start;
                lblTitle.VerticalTextAlignment = TextAlignment.Start;
                imgbtnPayloadType.VerticalOptions = LayoutOptions.Start;
                imgbtnScanNT.VerticalOptions = LayoutOptions.Start;
                imgbtnSettings.VerticalOptions = LayoutOptions.Start;
                imgbtnPayloadType.Margin = new Thickness(0, -5, 0, 0);
            }

            // Set the scale for the activity indicator for iOS (otherwise it is very small on an iPad)
            activityIndicator.Scale = 2;
#endif

#if ANDROID || IOS
            // Register code pages for QR code encoding - required for Shift_JIS encoding used in Kanji mode            
            ClassQrModeDetector.RegisterCodePages();
#endif
            // Get the saved settings
            ClassBarcodes.cBarcodeGeneratorName = Preferences.Default.Get("SettingBarcodeGeneratorName", ClassBarcodes.cBarcodeGeneratorDefault);
            ClassBarcodes.cBarcodeScannerName = Preferences.Default.Get("SettingBarcodeScannerName", ClassBarcodes.cBarcodeScannerDefault);
            ClassBarcodes.bQRCodeSizeVariable = Preferences.Default.Get("SettingQRCodeSizeVariable", true);
            ClassBarcodes.nQRCodeSizePixels = Preferences.Default.Get("SettingQRCodeSizePixels", 800);
            ClassBarcodes.nQRCodeSizeModulesHeight = Preferences.Default.Get("SettingQRCodeSizeModulesHeight", 9);
            ClassBarcodes.nQRCodeImageSizePercent = Preferences.Default.Get("SettingQRCodeImageSizePercent", 20.0f);
            ClassBarcodes.nQRCodeImageSizeBorder = Preferences.Default.Get("SettingQRCodeImageSizeBorder", 6);
            ClassBarcodes.cQRCodeFinderPatternShape = Preferences.Default.Get("SettingQRCodeFinderPatternShape", "Square");  // Square, Rounded, Circle, RoundedCircle
            ClassBarcodes.cQRCodeModuleShape = Preferences.Default.Get("SettingQRCodeModuleShape", "Square");  // Square, Rounded, Circle
            ClassBarcodes.nQRCodeQuietZoneSizeCircle = Preferences.Default.Get("SettingQRCodeQuietZoneSizeCircle", 1);  // Size of the QR code quiet zone in modules for in the circle
            ClassBarcodes.nQRCodeQuietZoneSize = Preferences.Default.Get("SettingQRCodeQuietZoneSize", 4);  // Size of the QR code quiet zone in modules
            ClassBarcodes.nQRCodeQuietZoneSize2 = Preferences.Default.Get("SettingQRCodeQuietZoneSize2", 2);  // Size of the Micro QR code and rMQR code quiet zone in modules
            ClassBarcodes.nQRCodeModuleSizePercent = Preferences.Default.Get("SettingQRCodeModuleSizePercent", 100);  // Size of the QR code modules as a percentage
            ClassBarcodes.cCodeColorFg = Preferences.Default.Get("SettingCodeColorFg", "FF000000");
            ClassBarcodes.cCodeColorBg = Preferences.Default.Get("SettingCodeColorBg", "FFFFFFFF");
            ClassBarcodes.cCodeColorFgArtQRCode = Preferences.Default.Get("SettingCodeColorFgArtQRCode", "FF000000");
            ClassBarcodes.cCodeColorBgArtQRCode = Preferences.Default.Get("SettingCodeColorBgArtQRCode", "FFFFFFFF");
            ClassBarcodes.bQRCodeGradientColor = Preferences.Default.Get("SettingQRCodeGradientColor", true);
            ClassBarcodes.cQRCodeGradientColor1 = Preferences.Default.Get("SettingQRCodeGradientColor1", "FFFF0000");  // Red
            ClassBarcodes.cQRCodeGradientColor2 = Preferences.Default.Get("SettingQRCodeGradientColor2", "FFFFFF00");  // Yellow
            ClassBarcodes.cQRCodeGradientColor3 = Preferences.Default.Get("SettingQRCodeGradientColor3", "FF00FF00");  // Green
            ClassBarcodes.cQRCodeGradientColor4 = Preferences.Default.Get("SettingQRCodeGradientColor4", "FF00FFFF");  // Cyan
            ClassBarcodes.cQRCodeGradientColor5 = Preferences.Default.Get("SettingQRCodeGradientColor5", "FF0000FF");  // Blue
            ClassBarcodes.cQRCodeGradientColor6 = Preferences.Default.Get("SettingQRCodeGradientColor6", "FFFF00FF");  // Magenta
            ClassBarcodes.bQRCodeGradientColor1Selected = Preferences.Default.Get("SettingQRCodeGradientColor1Selected", true);
            ClassBarcodes.bQRCodeGradientColor2Selected = Preferences.Default.Get("SettingQRCodeGradientColor2Selected", false);
            ClassBarcodes.bQRCodeGradientColor3Selected = Preferences.Default.Get("SettingQRCodeGradientColor3Selected", true);
            ClassBarcodes.bQRCodeGradientColor4Selected = Preferences.Default.Get("SettingQRCodeGradientColor4Selected", false);
            ClassBarcodes.bQRCodeGradientColor5Selected = Preferences.Default.Get("SettingQRCodeGradientColor5Selected", true);
            ClassBarcodes.bQRCodeGradientColor6Selected = Preferences.Default.Get("SettingQRCodeGradientColor6Selected", false);
            ClassBarcodes.cQRCodeGradientDirection = Preferences.Default.Get("SettingQRCodeGradientDirection", "BottomLeftToTopRight");  // None, BottomToTop, BottomLeftToTopRight, LeftToRight, TopLeftToBottomRight, TopToBottom, TopRightToBottomLeft, RightToLeft, BottomRightToTopLeft
            ClassBarcodes.bQRCodeForegroundImage = Preferences.Default.Get("SettingQRCodeForegroundImage", false);
            ClassBarcodes.bQRCodeBackgroundImage = Preferences.Default.Get("SettingQRCodeBackgroundImage", false);
            ClassBarcodes.bBarcodeWithCaption = Preferences.Default.Get("SettingBarcodeWithCaption", false);
            ClassBarcodes.bBarcodeWithCircle = Preferences.Default.Get("SettingBarcodeWithCircle", false);
            ClassBarcodes.cBorderColor = Preferences.Default.Get("SettingBorderColor", "FF000000");
            ClassBarcodes.nBorderWidth = Preferences.Default.Get("SettingBorderWidth", 0);
            ClassBarcodes.bCompressionEnabled = Preferences.Default.Get("SettingCompressionEnabled", false);
            ClassPayloadTypes.cPayloadType = Preferences.Default.Get("SettingPayloadType", ClassPayloadTypes.cPayloadTypeDefault);
            Globals.cLanguage = Preferences.Default.Get("SettingLanguage", "");
            Globals.cLanguageSpeech = Preferences.Default.Get("SettingLanguageSpeech", "");
            Globals.cTheme = Preferences.Default.Get("SettingTheme", "System");
            Globals.nFontSize = Preferences.Default.Get("SettingFontSize", 17d);
            Globals.bLicense = Preferences.Default.Get("SettingLicense", false);

            // Limit the QR code size to a maximum of 5000 pixels to prevent excessive memory usage and potential crashes
            // Before version 1.0.55 the maximum QR code size was 10000 pixels, but it was decreased to 5000 pixels in version 1.0.55
            if (ClassBarcodes.nQRCodeSizePixels > 5000)
            {
                // Default QR code size is 800 pixels, but it can be changed in the settings page
                ClassBarcodes.nQRCodeSizePixels = 800;
                Preferences.Default.Set("SettingQRCodeSizePixels", ClassBarcodes.nQRCodeSizePixels);
            }

            // Set the theme
            Globals.SetTheme();

            // Get and set the user interface language after a first start or reset of the application
            // Do not use 'CurrentUICulture.TwoLetterISOLanguageName' but use 'CurrentCulture.TwoLetterISOLanguageName'
            // because when the application is restarted the CurrentUICulture is set to the current language of the application and not to the current culture of the device.
            try
            {
                if (string.IsNullOrEmpty(Globals.cLanguage))
                {
                    Globals.cLanguage = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

                    // Chinese needs the language code as zh-CN and zh-TW
                    if (Globals.cLanguage == "zh")
                    {
                        Globals.cLanguage = Thread.CurrentThread.CurrentUICulture.Name;
                    }
                }
            }
            catch (Exception)
            {
                Globals.cLanguage = "en";
            }
            finally
            {
                // Save the UI language
                Preferences.Default.Set("SettingLanguage", Globals.cLanguage);
                Debug.WriteLine("MainPage - Globals.cLanguage: " + Globals.cLanguage);
            }

            // Set the text language
            SetTextLanguage();

            // Select the name and index in the barcode list and save the name
            Preferences.Default.Set("SettingBarcodeGeneratorName", ClassBarcodes.cBarcodeGeneratorName);

            // Initialize text to speech and get and set the speech language
            InitializeTextToSpeechAsync();

            // Path and file name of the saved barcode image
            ClassBarcodes.cFileBarcodePng = Path.Combine(FileSystem.Current.CacheDirectory, "barcode_generator.png");
            ClassBarcodes.cFileBarcodeSvg = Path.Combine(FileSystem.Current.CacheDirectory, "barcode_generator.svg");

            // Clear the clipboard
            //Clipboard.Default.SetTextAsync(null);  // For testing

            // Set focus to the editor
            edtTextToCode.Focus();

            // Test for crashes Sentry
            //SentrySdk.CaptureMessage("Hello Sentry");
            //throw new Exception("This is a test exception");

            // Test for GS1 Digital Link generation using the Evebury.Gs1.DigitalLink library
            //ClassEveburyGs1DigitalLink.GenerateGS1DigitalLink();
            //GS1AIData.AddGS1Data();           // Struct
            //ClassGS1AIData.AddGS1Data();      // Record
            //ClassGS1AIData2.AddGS1Data2();    // Class
            //ClassGS1AIData3.AddGS1Data3();    // Struct
            //ClassGS1AIData4.AddGS1Data4();    // Struct
        }

        /// <summary>
        /// Initialize text to speech and get and set the speech language
        /// Must be called in the constructor of the MainPage and not in the ClassSpeech.cs
        /// The InitializeTextToSpeechAsync method is called asynchronously after the UI components are initialized
        /// Once the asynchronous operation completes, the Globals.bTextToSpeechAvailable value is checked, and the UI is updated accordingly
        /// </summary>
        private async void InitializeTextToSpeechAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(Globals.cLanguageSpeech))
                {
                    Globals.cLanguageSpeech = Thread.CurrentThread.CurrentUICulture.Name;
                }
            }
            catch (Exception)
            {
                Globals.cLanguageSpeech = "en-US";
            }

            // Initialize text to speech
            Globals.bTextToSpeechAvailable = await ClassSpeech.InitializeTextToSpeechAsync();

            if (Globals.bTextToSpeechAvailable)
            {
                lblTextToSpeech.IsVisible = true;
                imgbtnTextToSpeech.IsVisible = true;
                lblTextToSpeech.Text = ClassSpeech.GetIsoLanguageSpeechCode();

                // Search the selected language in the cLanguageLocales array
                ClassSpeech.SearchArrayWithSpeechLanguages(Globals.cLanguageSpeech);

                // Save the speech language
                Preferences.Default.Set("SettingLanguageSpeech", Globals.cLanguageSpeech);
            }

            Debug.WriteLine("MainPage - Globals.bTextToSpeechAvailable: " + Globals.bTextToSpeechAvailable);
            Debug.WriteLine("MainPage - Globals.cLanguageSpeech: " + Globals.cLanguageSpeech);
        }

        /// <summary>
        /// Handles the click event for the About page navigation button by canceling any ongoing text-to-speech
        /// operation and navigating asynchronously to the About page.
        /// </summary>
        /// <remarks>This method ensures that any active text-to-speech process is stopped before
        /// navigating to the About page. It performs navigation asynchronously to maintain UI responsiveness.</remarks>
        /// <param name="sender">The source of the event, typically the button that was clicked.</param>
        /// <param name="e">The event data associated with the click event.</param>
        private async void OnPageAboutClicked(object sender, EventArgs e)
        {
            imgbtnTextToSpeech.Source = ClassSpeech.CancelTextToSpeech();
            await Navigation.PushAsync(new PageAbout());
        }

        /// <summary>
        /// Open the PopupPayloadTypes page when the button is clicked if a payload type is allowed and a specific barcode is selected, to fill in the details for the selected payload type before generating the payload and setting it in the editor
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnPagePayloadTypeClicked(object sender, EventArgs e)
        {
            // Show a modal popup to fill in the details for the selected payload type before generating the payload and setting it in the editor
            Page? currentPage = Application.Current?.Windows.Count > 0 ? Application.Current.Windows[0]?.Page : null;
            if (currentPage != null)
            {
                _ = await currentPage.ShowPopupAsync(new PopupPayloadTypes());

                // Check if the popup was canceled by the user
                if (Globals.bPopupCanceled)
                {
                    return;
                }
            }

            OnClearCodeClicked(sender, e);
            edtTextToCode.Text = ClassPayloadTypes.cPayloadResult;

            // If the payload type is SEPA Credit Transfer, show the QR-code immediately after setting the payload result in the editor,
            // otherwise the user can modify the payload result, without effect, because the code is already generated
            if (PopupPayloadTypes.bPayloadSepaCreditTransfer && PopupPayloadTypes.qrCodeImageSource is not null)
            {
                // If the payload type is 'Sepa credit transfer' then use the QRCoder library
                imgQrCodeImage.Source = PopupPayloadTypes.qrCodeImageSource;
                PopupPayloadTypes.qrCodeImageSource = null;

                // Disable/Enable controls
                edtTextToCode.IsEnabled = false;
                btnGenerateCode.IsEnabled = false;
                btnShare.IsEnabled = true;
            }
        }

        /// <summary>
        /// Handles the click event for the page scan button and navigates to the appropriate scanning page based on the
        /// platform.
        /// </summary>
        /// <remarks>Cancels any ongoing text-to-speech operation before navigating. On Windows platforms,
        /// navigates to a ZX scanning page due to a known issue with the native Windows scanner.</remarks>
        /// <param name="sender">The source of the event, typically the button that was clicked.</param>
        /// <param name="e">An object that contains the event data.</param>
        private async void OnPageScanClickedNT(object sender, EventArgs e)
        {
            imgbtnTextToSpeech.Source = ClassSpeech.CancelTextToSpeech();
#if WINDOWS
            /* !!!BUG!!! Error with NuGet package 'zxingcpp' when using the native Windows scanner ???
            Error: if DEBUG && !DISABLE_XAML_GENERATED_BREAK_ON_UNHANDLED_EXCEPTION in file 'App.g.i.cs'
            It has to do with the way the ZXing.Net.Maui library is implemented for Windows and the fact
            that the native Windows scanner is not working properly in this application,
            while it works in the Native sample application */
            //await Navigation.PushAsync(new PageScanNT());
            await Navigation.PushAsync(new PageScanZX());
#else
            await Navigation.PushAsync(new PageScanNT());
#endif
        }

        /// <summary>
        /// On page settings clicked event - navigate to the settings page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnPageSettingsClicked(object sender, EventArgs e)
        {
            imgbtnTextToSpeech.Source = ClassSpeech.CancelTextToSpeech();
            await Navigation.PushAsync(new PageSettings());
        }

        /// <summary>
        /// Set the editor properties for the selected format code
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPickerFormatCodeChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                IList? itemsSource = picker.ItemsSource;
                string? item = itemsSource is not null && itemsSource.Count > selectedIndex
                    ? itemsSource[selectedIndex] as string : null;

                string? selectedName = item is not null
                    ? picker.ItemsSource[selectedIndex] as string : string.Empty;

                ClassBarcodes.cQRCodeType = string.Empty;

                imgQrCodeImage.IsVisible = false;
                bgvBarcode.IsVisible = true;

                imgQrCodeImage.Source = null;
                bgvBarcode.Value = string.Empty;
                bgvBarcode.HeightRequest = 160;
                bgvBarcode.WidthRequest = -1;
                bgvBarcode.MaximumHeightRequest = 280;
                bgvBarcode.MaximumWidthRequest = 600;
                bgvBarcode.HorizontalOptions = LayoutOptions.Fill;
                edtTextToCode.Placeholder = string.Empty;
                edtTextToCode.TextTransform = TextTransform.None;

                edtTextToCode.IsEnabled = true;
                btnGenerateCode.IsEnabled = true;
                btnShare.IsEnabled = false;

                bCompressionAllowed = false;
                bPayloadTypeAllowed = false;
                cBarcodeType = "1D";

                // Properties 1D barcodes
                if (selectedName == ClassBarcodes.cBarcode_CODABAR)
                {
                    edtTextToCode.TextTransform = TextTransform.Uppercase;
                    edtTextToCode.MaxLength = 20;                       // 16 characters plus an additional 4 start/stop characters
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.BarcodeMargin = 4;
                    bgvBarcode.Format = BarcodeFormat.Codabar;
                }

                else if (selectedName == ClassBarcodes.cBarcode_CODE_39)
                {
                    edtTextToCode.TextTransform = TextTransform.Uppercase;
                    edtTextToCode.MaxLength = 43;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.BarcodeMargin = 4;
                    bgvBarcode.Format = BarcodeFormat.Code39;
                }

                else if (selectedName == ClassBarcodes.cBarcode_CODE_93)
                {
                    edtTextToCode.TextTransform = TextTransform.Uppercase;
                    edtTextToCode.MaxLength = 48;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.BarcodeMargin = 4;
                    bgvBarcode.Format = BarcodeFormat.Code93;
                }

                else if (selectedName == ClassBarcodes.cBarcode_CODE_128)
                {
                    edtTextToCode.MaxLength = 48;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.BarcodeMargin = 20;
                    bgvBarcode.Format = BarcodeFormat.Code128;
                }

                else if (selectedName == ClassBarcodes.cBarcode_EAN_8)
                {
                    edtTextToCode.MaxLength = 8;
                    edtTextToCode.Keyboard = Keyboard.Numeric;
                    bgvBarcode.BarcodeMargin = 4;
                    bgvBarcode.Format = BarcodeFormat.Ean8;
                }

                else if (selectedName == ClassBarcodes.cBarcode_EAN_13)
                {
                    edtTextToCode.MaxLength = 13;
                    edtTextToCode.Keyboard = Keyboard.Numeric;
                    bgvBarcode.BarcodeMargin = 4;
                    bgvBarcode.Format = BarcodeFormat.Ean13;
                }

                else if (selectedName == ClassBarcodes.cBarcode_ITF)
                {
                    edtTextToCode.MaxLength = 14;
                    edtTextToCode.Keyboard = Keyboard.Numeric;
                    bgvBarcode.BarcodeMargin = 8;
                    bgvBarcode.Format = BarcodeFormat.Itf;
                }

                else if (selectedName == ClassBarcodes.cBarcode_MSI)
                {
                    edtTextToCode.MaxLength = 255;
                    edtTextToCode.Keyboard = Keyboard.Numeric;
                    bgvBarcode.BarcodeMargin = 10;
                    bgvBarcode.Format = BarcodeFormat.Msi;
                }

                else if (selectedName == ClassBarcodes.cBarcode_PLESSEY)
                {
                    edtTextToCode.TextTransform = TextTransform.Uppercase;
                    edtTextToCode.MaxLength = 16;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.BarcodeMargin = 4;
                    bgvBarcode.Format = BarcodeFormat.Plessey;
                }

                else if (selectedName == ClassBarcodes.cBarcode_UPC_A)
                {
                    edtTextToCode.MaxLength = 12;
                    edtTextToCode.Keyboard = Keyboard.Numeric;
                    bgvBarcode.BarcodeMargin = 0;
                    bgvBarcode.Format = BarcodeFormat.UpcA;
                }

                else if (selectedName == ClassBarcodes.cBarcode_UPC_E)
                {
                    edtTextToCode.MaxLength = 8;
                    edtTextToCode.Keyboard = Keyboard.Numeric;
                    bgvBarcode.BarcodeMargin = 8;
                    bgvBarcode.Format = BarcodeFormat.UpcE;
                }

                // Properties 2D barcodes
                else if (selectedName == ClassBarcodes.cBarcode_AZTEC)
                {
                    edtTextToCode.MaxLength = 1900;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.HeightRequest = 280;
                    bgvBarcode.WidthRequest = 280;
                    bgvBarcode.BarcodeMargin = 2;
                    bgvBarcode.Format = BarcodeFormat.Aztec;
                    cBarcodeType = "2D";
                }

                else if (selectedName == ClassBarcodes.cBarcode_DATA_MATRIX)
                {
                    edtTextToCode.MaxLength = 1500;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.HeightRequest = 280;
                    bgvBarcode.WidthRequest = 280;
                    bgvBarcode.BarcodeMargin = 2;
                    bgvBarcode.Format = BarcodeFormat.DataMatrix;
                    cBarcodeType = "2D";
                }

                else if (selectedName == ClassBarcodes.cBarcode_PDF_417)
                {
                    edtTextToCode.MaxLength = 1100;
                    edtTextToCode.Keyboard = Keyboard.Default;
#if WINDOWS
                    bgvBarcode.BarcodeMargin = 25;
#else
                    bgvBarcode.BarcodeMargin = 14;
#endif
                    bgvBarcode.Format = BarcodeFormat.Pdf417;
                    cBarcodeType = "2D";
                }

                else if (selectedName == ClassBarcodes.cBarcode_QR_CODE)        // Model 2 - ECCLevel.Quartile
                {
                    edtTextToCode.MaxLength = 3993;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.IsVisible = false;
                    imgQrCodeImage.IsVisible = true;
                    bCompressionAllowed = true;
                    bPayloadTypeAllowed = true;
                    cBarcodeType = "QRcode";
                }

                else if (selectedName == ClassBarcodes.cBarcode_QR_CODE_IMAGE)  // Model 2 - ECCLevel.High
                {
                    edtTextToCode.MaxLength = 3057;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.IsVisible = false;
                    imgQrCodeImage.IsVisible = true;
                    bCompressionAllowed = true;
                    bPayloadTypeAllowed = true;
                    cBarcodeType = "QRcode";
                }

                else if (selectedName == ClassBarcodes.cBarcode_ART_QR_CODE)  // Model 2 - ECCLevel.High
                {
                    edtTextToCode.MaxLength = 3057;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.IsVisible = false;
                    imgQrCodeImage.IsVisible = true;
                    bCompressionAllowed = true;
                    bPayloadTypeAllowed = true;
                    cBarcodeType = "ArtQRcode";
                }

                else if (selectedName == ClassBarcodes.cBarcode_MICRO_QR_CODE)  // Version M4 - ECCLevel.Low
                {
                    edtTextToCode.MaxLength = 35;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.IsVisible = false;
                    imgQrCodeImage.IsVisible = true;
                    cBarcodeType = "QRcode2";
                }

                else if (selectedName == ClassBarcodes.cBarcode_ART_MICRO_QR_CODE)  // Version M3/M4 ? - ECCLevel.Medium
                {
                    edtTextToCode.MaxLength = 30;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.IsVisible = false;
                    imgQrCodeImage.IsVisible = true;
                    cBarcodeType = "ArtQRcode2";
                }

                else if (selectedName == ClassBarcodes.cBarcode_RMQR_CODE)  // 
                {
                    edtTextToCode.MaxLength = 361;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.IsVisible = false;
                    imgQrCodeImage.IsVisible = true;
                    cBarcodeType = "QRcode2";
                }

                else if (selectedName == ClassBarcodes.cBarcode_ART_RMQR_CODE)  // 
                {
                    edtTextToCode.MaxLength = 178;
                    edtTextToCode.Keyboard = Keyboard.Default;
                    bgvBarcode.IsVisible = false;
                    imgQrCodeImage.IsVisible = true;
                    cBarcodeType = "ArtQRcode2";
                }

                //else if (selectedName == ClassBarcodes.cBarcode_CIRCULAR_QR_CODE)        // Model 2 - ECCLevel.Quartile
                //{
                //    edtTextToCode.MaxLength = 3993;
                //    edtTextToCode.Keyboard = Keyboard.Default;
                //    bgvBarcode.IsVisible = false;
                //    imgQrCodeImage.IsVisible = true;
                //    bCompressionAllowed = true;
                //    bPayloadTypeAllowed = true;
                //    cBarcodeType = "QRcode";
                //}

                //else if (selectedName == ClassBarcodes.cBarcode_ART_CIRCULAR_QR_CODE)  // Model 2 - ECCLevel.High
                //{
                //    edtTextToCode.MaxLength = 3057;
                //    edtTextToCode.Keyboard = Keyboard.Default;
                //    bgvBarcode.IsVisible = false;
                //    imgQrCodeImage.IsVisible = true;
                //    bCompressionAllowed = true;
                //    bPayloadTypeAllowed = true;
                //    cBarcodeType = "ArtQRcode";
                //}

                // Set the payload type button enabled if a specific payload type is allowed for the selected barcode format
                imgbtnPayloadType.IsEnabled = bPayloadTypeAllowed;

                // Set the placeholder text for the editor based on the selected format code
                SetEditorPlaceholder();

                // Set focus to the editor
                edtTextToCode.Focus();

                // If a payload type is allowed and a specific barcode is selected set the button text to payloads and disable the text input
                if (bPayloadTypeAllowed)
                {
                    OnClearCodeClicked(sender, e);
                }
            }
        }

        /// <summary>
        /// Set the placeholder text for the editor based on the selected format code
        /// Used once te set the placeholder text initially when the format code is selected
        /// and once when the language is changed to update the placeholder text with the correct language
        /// </summary>
        private void SetEditorPlaceholder()
        {
            int selectedIndex = pckFormatCodeGenerator.SelectedIndex;
            IList? itemsSource = pckFormatCodeGenerator.ItemsSource;

            string? item = itemsSource is not null && itemsSource.Count > selectedIndex
                ? itemsSource[selectedIndex] as string : null;

            string? selectedName = item is not null
                ? pckFormatCodeGenerator.ItemsSource[selectedIndex] as string : string.Empty;

            // Placeholder text for 1D barcodes
            if (selectedName == ClassBarcodes.cBarcode_CODABAR)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} 20\n{CodeLang.AllowedChar_Text} {cAllowedCharactersCodabar}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_CODE_39)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} 43\n{CodeLang.AllowedChar_Text} {cAllowedCharactersCode39_93}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_CODE_93)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} 48\n{CodeLang.AllowedChar_Text} {cAllowedCharactersCode39_93}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_CODE_128)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} 48";
            }

            else if (selectedName == ClassBarcodes.cBarcode_EAN_8)
            {
                edtTextToCode.Placeholder = $"{CodeLang.NumberOfDigits_Text} 8";
            }

            else if (selectedName == ClassBarcodes.cBarcode_EAN_13)
            {
                edtTextToCode.Placeholder = $"{CodeLang.NumberOfDigits_Text} 13";
            }

            else if (selectedName == ClassBarcodes.cBarcode_ITF)
            {
                edtTextToCode.Placeholder = $"{CodeLang.NumberOfDigits_Text} 2-14";
            }

            else if (selectedName == ClassBarcodes.cBarcode_MSI)
            {
                edtTextToCode.Placeholder = $"{CodeLang.NumberOfDigits_Text} 1-255";
            }

            else if (selectedName == ClassBarcodes.cBarcode_PLESSEY)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} 16\n{CodeLang.AllowedChar_Text} {cAllowedCharactersHex}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_UPC_A)
            {
                edtTextToCode.Placeholder = $"{CodeLang.NumberOfDigits_Text} 12";
            }

            else if (selectedName == ClassBarcodes.cBarcode_UPC_E)
            {
                edtTextToCode.Placeholder = $"{CodeLang.NumberOfDigits_Text} 8";
            }

            // Placeholder text for 2D barcodes
            else if (selectedName == ClassBarcodes.cBarcode_AZTEC)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {1900.ToString("N0", CultureInfo.CurrentCulture)}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_DATA_MATRIX)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {1500.ToString("N0", CultureInfo.CurrentCulture)}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_PDF_417)
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {1100.ToString("N0", CultureInfo.CurrentCulture)}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_QR_CODE)        // Model 2 - ECCLevel.Quartile
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text,
                    3993.ToString("N0", CultureInfo.CurrentCulture), 2420.ToString("N0", CultureInfo.CurrentCulture),
                    1663.ToString("N0", CultureInfo.CurrentCulture), 1024.ToString("N0", CultureInfo.CurrentCulture))}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_QR_CODE_IMAGE)  // Model 2 - ECCLevel.High
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text,
                    3057.ToString("N0", CultureInfo.CurrentCulture), 1852.ToString("N0", CultureInfo.CurrentCulture),
                    1273.ToString("N0", CultureInfo.CurrentCulture), 784.ToString("N0", CultureInfo.CurrentCulture))}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_ART_QR_CODE)    // Model 2 - ECCLevel.High
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text,
                    3057.ToString("N0", CultureInfo.CurrentCulture), 1852.ToString("N0", CultureInfo.CurrentCulture),
                    1273.ToString("N0", CultureInfo.CurrentCulture), 784.ToString("N0", CultureInfo.CurrentCulture))}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_MICRO_QR_CODE)  // Version M4 - ECCLevel.Low
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text, 35, 21, 15, 9)}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_ART_MICRO_QR_CODE)  // Version M3/M4 ? - ECCLevel.Medium
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text, 30, 18, 13, 8)}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_RMQR_CODE)  // Version 31 - ECCLevel.Medium
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text, 361, 219, 150, 92)}";
            }

            else if (selectedName == ClassBarcodes.cBarcode_ART_RMQR_CODE)  // Version 31 - ECCLevel.High
            {
                edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text, 178, 108, 74, 46)}";
            }

            //else if (selectedName == ClassBarcodes.cBarcode_CIRCULAR_QR_CODE)        // Model 2 - ECCLevel.Quartile
            //{
            //    edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text,
            //        3993.ToString("N0", CultureInfo.CurrentCulture), 2420.ToString("N0", CultureInfo.CurrentCulture),
            //        1663.ToString("N0", CultureInfo.CurrentCulture), 1024.ToString("N0", CultureInfo.CurrentCulture))}";
            //}

            //else if (selectedName == ClassBarcodes.cBarcode_ART_CIRCULAR_QR_CODE)    // Model 2 - ECCLevel.High
            //{
            //    edtTextToCode.Placeholder = $"{CodeLang.MaximumCharacters_Text} {string.Format(CodeLang.MaximumCharactersNABK_Text,
            //        3057.ToString("N0", CultureInfo.CurrentCulture), 1852.ToString("N0", CultureInfo.CurrentCulture),
            //        1273.ToString("N0", CultureInfo.CurrentCulture), 784.ToString("N0", CultureInfo.CurrentCulture))}";
            //}

            else
            {
                edtTextToCode.Placeholder = string.Empty;
            }
        }

        /// <summary>
        /// OnGenerateCodeClicked event
        /// Validate the text input and set the format for the selected format code and generate the barcode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnGenerateCodeClicked(object sender, EventArgs e)
        {
            // Hide the keyboard
            edtTextToCode.IsEnabled = false;
            edtTextToCode.IsEnabled = true;

            // Ensure any existing barcode files are deleted before generating new ones to avoid confusion and manage storage
            ClassFileUtilities.DeleteFileIfExists(ClassBarcodes.cFileBarcodePng);
            ClassFileUtilities.DeleteFileIfExists(ClassBarcodes.cFileBarcodeSvg);
            ClassFileUtilities.DeleteFileInCache(ClassBarcodes.cFileBarcodePng);
            ClassFileUtilities.DeleteFileInCache(ClassBarcodes.cFileBarcodeSvg);

            // Set the barcode colors
            bgvBarcode.ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg);
            bgvBarcode.BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg);

            // Miscellaneous
            btnShare.IsEnabled = false;
            bgvBarcode.Value = string.Empty;
            cBarcodeCaption = string.Empty;
            imgQrCodeImage.Source = null;
            Globals.bPopupCanceled = false;

            // Validate the input
            if (string.IsNullOrEmpty(edtTextToCode.Text))
            {
                _ = edtTextToCode.Focus();
                return;
            }

            string cTextToCode = edtTextToCode.Text.Trim();
            int nLenTextToCode = cTextToCode.Length;

            if (nLenTextToCode == 0)
            {
                return;
            }

            int selectedIndex = pckFormatCodeGenerator.SelectedIndex;

            IList? itemsSource = pckFormatCodeGenerator.ItemsSource;
            string? item = itemsSource is not null && itemsSource.Count > selectedIndex
                ? itemsSource[selectedIndex] as string : null;

            string? selectedName = item is not null
                ? pckFormatCodeGenerator.ItemsSource[selectedIndex] as string : string.Empty;

            // Validate the text input and set the format
            // The maximum number of characters due to the different encoding modes and error correction levels
            // Validate the text input and set the format
            if (selectedIndex != -1)
            {
                ClassBarcodeValidationResult validation = await BarcodeValidationService.ValidateAsync(selectedName!, cTextToCode, nLenTextToCode);

                if (!validation.Success)
                {
                    // If there is a specific formatted error message, show it
                    if (!string.IsNullOrEmpty(validation.ErrorMessage))
                    {
                        DisplayErrorMessage(validation.ErrorMessage);
                    }

                    _ = edtTextToCode.Focus();
                    bgvBarcode.Value = string.Empty;
                    return;
                }

                // Use validated/possibly modified text
                cTextToCode = validation.Text;
                edtTextToCode.Text = cTextToCode;

                // Set the barcode caption to the payload caption if it is not empty, otherwise use the validation caption
                if (ClassPayloadTypes.cPayloadCaption != string.Empty)
                {
                    cBarcodeCaption = ClassPayloadTypes.cPayloadCaption;
                }
                else
                {
                    cBarcodeCaption = validation.Caption;
                }
            }

            // Generate the barcode
            await GenerateBarcodeAsync(selectedName!, cTextToCode);

            // Reset the barcode caption to an empty string after generating the barcode to avoid retaining any previous caption for subsequent barcode generations
            cBarcodeCaption = string.Empty;
            ClassPayloadTypes.cPayloadCaption = string.Empty;
        }

        /// <summary>
        /// Generate the barcode based on the selected format and the input text
        /// </summary>
        /// <param name="selectedName">The name of the selected barcode format.</param>
        /// <param name="cTextToCode">The text to encode into the barcode.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task GenerateBarcodeAsync(string selectedName, string cTextToCode)
        {
            // Start the activity indicator
            activityIndicator.IsVisible = true;
            activityIndicator.IsRunning = true;
            await Task.Delay(200);

            // Enable controls
            edtTextToCode.IsEnabled = true;
            btnGenerateCode.IsEnabled = true;

            // Compress then encode (gzip->base64) to reduce bytes and allow encoding larger text content than the QR code
            // would normally allow, at the cost of requiring a custom decoder on the scanning side
            if (ClassBarcodes.bCompressionEnabled && bCompressionAllowed)
            {
                cTextToCode = ClassCompression.CompressToBase64(cTextToCode);
            }

            try
            {
                // For testing crashes - DivideByZeroException
                //int divByZero = 51 / int.Parse("0");

                // Generate the Art QR code using the ClassArtQRCode class, which uses the SkiaSharp.QrCode library
                if (selectedName == ClassBarcodes.cBarcode_ART_QR_CODE || selectedName == ClassBarcodes.cBarcode_ART_MICRO_QR_CODE || selectedName == ClassBarcodes.cBarcode_ART_RMQR_CODE)
                {
                    ClassBarcodes.cQRCodeType = selectedName;

                    // Generate the Art QR code using the ClassArtQRCode class, which uses the SkiaSharp.QrCode library
                    ImageSource? qrImage = await ClassArtQRCode.GenerateArtQrCodeAsync(cTextToCode);
                    imgQrCodeImage.Source = qrImage;

                    if (qrImage is not null)
                    {
                        // Add a caption and save the barcode to a PNG file
                        await ClassBarcodeCaption.AddBarcodeCaptionFileAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng, cBarcodeCaption, cBarcodeType);

                        // Add a circle around the QR code using the ClassBarcodeCircle class
                        if (selectedName != ClassBarcodes.cBarcode_ART_RMQR_CODE)
                        {
                            ClassBarcodeCircle.DrawOuterCircleFromFile(ClassBarcodes.cFileBarcodePng, ClassBarcodes.cCodeColorBgArtQRCode, ClassBarcodes.cBorderColor, ClassBarcodes.nBorderWidth);
                        }

                        // Set the image source to the saved file to display it in the Image control
                        await ClassUtilities.SetImageSourceAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng);
                    }
                }

                // Generate the QR code with an image using the SkiaSharp.QrCode library
                else if (selectedName == ClassBarcodes.cBarcode_QR_CODE_IMAGE)
                {
                    ClassBarcodes.cQRCodeType = selectedName;

                    ImageSource? qrImage = await ClassQRCodeImage.GenerateQrCodeImageAsync(cTextToCode);
                    imgQrCodeImage.Source = qrImage;

                    if (qrImage is not null)
                    {
                        // Save the barcode with caption to a PNG file
                        await ClassBarcodeCaption.AddBarcodeCaptionFileAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng, cBarcodeCaption, cBarcodeType);
                    }
                }

                // Generate the QR code using the SkiaSharp.QrCode library
                else if (selectedName == ClassBarcodes.cBarcode_QR_CODE)
                {
                    ClassBarcodes.cQRCodeType = selectedName;

                    ImageSource? qrImage = await ClassQRCodes.GenerateQrCodeAsync(cTextToCode);
                    imgQrCodeImage.Source = qrImage;

                    if (qrImage is not null)
                    {
                        // Add a caption and save the barcode to a PNG file
                        await ClassBarcodeCaption.AddBarcodeCaptionFileAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng, cBarcodeCaption, cBarcodeType);

                        // Add a circle around the QR code using the ClassBarcodeCircle class
                        ClassBarcodeCircle.DrawOuterCircleFromFile(ClassBarcodes.cFileBarcodePng, ClassBarcodes.cCodeColorBg, ClassBarcodes.cBorderColor, ClassBarcodes.nBorderWidth);

                        // Set the image source to the saved file to display it in the Image control
                        await ClassUtilities.SetImageSourceAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng);
                    }
                }

                // Generate the Micro QR code using the SkiaSharp.QrCode library
                else if (selectedName == ClassBarcodes.cBarcode_MICRO_QR_CODE)
                {
                    ClassBarcodes.cQRCodeType = selectedName;

                    ImageSource? qrImage = await ClassQRCodes.GenerateMicroQrCodeAsync(cTextToCode);
                    imgQrCodeImage.Source = qrImage;

                    if (qrImage is not null)
                    {
                        // Add a caption and save the barcode to a PNG file
                        await ClassBarcodeCaption.AddBarcodeCaptionFileAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng, cBarcodeCaption, cBarcodeType);

                        // Add a circle around the QR code using the ClassBarcodeCircle class
                        ClassBarcodeCircle.DrawOuterCircleFromFile(ClassBarcodes.cFileBarcodePng, ClassBarcodes.cCodeColorBg, ClassBarcodes.cBorderColor, ClassBarcodes.nBorderWidth);

                        // Set the image source to the saved file to display it in the Image control
                        await ClassUtilities.SetImageSourceAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng);
                    }
                }

                // Generate the rMQR code using the SkiaSharp.QrCode library
                else if (selectedName == ClassBarcodes.cBarcode_RMQR_CODE)
                {
                    ClassBarcodes.cQRCodeType = selectedName;

                    ImageSource? qrImage = await ClassQRCodes.GenerateRMQRCodeAsync(cTextToCode);
                    imgQrCodeImage.Source = qrImage;

                    if (qrImage is not null)
                    {
                        // Save the barcode with caption to a PNG file
                        await ClassBarcodeCaption.AddBarcodeCaptionFileAsync(bgvBarcode, imgQrCodeImage, ClassBarcodes.cFileBarcodePng, cBarcodeCaption, cBarcodeType);
                    }
                }

                // Generate the other barcodes using the BarcodeView control from the ZXing.Net.MAUI library
                else
                {
                    // Set the value of the BarcodeView control to generate the barcode
                    bgvBarcode.Value = cTextToCode;

                    // Save the barcode with caption to a PNG file
                    await ClassBarcodeCaption.AddBarcodeCaptionScreenAsync(bgvBarcode, imgQrCodeImage, cBarcodeCaption, cBarcodeType);
                }
            }
            catch (Exception ex)
            {
                _ = SentrySdk.CaptureException(ex);

                bgvBarcode.Value = string.Empty;
#if DEBUG
                await RestartApplicationAsync($"{ex.Message}\n\n{ex.StackTrace}");
#else
                await RestartApplicationAsync(ex.Message);
#endif
            }

            btnShare.IsEnabled = true;

            // Stop the activity indicator
            // !!!BUG!!! iOS: sometimes the activity indicator keeps visible after generating a code,
            // even after setting IsRunning to false. Setting IsVisible to false as well seems to fix this issue.
            // This does not happen on Android and Windows.
            activityIndicator.IsRunning = false;
            activityIndicator.IsVisible = false;
        }

        /// <summary>
        /// OnClearCodeClicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnClearCodeClicked(object sender, EventArgs e)
        {
            edtTextToCode.Text = string.Empty;
            bgvBarcode.Value = string.Empty;
            imgQrCodeImage.Source = null;

            edtTextToCode.IsEnabled = true;
            btnGenerateCode.IsEnabled = true;
            btnShare.IsEnabled = false;

            _ = edtTextToCode.Focus();
        }

        /// <summary>
        /// Display an error message
        /// </summary>
        /// <param name="cMessage">The error message to display.</param>
        private void DisplayErrorMessage(string cMessage)
        {
            _ = DisplayAlertAsync(CodeLang.ErrorTitle_Text, cMessage, CodeLang.ButtonClose_Text);

            _ = edtTextToCode.Focus();
        }

        /// <summary>
        /// Display an error message and restart the application
        /// </summary>
        /// <param name="cErrorMessage">The error message to display before restarting the application.</param>
        private async Task RestartApplicationAsync(string cErrorMessage)
        {
            await DisplayAlertAsync(CodeLang.ErrorTitle_Text, $"{cErrorMessage}\n{CodeLang.RestartApp_Text}", CodeLang.ButtonClose_Text);

            Application.Current!.Windows[0].Page = new AppShell();
        }

        /// <summary>
        /// Show license using the Loaded event of the MainPage.xaml
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnPageLoaded(object sender, EventArgs e)
        {
            // Show license
            if (!Globals.bLicense)
            {
                Globals.bLicense = await Application.Current!.Windows[0].Page!.DisplayAlertAsync(CodeLang.LicenseTitle_Text, cLicense, CodeLang.Agree_Text, CodeLang.Disagree_Text);

                if (Globals.bLicense)
                {
                    Preferences.Default.Set("SettingLicense", true);
                }
                else
                {
#if IOS
                    //Thread.CurrentThread.Abort();  // Not allowed in iOS
                    imgbtnAbout.IsEnabled = false;
                    imgbtnScanNT.IsEnabled = false;
                    imgbtnSettings.IsEnabled = false;
                    btnGenerateCode.IsEnabled = false;

                    await DisplayAlertAsync(CodeLang.LicenseTitle_Text, CodeLang.CloseApplication_Text, CodeLang.ButtonClose_Text);
#else
                    Application.Current.Quit();
#endif
                }
            }
        }

        /// <summary>
        /// Set text and speech language and the generator format using the Appearing event of the MainPage.xaml
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPageAppearing(object sender, EventArgs e)
        {
            // Set the text language
            if (Globals.bLanguageChanged)
            {
                SetTextLanguage();
                Globals.bLanguageChanged = false;
            }

            // Set the speech language
            lblTextToSpeech.Text = ClassSpeech.GetIsoLanguageSpeechCode();

            // Set the selected generator format in the picker
            if (!Globals.bPopupOpened)
            {
                pckFormatCodeGenerator.SelectedIndex = ClassBarcodes.nBarcodeGeneratorIndex;
                Globals.bPopupOpened = false;
            }
        }

        /// <summary>
        ///  On page disappearing event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnPageDisappearing(object sender, EventArgs e)
        {
            // Hide the soft keyboard when the page disappears
            if (edtTextToCode.IsSoftInputShowing())
            {
                await edtTextToCode.HideSoftInputAsync(System.Threading.CancellationToken.None);
            }
        }

        /// <summary>
        /// Button share event - make screenshot of the barcode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnShareClicked(object sender, EventArgs e)
        {
            try
            {
                // Share the barcode as image files - 1 PNG and 1 SVG file
                if (File.Exists(ClassBarcodes.cFileBarcodePng) && File.Exists(ClassBarcodes.cFileBarcodeSvg))
                {
                    await ClassFileUtilities.ShareMultipleFilesAsync(ClassBarcodes.cFileBarcodePng, ClassBarcodes.cFileBarcodeSvg);
                }

                // Share the barcode as an image file - 1 PNG file
                else if (File.Exists(ClassBarcodes.cFileBarcodePng))
                {
                    await ClassFileUtilities.OpenShareInterfaceAsync(ClassBarcodes.cFileBarcodePng);
                }
            }
            catch (Exception ex)
            {
                // Sometimes an InvalidCastException when running on a MacBook Air M1:
                // System.InvalidCastException: Unable to cast object of type 'Foundation.NSString' to type 'Foundation.NSExtensionItem'.
                SentrySdk.CaptureException(ex);
#if DEBUG
                await DisplayAlertAsync("OnShareClicked", ex.Message, CodeLang.ButtonClose_Text);
#endif
            }
        }

        /// <summary>
        /// Put text in the chosen language in the controls
        /// </summary>
        private void SetTextLanguage()
        {
            // Set the current UI culture of the selected language
            Globals.SetCultureSelectedLanguage(Globals.cLanguage);

            // Set the global font size
            Globals.SetGlobalFontSize();

            // Set the flow direction of the text elements
            Globals.SetFlowDirection(this);

            // Initialize the barcode formats and payload types to update the names in the selected language
            ClassBarcodes.InitializeBarcodeFormats();
#if WINDOWS
            pckFormatCodeGenerator.ItemsSource = ClassBarcodes.GetFormatCodeListGenerator_ZX_Windows();
#else
            pckFormatCodeGenerator.ItemsSource = ClassBarcodes.GetFormatCodeListGenerator_ZX();
#endif
            ClassPayloadTypes.InitializePayloadTypes();

            // Select the name and index in the barcode list and save the name
            ClassBarcodes.SelectBarcodeGeneratorNameIndex(pckFormatCodeGenerator);

            cLicense = $"{CodeLang.License_Text}\n\n{CodeLang.LicenseMit2_Text}";

            if (pckFormatCodeGenerator.SelectedIndex >= 0)
            {
                // Set the placeholder text for the editor based on the selected format code after the language has been changed
                SetEditorPlaceholder();
            }
            else
            {
                edtTextToCode.Placeholder = string.Empty;
            }
        }

        /// <summary>
        /// Button text to speech event - Convert text to speech
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnTextToSpeechClicked(object sender, EventArgs e)
        {
            // Cancel the text to speech
            if (Globals.bTextToSpeechIsBusy)
            {
                imgbtnTextToSpeech.Source = ClassSpeech.CancelTextToSpeech();
                return;
            }

            // Convert the text to speech
            _ = ClassSpeech.ConvertTextToSpeechAsync(imgbtnTextToSpeech, edtTextToCode.Text);
        }

        /// <summary>
        /// Paste text from the clipboard clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnPasteFromClipboardClicked(object sender, EventArgs e)
        {
            await ClassUtilities.PasteFromClipboardAsync(edtTextToCode);
        }

        /*
        /// <summary>
        /// Generate the barcode to a file using the ZXing.Net.MAUI library
        /// </summary>
        /// <param name="selectedName"></param>
        /// <param name="cTextToCode"></param>
        private static async Task GenerateBarcodesToFileZXingAsync(string selectedName, string cTextToCode)
        {
            string filePath = ClassBarcodes.cFileBarcodePng;

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                // Properties 1D barcodes
                if (selectedName == ClassBarcodes.cBarcode_CODABAR)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Codabar,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_CODE_39)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Code39,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_CODE_93)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Code93,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_CODE_128)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Code128,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_EAN_8)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Ean8,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_EAN_13)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Ean13,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_ITF)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Itf,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_MSI)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Msi,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_PLESSEY)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Plessey,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_UPC_A)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.UpcA,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_UPC_E)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.UpcE,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                // Properties 2D barcodes
                else if (selectedName == ClassBarcodes.cBarcode_AZTEC)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Aztec,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Height = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_DATA_MATRIX)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.DataMatrix,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Height = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }

                else if (selectedName == ClassBarcodes.cBarcode_PDF_417)
                {
                    await global::ZXing.Net.Maui.BarcodeGenerator.WriteToFileAsync(cTextToCode, filePath,
                        new BarcodeGeneratorOptions
                        {
                            Format = BarcodeFormat.Pdf417,
                            Width = ClassBarcodes.nQRCodeSizePixels,
                            Margin = 4,
                            ForegroundColor = Color.FromArgb(ClassBarcodes.cCodeColorFg),
                            BackgroundColor = Color.FromArgb(ClassBarcodes.cCodeColorBg)
                        });
                }
            });
        }*/
    }
}

/*
    // Generate the barcode using the ZXing.Net.MAUI library and save it to a file
    // !!! BUG!!! The ZXing.Net.MAUI library gives an unresolved error when creating 1 to 10 barcodes after
    // each other, so the app has to be restarted when using the GenerateBarcodesToFileZXingAsync method,
    // so we use the BarcodeView CaptureAsync method to generate the barcode and save it to a file instead.

    await GenerateBarcodesToFileZXingAsync(selectedName, cTextToCode);

    // Save the barcode with caption to a PNG file
    if (ClassBarcodes.bBarcodeWithCaption && !string.IsNullOrEmpty(ClassBarcodes.cBarcodeCaption) && File.Exists(ClassBarcodes.cFileBarcodePng))
    {
        string cFile = await ClassBarcodeCaption.SaveBarcodeWithCaptionFromFileAsync(ClassBarcodes.cFileBarcodePng, ClassBarcodes.cBarcodeCaption, ClassBarcodes.cFileBarcodePng);

        // Set the image source to the saved file to display it in the Image control
        if (!string.IsNullOrEmpty(cFile))
        {
            bgvBarcode.Value = string.Empty;    // Clear the BarcodeView value to avoid displaying the barcode twice
            imgQrCodeImage.IsVisible = true;
            imgQrCodeImage.Source = cFile;      // Set the Image control source to the saved file
        }
    }
*/
