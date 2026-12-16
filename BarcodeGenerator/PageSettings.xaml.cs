using CommunityToolkit.Maui.Extensions;

namespace BarcodeGenerator
{
    public sealed partial class PageSettings : ContentPage
    {
        // Local variables
        private const string cDecimalCharacters = "0123456789";
        private readonly Stopwatch stopWatch = new();
        private string searchKeyGenerator = string.Empty;
        private string searchKeyScanner = string.Empty;
        private string searchKeyPayloadType = string.Empty;

        public PageSettings()
        {
            // Name of the current page
            Globals.cCurrentPage = "PageSettings";

            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                SentrySdk.CaptureException(ex);
#if DEBUG            
                DisplayAlertAsync("InitializeComponent: PageSettings", ex.Message, "OK");
#endif
                return;
            }

            // Respond to the theme change 
            Application.Current?.RequestedThemeChanged += (s, a) =>
            {
                // Format the text with the current values and colors based on the theme and language
                FormatText();
            };
            //#if IOS
            //            // !!!BUG!!! in iOS since .NET 11 ???: The ColumnDefinitions in the Style 'gridStyleSettings' are
            //            // not applied correctly, so they are defined here in the code behind to workaround this issue.
            //            // Bug: Microsoft.Maui.Controls version 11.0.10 and 11.0.20
            //            // Have to downgrade to Microsoft.Maui.Controls version 11.0.0 and CommunityToolkit.Maui version 17.0.0
            //            grdSettings.ColumnDefinitions.Clear();

            //            if (DeviceInfo.Idiom == DeviceIdiom.Phone)
            //            {
            //                grdSettings.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            //                grdSettings.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
            //                grdSettings.Margin = new Thickness(15, 0, 15, 0);

            //            }
            //            else    // idiom == DeviceIdiom.Tablet or DeviceIdiom.Desktop
            //            {
            //                grdSettings.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(290) });
            //                grdSettings.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) });
            //                grdSettings.Margin = new Thickness(90, 0, 90, 0);
            //            }
            //#endif

#if ANDROID
            // Android !!!BUG!!! SafeAreaEdges not behaving as expected #33922 - https://github.com/dotnet/maui/issues/33922
            // A padding with a height of 50 at the bottom is added to the grid to workaround this issue and push the content
            // above the navigation bar on Android when the entry is unfocused and the soft input keyboard is hidden.
            // Happens when the 'Entry ReturnType' is set to 'Done' and the soft keyboard is hiding after pressing 'Done'.
            // Workaround: use always 'Next' and handle the focus in the GoToNextField method to go to the next field or unfocus the last field.
            // Happens most with the Microsoft SwiftKey keyboard, the Samsung and Google keyboards have it less or not at all.
            //entHexColorBg.ReturnType = ReturnType.Next;
#endif

            // Put text in the chosen language in the controls and variables
            SetLanguage();

            // Select the current language in the picker
            pckLanguage.SelectedIndex = Globals.cLanguage switch
            {
                "ar" => 0,      // العربية (al'Arabiyyeẗ) - Arabic
                "id" => 1,      // Bahasa Indonesia
                "bn" => 2,      // বাংলা (Bāŋlā) - Bengali
                "cs" => 3,      // Čeština - Czech
                "da" => 4,      // Dansk - Danish
                "de" => 5,      // Deutsch - German
                "el" => 6,      // Ελληνικά (Elliniká) - Greek
                "es" => 8,      // Español - Spanish
                "fr" => 9,      // Français - French
                "ko" => 10,     // 한국어 (Hangugeo) - Korean
                "hi" => 11,     // हिन्दी (Hindī)
                "it" => 12,     // Italiano - Italian
                "hu" => 13,     // Magyar - Hungarian
                "nl" => 14,     // Nederlands - Dutch
                "ja" => 15,     // 日本語 (Nihongo) - Japanese
                "nb" => 16,     // Norsk Bokmål - Norwegian Bokmål
                "pl" => 17,     // Polski - Polish
                "pt" => 18,     // Português - Portuguese
                "ro" => 19,     // Română - Romanian
                "ru" => 20,     // Русский язык (Russkiĭ âzyk) - Russian
                "fi" => 21,     // Suomi - Finnish
                "sv" => 22,     // Svenska - Swedish
                "vi" => 23,     // Tiếng Việt (Việt ngữ) - Vietnamese
                "tr" => 24,     // Türkçe - Turkish
                "ur" => 25,     // اُردُو (Urduw) - Urdu
                "uk" => 26,     // Українська (Ukraїnska) - Ukrainian
                "zh-TW" => 27,  // 中文 (Zhōngguó rén) - Chinese traditional
                "zh-CN" => 28,  // 中文 (Zhōngwén) - Chinese simplified
                _ => 7,         // English
            };

            // Fill the picker with the speech languages and select the current language in the picker
            ClassSpeech.FillPickerWithSpeechLanguages(pckLanguageSpeech);

            // Select the current theme in the picker
            pckTheme.SelectedIndex = Globals.cTheme switch
            {
                "Light" => 1,   // Light
                "Dark" => 2,    // Dark
                _ => 0          // System
            };

            // Initialize the barcode formats in the ClassBarcodes class to update the format names in the selected language
            ClassBarcodes.InitializeBarcodeSearchFormats();

            // Set the current colors in the box view
            bxvColorFg.Color = Color.FromArgb(ClassBarcodes.cCodeColorFg);
            bxvColorBg.Color = Color.FromArgb(ClassBarcodes.cCodeColorBg);
            bxvBorderColor.Color = Color.FromArgb(ClassBarcodes.cBorderColor);

            // Set the QR code image size to update the switch and entry
            swtQRCodeSizeVariable.IsToggled = ClassBarcodes.bQRCodeSizeVariable;
            entQRCodeSizePixels.Text = ClassBarcodes.nQRCodeSizePixels.ToString();
            stpQRCodeSizeModulesHeight.Value = ClassBarcodes.nQRCodeSizeModulesHeight;

            // Set the barcode with caption variable to update the switch
            swtBarcodeWithCaption.IsToggled = ClassBarcodes.bBarcodeWithCaption;
            swtBarcodeWithCircle.IsToggled = ClassBarcodes.bBarcodeWithCircle;

            // Set the text compression variable to update the switch
            swtCompressionEnabled.IsToggled = ClassBarcodes.bCompressionEnabled;

            // Set the QR code quiet zone size, image size and image size border to update the sliders
            sldBorderWidth.Value = ClassBarcodes.nBorderWidth;
            sldQRCodeQuietZoneSizeCircle.Value = ClassBarcodes.nQRCodeQuietZoneSizeCircle;
            sldQRCodeQuietZoneSize.Value = ClassBarcodes.nQRCodeQuietZoneSize;
            sldQRCodeQuietZoneSize2.Value = ClassBarcodes.nQRCodeQuietZoneSize2;
            sldQRCodeImageSize.Value = ClassBarcodes.nQRCodeImageSizePercent;
            sldQRCodeImageSizeBorder.Value = ClassBarcodes.nQRCodeImageSizeBorder;

            // Set the slider font size
            sldFontSize.Value = Globals.nFontSize;

            // Start the stopWatch for resetting all the settings
            stopWatch.Start();
        }

        /// <summary>
        /// Picker language clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPickerLanguageChanged(object sender, EventArgs e)
        {
            string cLanguageOld = Globals.cLanguage;

            Picker picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                Globals.cLanguage = selectedIndex switch
                {
                    0 => "ar",      // العربية (al'Arabiyyeẗ) - Arabic
                    1 => "id",      // Bahasa Indonesia
                    2 => "bn",      // বাংলা (Bāŋlā) - Bengali
                    3 => "cs",      // Čeština - Czech
                    4 => "da",      // Dansk - Danish
                    5 => "de",      // Deutsch - German
                    6 => "el",      // Ελληνικά (Elliniká) - Greek
                    8 => "es",      // Español - Spanish
                    9 => "fr",      // Français - French
                    10 => "ko",     // 한국어 (Hangugeo) - Korean
                    11 => "hi",     // हिन्दी (Hindī)
                    12 => "it",     // Italiano - Italian
                    13 => "hu",     // Magyar - Hungarian
                    14 => "nl",     // Nederlands - Dutch
                    15 => "ja",     // 日本語 (Nihongo) - Japanese
                    16 => "nb",     // Norsk Bokmål - Norwegian Bokmål
                    17 => "pl",     // Polski - Polish
                    18 => "pt",     // Português - Portuguese
                    19 => "ro",     // Română - Romanian
                    20 => "ru",     // Русский язык (Russkiĭ âzyk) - Russian
                    21 => "fi",     // Suomi - Finnish
                    22 => "sv",     // Svenska - Swedish
                    23 => "vi",     // Tiếng Việt (Việt ngữ) - Vietnamese
                    24 => "tr",     // Türkçe - Turkish
                    25 => "ur",     // اُردُو (Urduw) - Urdu
                    26 => "uk",     // Українська (Ukraїnska) - Ukrainian
                    27 => "zh-TW",  // 中文 (Zhōngguó rén) - Chinese traditional
                    28 => "zh-CN",  // 中文 (Zhōngwén) - Chinese simplified
                    _ => "en",      // English
                };
            }

            if (cLanguageOld != Globals.cLanguage)
            {
                Globals.bLanguageChanged = true;

                // Set the current UI culture of the selected language
                Globals.SetCultureSelectedLanguage(Globals.cLanguage);

                // Fill the picker with the speech languages and select the current language in the picker
                ClassSpeech.FillPickerWithSpeechLanguages(pckLanguageSpeech);

                // Search the barcode generator and scanner name with the search key to get the new name in the selected language
                searchKeyGenerator = ClassBarcodes.SearchValueInDictionary(ClassBarcodes.cBarcodeGeneratorName, ClassBarcodes.barcodeSearch);
                searchKeyScanner = ClassBarcodes.SearchValueInDictionary(ClassBarcodes.cBarcodeScannerName, ClassBarcodes.barcodeSearch);
                searchKeyPayloadType = ClassBarcodes.SearchValueInDictionary(ClassPayloadTypes.cPayloadType, ClassPayloadTypes.payloadSearch);

                // Put text in the chosen language in the controls and variables
                SetLanguage();

                // Search the selected language in the cLanguageLocales array and select the new speech language
                pckLanguageSpeech.SelectedIndex = ClassSpeech.SearchArrayWithSpeechLanguages(Globals.cLanguage);
                Debug.WriteLine("pckLanguageSpeech.SelectedIndex OUT: " + pckLanguageSpeech.SelectedIndex);
            }
        }

        /// <summary>
        /// Put text in the chosen language in the controls and variables
        /// The pickers 'pckTheme', 'pckFormatCodeGenerator' and 'pckFormatCodeScanner' are set in this method
        /// because some values in the pickers are different depending on the language
        /// </summary>
        private void SetLanguage()
        {
            // Set the global font size
            Globals.SetGlobalFontSize();

            // Set the flow direction of the text elements
            Globals.SetFlowDirection(this);

            // Set the theme in the picker
            List<string> ThemeList =
            [
                CodeLang.ThemeSystem_Text,
                CodeLang.ThemeLight_Text,
                CodeLang.ThemeDark_Text
            ];
            pckTheme.ItemsSource = ThemeList;

            // Initialize the barcode formats and payload types in the ClassBarcodes class to update the names in the selected language
            ClassBarcodes.InitializeBarcodeFormats();
            ClassPayloadTypes.InitializePayloadTypes();

            // Set the generator barcode formats in the picker
#if WINDOWS
            pckFormatCodeGenerator.ItemsSource = ClassBarcodes.GetFormatCodeListGenerator_ZX_Windows();
#else
            pckFormatCodeGenerator.ItemsSource = ClassBarcodes.GetFormatCodeListGenerator_ZX();
#endif

            // Set the scanner barcode formats in the picker
#if ANDROID
            pckFormatCodeScanner.ItemsSource = ClassBarcodes.GetFormatCodeListScanner_NT_Android();
#elif IOS
            pckFormatCodeScanner.ItemsSource = ClassBarcodes.GetFormatCodeListScanner_NT_IOS();
#elif WINDOWS
            //pckFormatCodeScanner.ItemsSource = ClassBarcodes.GetFormatCodeListScanner_NT_Windows();
            pckFormatCodeScanner.ItemsSource = ClassBarcodes.GetFormatCodeListScanner_ZX();
#endif
            // Set the payload types in the picker
            pckPayloadType.ItemsSource = ClassPayloadTypes.GetQRCodePayloadTypes();

            // Initialize the barcode formats in the ClassBarcodes class to update the format names in the selected language and get the new barcode generator name with the search key
            ClassBarcodes.InitializeBarcodeSearchFormats();
            ClassPayloadTypes.InitializePayloadSearchTypes();

            // Search the barcode generator, scanner and payload type name with the search key to get the new name in the selected language
            if (Globals.bLanguageChanged)
            {
                ClassBarcodes.cBarcodeGeneratorName = ClassBarcodes.SearchKeyInDictionary(searchKeyGenerator, ClassBarcodes.barcodeSearch);
                ClassBarcodes.cBarcodeScannerName = ClassBarcodes.SearchKeyInDictionary(searchKeyScanner, ClassBarcodes.barcodeSearch);
                ClassPayloadTypes.cPayloadType = ClassBarcodes.SearchKeyInDictionary(searchKeyPayloadType, ClassPayloadTypes.payloadSearch);
            }

            // Select the current barcode format in the picker for the barcode generator and scanner
            ClassBarcodes.SelectBarcodeGeneratorNameIndex(pckFormatCodeGenerator);
            ClassBarcodes.SelectBarcodeScannerNameIndex(pckFormatCodeScanner);
            ClassPayloadTypes.SelectPayloadTypeIndex(pckPayloadType);

            // Format the text with the current values and colors based on the theme and language
            FormatText();

            // Set the QR code module size percent in the label. Calls the method 'SetLanguage()' in the class
            // 'ClassArtQRCodeSettings' (ClassArtQRCodeSettings.xaml.cs) to set the text in the chosen language in the controls
            // and variables of the ArtQRCodeSettings page.
            // 'artQRCodeSettings' is the x:Name of the ArtQRCodeSettings page in the PageSettings.xaml file.
            artQRCodeSettings.SetLanguage();
        }

        /// <summary>
        /// Picker speech language clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPickerLanguageSpeechChanged(object sender, EventArgs e)
        {
            ClassSpeech.PickerLanguageSpeechChanged(sender, e);
        }

        /// <summary>
        /// Picker theme clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPickerThemeChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                Globals.cTheme = selectedIndex switch
                {
                    1 => "Light",   // Light
                    2 => "Dark",    // Dark
                    _ => "System"   // System
                };

                // Set the theme
                Globals.SetTheme();
            }
        }

        /// <summary>
        /// Slider font size value changed event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnSliderFontSizeChanged(object sender, ValueChangedEventArgs e)
        {
            Globals.nFontSize = e.NewValue;
            Globals.SetGlobalFontSize();
            lblFontSize.FormattedText = FormatWithColoredNumber(CodeLang.FontSize_Text, Globals.nFontSize);
        }

        /// <summary>
        /// Picker format generator clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPickerFormatCodeGeneratorChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                ClassBarcodes.nBarcodeGeneratorIndex = selectedIndex;
                ClassBarcodes.cBarcodeGeneratorName = pckFormatCodeGenerator.Items[ClassBarcodes.nBarcodeGeneratorIndex];
            }
        }

        /// <summary>
        /// Picker format scanner clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPickerFormatCodeScannerChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                ClassBarcodes.nBarcodeScannerIndex = selectedIndex;
                ClassBarcodes.cBarcodeScannerName = pckFormatCodeScanner.Items[ClassBarcodes.nBarcodeScannerIndex];
            }
        }

        /// <summary>
        /// Picker payload type clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPickerPayloadTypeChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                ClassPayloadTypes.nPayloadTypeIndex = selectedIndex;
                ClassPayloadTypes.cPayloadType = pckPayloadType.Items[ClassPayloadTypes.nPayloadTypeIndex];
            }
        }

        /// <summary>
        /// On button color forground clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnButtonColorForgroundClicked(object sender, EventArgs e)
        {
            ClassBarcodes.cCodeColor = ClassBarcodes.cCodeColorFg;
            await OpenPopupColorPickerAsync(CodeLang.ForegroundColor_Text);

            if (!Globals.bPopupCanceled)
            {
                ClassBarcodes.cCodeColorFg = ClassBarcodes.cCodeColor;
                bxvColorFg.Color = Color.FromArgb(ClassBarcodes.cCodeColorFg);
            }
        }

        /// <summary>
        /// On button color background clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnButtonColorBackgroundClicked(object sender, EventArgs e)
        {
            ClassBarcodes.cCodeColor = ClassBarcodes.cCodeColorBg;
            await OpenPopupColorPickerAsync(CodeLang.BackgroundColor_Text);

            if (!Globals.bPopupCanceled)
            {
                ClassBarcodes.cCodeColorBg = ClassBarcodes.cCodeColor;
                bxvColorBg.Color = Color.FromArgb(ClassBarcodes.cCodeColorBg);
            }
        }

        /// <summary>
        /// On button border color clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnButtonBorderColor_Clicked(object sender, EventArgs e)
        {
            ClassBarcodes.cCodeColor = ClassBarcodes.cBorderColor;
            await OpenPopupColorPickerAsync(CodeLang.BorderColor_Text);

            if (!Globals.bPopupCanceled)
            {
                ClassBarcodes.cBorderColor = ClassBarcodes.cCodeColor;
                bxvBorderColor.Color = Color.FromArgb(ClassBarcodes.cBorderColor);
            }
        }

        /// <summary>
        /// Switch QR code foreground image toggled event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SwtForegroundImage_Toggled(object sender, ToggledEventArgs e)
        {
            ClassBarcodes.bQRCodeForegroundImage = e.Value;
        }

        /// <summary>
        /// Switch QR code background image toggled event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SwtBackgroundImage_Toggled(object sender, ToggledEventArgs e)
        {
            ClassBarcodes.bQRCodeBackgroundImage = e.Value;
        }

        /// <summary>
        /// Switch QR code image size variable toggled event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SwtQRCodeSizeVariable_Toggled(object sender, ToggledEventArgs e)
        {
            ClassBarcodes.bQRCodeSizeVariable = e.Value;
        }

        /// <summary>
        /// Handles the Focused event for the QR code image size entry, ensuring that the entry is scrolled into view when focused,
        /// particularly on iOS where keyboard behavior can affect visibility.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void EntQRCodeSizePixels_Focused(object sender, FocusEventArgs e)
        {
            // !!!BUGG!!! in iOS - When the page is partially covered by the keyboard, the ScrollView is not working.
#if IOS
            await scrollViewSettings.ScrollToAsync(entQRCodeSizePixels, ScrollToPosition.Start, true);
#endif
        }

        /// <summary>
        /// Handles the TextChanged event for the QR code image size entry, ensuring that only valid decimal values are
        /// accepted.
        /// </summary>
        /// <remarks>If the new text value is not a valid decimal, the text is reverted to the previous
        /// value to prevent invalid input.</remarks>
        /// <param name="sender">The source of the event, typically the Entry control that triggered the TextChanged event.</param>
        /// <param name="e">The event data containing information about the text change, including the new and old text values.</param>
        private void EntQRCodeSizePixels_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsDecimal(e.NewTextValue))
            {
                ((Entry)sender).Text = e.OldTextValue;
            }

            else
            {
                _ = ValidateQRCodeSizePixels(entQRCodeSizePixels);
            }
        }

        /// <summary>
        /// Handles the Completed event for the QR code image size entry, ensuring that the entered value is within the valid range.
        /// </summary>
        /// <param name="sender">The source of the event, typically the Entry control that triggered the Completed event.</param>
        /// <param name="e">The event data containing information about the completion of the entry.</param>
        private void EntQRCodeSizePixels_Completed(object sender, EventArgs e)
        {
            _ = ValidateQRCodeSizePixels(entQRCodeSizePixels);
        }

        /// <summary>
        /// Validates the QR code image size entered in the specified Entry control, ensuring that it is a valid integer within the range of 500 to 5000 pixels.
        /// If the value is invalid, the focus is set back to the Entry control for correction.
        /// </summary>
        /// <param name="entry"></param>
        private static bool ValidateQRCodeSizePixels(Entry entry)
        {
            if (!int.TryParse(entry.Text, out int nValue))
            {
                entry.Focus();
                return false;
            }

            switch (nValue)
            {
                case < 500 or > 5000:
                    entry.Focus();
                    return false;
                default:
                    ClassBarcodes.nQRCodeSizePixels = nValue;
                    return true;
            }
        }

        /// <summary>
        /// Handles the ValueChanged event for the QR code size modules height stepper, updating the label to reflect the new value.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StpQRCodeSizeModulesHeight_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            double value = e.NewValue;
            ClassBarcodes.nQRCodeSizeModulesHeight = (int)value;
            lblQRCodeSizeModulesHeight.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeSizeModulesHeight_Text, ClassBarcodes.nQRCodeSizeModulesHeight);
        }

        /// <summary>
        /// Determines whether the specified string consists exclusively of valid decimal characters.
        /// </summary>
        /// <remarks>This method checks each character in the input string against a predefined set of
        /// valid decimal characters. It is case-sensitive and returns false if any character is not recognized as a
        /// valid decimal character.</remarks>
        /// <param name="cText">The string to evaluate for valid decimal characters. This parameter cannot be null or empty.</param>
        /// <returns>true if all characters in the string are valid decimal characters; otherwise, false.</returns>
        private static bool IsDecimal(string cText)
        {
            foreach (char c in cText)
            {
                if (!cDecimalCharacters.Contains(c))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Handles the ValueChanged event for the border width slider, updating the border width for the circle
        /// </summary>
        /// <param name="sender">The source of the event, typically the slider control whose value has changed.</param>
        /// <param name="e">An object that contains the event data, including the new value of the slider representing the desired border width.</param>
        private void OnSliderBorderWidth_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            ClassBarcodes.nBorderWidth = (int)e.NewValue;
            sldBorderWidth.Value = ClassBarcodes.nBorderWidth;
            lblBorderWidth.FormattedText = FormatWithColoredNumber(CodeLang.BorderWidth_Text, ClassBarcodes.nBorderWidth);
        }

        /// <summary>
        /// Handles the ValueChanged event for the QR code quiet zone size circle slider, updating the quiet zone size for circular QR codes
        /// </summary>
        /// <param name="sender">The source of the event, typically the slider control whose value has changed.</param>
        /// <param name="e">An object that contains the event data, including the new value of the slider representing the desired QR
        /// code quiet zone size for circular QR codes.</param>
        private void OnSliderQRCodeQuietZoneSizeCircle_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            ClassBarcodes.nQRCodeQuietZoneSizeCircle = (int)Math.Round(e.NewValue, 0);
            sldQRCodeQuietZoneSizeCircle.Value = ClassBarcodes.nQRCodeQuietZoneSizeCircle;
            lblQRCodeQuietZoneSizeCircle.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeQuietZoneSizeCircle_Text, ClassBarcodes.nQRCodeQuietZoneSizeCircle);
        }

        /// <summary>
        /// Handles the ValueChanged event for the QR code quiet zone size slider, updating the quiet zone size
        /// </summary>
        /// <param name="sender">The source of the event, typically the slider control whose value has changed.</param>
        /// <param name="e">An object that contains the event data, including the new value of the slider representing the desired QR
        /// code quiet zone size.</param>
        private void OnSliderQRCodeQuietZoneSize_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            ClassBarcodes.nQRCodeQuietZoneSize = (int)Math.Round(e.NewValue, 0);
            sldQRCodeQuietZoneSize.Value = ClassBarcodes.nQRCodeQuietZoneSize;
            lblQRCodeQuietZoneSize.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeQuietZoneSize_Text, ClassBarcodes.nQRCodeQuietZoneSize);
        }

        /// <summary>
        /// Handles the ValueChanged event for the Micro QR code and Rectangular QR code quiet zone size slider, updating the quiet zone size
        /// </summary>
        /// <param name="sender">The source of the event, typically the slider control whose value has changed.</param>
        /// <param name="e">An object that contains the event data, including the new value of the slider representing the desired QR
        /// code quiet zone size.</param>
        private void OnSliderQRCodeQuietZoneSize2_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            ClassBarcodes.nQRCodeQuietZoneSize2 = (int)Math.Round(e.NewValue, 0);
            sldQRCodeQuietZoneSize2.Value = ClassBarcodes.nQRCodeQuietZoneSize2;
            lblQRCodeQuietZoneSize2.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeQuietZoneSize2_Text, ClassBarcodes.nQRCodeQuietZoneSize2);
        }

        /// <summary>
        /// Handles the ValueChanged event for the QR code image size slider, updating the QR code image size percentage
        /// and pixel dimensions based on the new slider value.
        /// </summary>
        /// <param name="sender">The source of the event, typically the slider control whose value has changed.</param>
        /// <param name="e">An object that contains the event data, including the new value of the slider representing the desired QR
        /// code image size percentage.</param>
        private void OnSliderQRCodeImageSize_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            ClassBarcodes.nQRCodeImageSizePercent = (float)Math.Round(e.NewValue, 1);
            sldQRCodeImageSize.Value = ClassBarcodes.nQRCodeImageSizePercent;
            lblQRCodeImageSize.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeImageSize_Text, ClassBarcodes.nQRCodeImageSizePercent, "F1");
        }

        /// <summary>
        /// Handles the ValueChanged event for the QR code image size border slider, updating the QR code image size border
        /// </summary>
        /// <param name="sender">The source of the event, typically the slider control whose value has changed.</param>
        /// <param name="e">An object that contains the event data, including the new value of the slider representing the desired QR
        /// code image size border.</param>
        private void OnSliderQRCodeImageSizeBorder_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            ClassBarcodes.nQRCodeImageSizeBorder = (int)Math.Round(e.NewValue, 0);
            sldQRCodeImageSizeBorder.Value = ClassBarcodes.nQRCodeImageSizeBorder;
            lblQRCodeImageSizeBorder.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeImageSizeBorder_Text, ClassBarcodes.nQRCodeImageSizeBorder);
        }

        /// <summary>
        /// Switch barcode with caption toggled event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SwtBarcodeWithCaption_Toggled(object sender, ToggledEventArgs e)
        {
            ClassBarcodes.bBarcodeWithCaption = e.Value;
        }

        /// <summary>
        /// Switch barcode with circle toggled event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SwtBarcodeWithCircle_Toggled(object sender, ToggledEventArgs e)
        {
            ClassBarcodes.bBarcodeWithCircle = e.Value;
        }

        /// <summary>
        /// Switch text compression toggled event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SwtCompressionEnabled_Toggled(object sender, ToggledEventArgs e)
        {
            ClassBarcodes.bCompressionEnabled = e.Value;
        }

        /// <summary>
        /// Show a modal popup to inform the user about the recommended image size before opening the file picker
        /// </summary>
        /// <param name="cMessage"></param>
        /// <returns></returns>
        private static async Task OpenPopupColorPickerAsync(string cMessage)
        {
            // If the last character of the message is a : then remove it
            if (cMessage.EndsWith(':'))
            {
                cMessage = cMessage[..^1];
            }

            Page? currentPage = Application.Current?.Windows.Count > 0 ? Application.Current.Windows[0]?.Page : null;
            if (currentPage != null)
            {
                _ = await currentPage.ShowPopupAsync(new PopupColorPicker(cMessage));
            }
        }

        /// <summary>
        /// Format the text with the current values and colors based on the theme and language
        /// </summary>
        private void FormatText()
        {
            // Clear the existing formatted text to avoid duplication
            lblFontSize.FormattedText = null;
            lblQRCodeSizeModulesHeight.FormattedText = null;
            lblBorderWidth.FormattedText = null;
            lblQRCodeQuietZoneSizeCircle.FormattedText = null;
            lblQRCodeQuietZoneSize.FormattedText = null;
            lblQRCodeQuietZoneSize2.FormattedText = null;
            lblQRCodeImageSize.FormattedText = null;
            lblQRCodeImageSizeBorder.FormattedText = null;

            // Format the text with the current values and colors based on the theme and language
            lblFontSize.FormattedText = FormatWithColoredNumber(CodeLang.FontSize_Text, Globals.nFontSize);
            lblQRCodeSizeModulesHeight.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeSizeModulesHeight_Text, ClassBarcodes.nQRCodeSizeModulesHeight);
            lblBorderWidth.FormattedText = FormatWithColoredNumber(CodeLang.BorderWidth_Text, ClassBarcodes.nBorderWidth);
            lblQRCodeQuietZoneSizeCircle.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeQuietZoneSizeCircle_Text, ClassBarcodes.nQRCodeQuietZoneSizeCircle);
            lblQRCodeQuietZoneSize.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeQuietZoneSize_Text, ClassBarcodes.nQRCodeQuietZoneSize);
            lblQRCodeQuietZoneSize2.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeQuietZoneSize2_Text, ClassBarcodes.nQRCodeQuietZoneSize2);
            lblQRCodeImageSize.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeImageSize_Text, ClassBarcodes.nQRCodeImageSizePercent, "F1");
            lblQRCodeImageSizeBorder.FormattedText = FormatWithColoredNumber(CodeLang.QRCodeImageSizeBorder_Text, ClassBarcodes.nQRCodeImageSizeBorder);
        }

        /// <summary>
        /// Sets the text to a formatted string that includes a value in a specified color
        /// </summary>
        /// <param name="cText"></param>
        /// <param name="nValue"></param>
        /// <param name="cFormat"></param>
        /// <returns></returns>
        public static FormattedString FormatWithColoredNumber(string cText, double nValue, string cFormat = "F0")
        {
            try
            {
                // Split the template into parts based on the placeholder {0}
                string[] parts = cText.Split("{0}");
                
                FormattedString formatted = new();

                // First part of the template before the placeholder {0}
                formatted.Spans.Add(new Span { Text = parts[0] });

                // Second part of the template is the placeholder {0} if any
                AppTheme currentTheme = Application.Current!.RequestedTheme;

                // AppTheme = Dark
                if (currentTheme == AppTheme.Dark)
                {
                    formatted.Spans.Add(new Span { Text = nValue.ToString(format: cFormat), TextColor = Colors.DeepSkyBlue });
                }

                // AppTheme = Light
                else
                {
                    formatted.Spans.Add(new Span { Text = nValue.ToString(format: cFormat), TextColor = Colors.Blue });
                }

                // Third part of the template after the placeholder {0} if any
                if (!string.IsNullOrEmpty(parts[1]))
                {
                    formatted.Spans.Add(new Span { Text = parts[1] });
                }

                return formatted;
            }

            catch (Exception ex)
            {
                SentrySdk.CaptureException(ex);
#if DEBUG            
                Application.Current!.Windows[0].Page!.DisplayAlertAsync("PageSettings.FormatWithColoredNumber", ex.Message, "OK");
#endif
                return string.Empty;
            }
        }

        /// <summary>
        /// Button save settings clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnSettingsSaveClicked(object sender, EventArgs e)
        {
            // Validate the QR code size entry before saving the settings
            if (!ValidateQRCodeSizePixels(entQRCodeSizePixels))
            {
                return;
            }

            // Save the settings to the Preferences
            Preferences.Default.Set("SettingBarcodeGeneratorName", ClassBarcodes.cBarcodeGeneratorName);
            Preferences.Default.Set("SettingBarcodeScannerName", ClassBarcodes.cBarcodeScannerName);
            Preferences.Default.Set("SettingQRCodeSizeVariable", ClassBarcodes.bQRCodeSizeVariable);
            Preferences.Default.Set("SettingQRCodeSizePixels", ClassBarcodes.nQRCodeSizePixels);
            Preferences.Default.Set("SettingQRCodeSizeModulesHeight", ClassBarcodes.nQRCodeSizeModulesHeight);
            Preferences.Default.Set("SettingQRCodeImageSizePercent", ClassBarcodes.nQRCodeImageSizePercent);
            Preferences.Default.Set("SettingQRCodeImageSizeBorder", ClassBarcodes.nQRCodeImageSizeBorder);
            Preferences.Default.Set("SettingQRCodeFinderPatternShape", ClassBarcodes.cQRCodeFinderPatternShape);
            Preferences.Default.Set("SettingQRCodeModuleShape", ClassBarcodes.cQRCodeModuleShape);
            Preferences.Default.Set("SettingQRCodeQuietZoneSizeCircle", ClassBarcodes.nQRCodeQuietZoneSizeCircle);
            Preferences.Default.Set("SettingQRCodeQuietZoneSize", ClassBarcodes.nQRCodeQuietZoneSize);
            Preferences.Default.Set("SettingQRCodeQuietZoneSize2", ClassBarcodes.nQRCodeQuietZoneSize2);
            Preferences.Default.Set("SettingQRCodeModuleSizePercent", ClassBarcodes.nQRCodeModuleSizePercent);
            Preferences.Default.Set("SettingCodeColorFg", ClassBarcodes.cCodeColorFg);
            Preferences.Default.Set("SettingCodeColorBg", ClassBarcodes.cCodeColorBg);
            Preferences.Default.Set("SettingCodeColorFgArtQRCode", ClassBarcodes.cCodeColorFgArtQRCode);
            Preferences.Default.Set("SettingCodeColorBgArtQRCode", ClassBarcodes.cCodeColorBgArtQRCode);
            Preferences.Default.Set("SettingQRCodeGradientColor", ClassBarcodes.bQRCodeGradientColor);
            Preferences.Default.Set("SettingQRCodeGradientColor1", ClassBarcodes.cQRCodeGradientColor1);
            Preferences.Default.Set("SettingQRCodeGradientColor2", ClassBarcodes.cQRCodeGradientColor2);
            Preferences.Default.Set("SettingQRCodeGradientColor3", ClassBarcodes.cQRCodeGradientColor3);
            Preferences.Default.Set("SettingQRCodeGradientColor4", ClassBarcodes.cQRCodeGradientColor4);
            Preferences.Default.Set("SettingQRCodeGradientColor5", ClassBarcodes.cQRCodeGradientColor5);
            Preferences.Default.Set("SettingQRCodeGradientColor6", ClassBarcodes.cQRCodeGradientColor6);
            Preferences.Default.Set("SettingQRCodeGradientColor1Selected", ClassBarcodes.bQRCodeGradientColor1Selected);
            Preferences.Default.Set("SettingQRCodeGradientColor2Selected", ClassBarcodes.bQRCodeGradientColor2Selected);
            Preferences.Default.Set("SettingQRCodeGradientColor3Selected", ClassBarcodes.bQRCodeGradientColor3Selected);
            Preferences.Default.Set("SettingQRCodeGradientColor4Selected", ClassBarcodes.bQRCodeGradientColor4Selected);
            Preferences.Default.Set("SettingQRCodeGradientColor5Selected", ClassBarcodes.bQRCodeGradientColor5Selected);
            Preferences.Default.Set("SettingQRCodeGradientColor6Selected", ClassBarcodes.bQRCodeGradientColor6Selected);
            Preferences.Default.Set("SettingQRCodeGradientDirection", ClassBarcodes.cQRCodeGradientDirection);
            Preferences.Default.Set("SettingQRCodeForegroundImage", ClassBarcodes.bQRCodeForegroundImage);
            Preferences.Default.Set("SettingQRCodeBackgroundImage", ClassBarcodes.bQRCodeBackgroundImage);
            Preferences.Default.Set("SettingBarcodeWithCaption", ClassBarcodes.bBarcodeWithCaption);
            Preferences.Default.Set("SettingBarcodeWithCircle", ClassBarcodes.bBarcodeWithCircle);
            Preferences.Default.Set("SettingBorderColor", ClassBarcodes.cBorderColor);
            Preferences.Default.Set("SettingBorderWidth", ClassBarcodes.nBorderWidth);
            Preferences.Default.Set("SettingCompressionEnabled", ClassBarcodes.bCompressionEnabled);
            Preferences.Default.Set("SettingPayloadType", ClassPayloadTypes.cPayloadType);
            Preferences.Default.Set("SettingLanguage", Globals.cLanguage);
            Preferences.Default.Set("SettingLanguageSpeech", Globals.cLanguageSpeech);
            Preferences.Default.Set("SettingTheme", Globals.cTheme);
            Preferences.Default.Set("SettingFontSize", Globals.nFontSize);

            // Give it some time to save the settings
            Task.Delay(400).Wait();

            // Restart the application
            Application.Current!.Windows[0].Page = new AppShell();
        }

        /// <summary>
        /// Button reset settings clicked event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnSettingsResetClicked(object sender, EventArgs e)
        {
            // Get the elapsed time in milli seconds
            stopWatch.Stop();

            if (stopWatch.ElapsedMilliseconds < 2001)
            {
                // Clear all settings after the first clicked event within the first 2 seconds after opening the setting page
                Preferences.Default.Clear();
            }
            else
            {
                // Reset some settings
                Preferences.Default.Remove("SettingBarcodeGeneratorName");
                Preferences.Default.Remove("SettingBarcodeScannerName");
                Preferences.Default.Remove("SettingQRCodeSizeVariable");
                Preferences.Default.Remove("SettingQRCodeSizePixels");
                Preferences.Default.Remove("SettingQRCodeSizeModulesHeight");
                Preferences.Default.Remove("SettingQRCodeImageSizePercent");
                Preferences.Default.Remove("SettingQRCodeImageSizeBorder");
                Preferences.Default.Remove("SettingQRCodeFinderPatternShape");
                Preferences.Default.Remove("SettingQRCodeModuleShape");
                Preferences.Default.Remove("SettingQRCodeQuietZoneSizeCircle");
                Preferences.Default.Remove("SettingQRCodeQuietZoneSize");
                Preferences.Default.Remove("SettingQRCodeQuietZoneSize2");
                Preferences.Default.Remove("SettingQRCodeModuleSizePercent");
                Preferences.Default.Remove("SettingCodeColorFg");
                Preferences.Default.Remove("SettingCodeColorBg");
                Preferences.Default.Remove("SettingCodeColorFgArtQRCode");
                Preferences.Default.Remove("SettingCodeColorBgArtQRCode");
                Preferences.Default.Remove("SettingQRCodeGradientColor");
                Preferences.Default.Remove("SettingQRCodeGradientColor1");
                Preferences.Default.Remove("SettingQRCodeGradientColor2");
                Preferences.Default.Remove("SettingQRCodeGradientColor3");
                Preferences.Default.Remove("SettingQRCodeGradientColor4");
                Preferences.Default.Remove("SettingQRCodeGradientColor5");
                Preferences.Default.Remove("SettingQRCodeGradientColor6");
                Preferences.Default.Remove("SettingQRCodeGradientColor1Selected");
                Preferences.Default.Remove("SettingQRCodeGradientColor2Selected");
                Preferences.Default.Remove("SettingQRCodeGradientColor3Selected");
                Preferences.Default.Remove("SettingQRCodeGradientColor4Selected");
                Preferences.Default.Remove("SettingQRCodeGradientColor5Selected");
                Preferences.Default.Remove("SettingQRCodeGradientColor6Selected");
                Preferences.Default.Remove("SettingQRCodeGradientDirection");
                Preferences.Default.Remove("SettingQRCodeForegroundImage");
                Preferences.Default.Remove("SettingQRCodeBackgroundImage");
                Preferences.Default.Remove("SettingBarcodeWithCaption");
                Preferences.Default.Remove("SettingBarcodeWithCircle");
                Preferences.Default.Remove("SettingBorderColor");
                Preferences.Default.Remove("SettingBorderWidth");
                Preferences.Default.Remove("SettingCompressionEnabled");
                Preferences.Default.Remove("SettingPayloadType");
                Preferences.Default.Remove("SettingWiFiAuthentication");
                Preferences.Default.Remove("SettingGeolocationEncoding");
                Preferences.Default.Remove("SettingLanguage");
                Preferences.Default.Remove("SettingLanguageSpeech");
                Preferences.Default.Remove("SettingTheme");
                Preferences.Default.Remove("SettingFontSize");
                Preferences.Default.Remove("SettingQualityCameraBack");
                Preferences.Default.Remove("SettingQualityCameraFront");
            }

            // Give it some time to remove the settings
            Task.Delay(400).Wait();

            // Restart the application
            Application.Current!.Windows[0].Page = new AppShell();
        }
    }
}
