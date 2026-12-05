namespace BarcodeGenerator
{
    internal class ClassPayloadTypes
    {
        // Global variables for Payload Types - https://github.com/Shane32/QRCoder
        // https://www.europeanpaymentscouncil.eu/sites/default/files/KB/files/EPC069-12%20v2.1%20Quick%20Response%20Code%20-%20Guidelines%20to%20Enable%20the%20Data%20Capture%20for%20the%20Initiation%20of%20a%20SCT.pdf
        // https://en.wikipedia.org/wiki/EPC_QR_code
        internal static string cPayloadType_WIFI = string.Empty;
        internal static string cPayloadType_URL = string.Empty;
        internal static string cPayloadType_BOOKMARK = string.Empty;
        internal static string cPayloadType_MAIL = string.Empty;
        internal static string cPayloadType_SMS = string.Empty;
        internal static string cPayloadType_MMS = string.Empty;
        internal static string cPayloadType_GEOLOCATION = string.Empty;
        internal static string cPayloadType_PHONENUMBER = string.Empty;
        internal static string cPayloadType_WHATSAPPMESSAGE = string.Empty;
        internal static string cPayloadType_CONTACTDATA = string.Empty;
        internal static string cPayloadType_CALENDAREVENT = string.Empty;
        internal static string cPayloadType_SEPACREDITTRANSFER = string.Empty;
        internal static string cPayloadType_GS1DIGITALLINK = string.Empty;
        internal static string cPayloadType_GS1QRCODE = string.Empty;

        // Global variables
        internal static int nPayloadTypeIndex;                        // Index of the payload type in the list of payload types
        internal static string cPayloadType = string.Empty;           // Name of the payload type - used for sharing the payload with the name in the text
        internal static string cPayloadCaption = string.Empty;        // Caption text for the payload - used for sharing the payload with the caption in the text
        internal static string cPayloadTypeDefault = string.Empty;    // Default payload type name - used for sharing the payload with the default name in the text
        internal static string cPayloadResult = string.Empty;         // Result of the payload type - used for sharing the payload with the result in the text

        // Creating a internal dictionaries to store the payload types for search operations
        internal static Dictionary<string, string> payloadSearch = new Dictionary<string, string>();

        /// <summary>
        /// Initializes static payload type fields with their corresponding values.
        /// </summary>
        /// <remarks>Call this method before accessing any payload type fields to ensure they are properly
        /// initialized. This method is typically used during application startup or prior to using features that depend
        /// on payload type values.</remarks>
        internal static void InitializePayloadTypes()
        {
            cPayloadType_WIFI = CodeLang.PayloadType_WIFI_Text;
            cPayloadType_URL = CodeLang.PayloadType_URL_Text;
            cPayloadType_BOOKMARK = CodeLang.PayloadType_BOOKMARK_Text;
            cPayloadType_MAIL = CodeLang.PayloadType_MAIL_Text;
            cPayloadType_SMS = CodeLang.PayloadType_SMS_Text;
            cPayloadType_MMS = CodeLang.PayloadType_MMS_Text;
            cPayloadType_GEOLOCATION = CodeLang.PayloadType_GEOLOCATION_Text;
            cPayloadType_PHONENUMBER = CodeLang.PayloadType_PHONENUMBER_Text;
            cPayloadType_WHATSAPPMESSAGE = CodeLang.PayloadType_WHATSAPPMESSAGE_Text;
            cPayloadType_CONTACTDATA = CodeLang.PayloadType_CONTACTDATA_Text;
            cPayloadType_CALENDAREVENT = CodeLang.PayloadType_CALENDAREVENT_Text;
            cPayloadType_SEPACREDITTRANSFER = CodeLang.PayloadType_SEPACREDITTRANSFER_Text;
            cPayloadType_GS1DIGITALLINK = CodeLang.PayloadType_GS1DIGITALLINK_Text;
            cPayloadType_GS1QRCODE = CodeLang.PayloadType_GS1QRCODE_Text;

            // Default values for the payload type
            cPayloadTypeDefault = CodeLang.PayloadType_GEOLOCATION_Text;
        }

        /// <summary>
        /// Initializes the set of supported payload types for lookup operations.
        /// </summary>
        /// <remarks>This method clears any existing payload type mappings and repopulates the internal
        /// dictionary with the standard set of payload types. Call this method before performing payload type
        /// lookups to ensure the dictionary is correctly initialized.</remarks>
        internal static void InitializePayloadSearchTypes()
        {
            // Clear the dictionary before adding new elements
            payloadSearch.Clear();

            // Add elements to the dictionary
            payloadSearch.Add("WIFI", CodeLang.PayloadType_WIFI_Text);
            payloadSearch.Add("URL", CodeLang.PayloadType_URL_Text);
            payloadSearch.Add("BOOKMARK", CodeLang.PayloadType_BOOKMARK_Text);
            payloadSearch.Add("MAIL", CodeLang.PayloadType_MAIL_Text);
            payloadSearch.Add("SMS", CodeLang.PayloadType_SMS_Text);
            payloadSearch.Add("MMS", CodeLang.PayloadType_MMS_Text);
            payloadSearch.Add("GEOLOCATION", CodeLang.PayloadType_GEOLOCATION_Text);
            payloadSearch.Add("PHONENUMBER", CodeLang.PayloadType_PHONENUMBER_Text);
            payloadSearch.Add("WHATSAPPMESSAGE", CodeLang.PayloadType_WHATSAPPMESSAGE_Text);
            payloadSearch.Add("CONTACTDATA", CodeLang.PayloadType_CONTACTDATA_Text);
            payloadSearch.Add("CALENDAREVENT", CodeLang.PayloadType_CALENDAREVENT_Text);
            payloadSearch.Add("SEPACREDITTRANSFER", CodeLang.PayloadType_SEPACREDITTRANSFER_Text);
            payloadSearch.Add("GS1DIGITALLINK", CodeLang.PayloadType_GS1DIGITALLINK_Text);
            payloadSearch.Add("GS1QRCODE", CodeLang.PayloadType_GS1QRCODE_Text);
        }

        /// <summary>
        /// Retrieves a list of supported QR code payload types as display names, ordered alphabetically in a
        /// case-insensitive manner.
        /// </summary>
        /// <remarks>The returned payload types include common QR code formats such as Wi-Fi, URL,
        /// bookmark, email, SMS, MMS, geolocation, plain text, phone number, WhatsApp message, contact data, and
        /// calendar event. This method can be used to populate UI elements or validate supported QR code
        /// formats.</remarks>
        /// <returns>A list of strings representing the supported QR code payload types. The list is sorted alphabetically
        /// without regard to case.</returns>
        internal static List<string> GetQRCodePayloadTypes() => [.. new List<string>
            {
                CodeLang.PayloadType_WIFI_Text,
                CodeLang.PayloadType_URL_Text,
                //CodeLang.PayloadType_BOOKMARK_Text,   // Does not work - No longer supported ???
                CodeLang.PayloadType_MAIL_Text,
                CodeLang.PayloadType_SMS_Text,
                CodeLang.PayloadType_MMS_Text,
                CodeLang.PayloadType_GEOLOCATION_Text,
                CodeLang.PayloadType_PHONENUMBER_Text,
                CodeLang.PayloadType_WHATSAPPMESSAGE_Text,
                CodeLang.PayloadType_CONTACTDATA_Text,
                CodeLang.PayloadType_CALENDAREVENT_Text,
                CodeLang.PayloadType_SEPACREDITTRANSFER_Text,
                CodeLang.PayloadType_GS1DIGITALLINK_Text
            }
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)];

        /// <summary>
        /// Select the name and index in the payload type list
        /// </summary>
        /// <param name="picker"></param>
        internal static void SelectPayloadTypeIndex(Picker picker)
        {
            // If there is no saved payload type name then set it to the default payload type name
            if (string.IsNullOrEmpty(cPayloadType))
            {
                cPayloadType = cPayloadTypeDefault;
            }

            // Search for the name of the payload type in the picker list
            nPayloadTypeIndex = picker.Items.IndexOf(cPayloadType);

            // If the payload type name was not found in the list then set it to the default name
            if (nPayloadTypeIndex < 0)
            {
                cPayloadType = cPayloadTypeDefault;

                // Search for the name of the payload type in the picker list
                nPayloadTypeIndex = picker.Items.IndexOf(cPayloadType);
            }

            // If the payload type name was not found in the list then set it to the first payload type name
            if (nPayloadTypeIndex < 0)
            {
                nPayloadTypeIndex = 0;
                cPayloadType = picker.Items[nPayloadTypeIndex];
            }

            // Select the payload type in the picker
            picker.SelectedIndex = nPayloadTypeIndex;
        }

        /// <summary>
        /// Attempts to handle and share the specified payload text using the most appropriate mechanism based on its
        /// content, such as opening links, sharing contacts, or displaying Wi‑Fi details.
        /// </summary>
        /// <remarks>The method detects the type of the payload by inspecting its prefix and performs an
        /// action suitable for that type, such as launching a browser, opening Wi‑Fi settings, or sharing files. If the
        /// payload type is not recognized, a generic share operation is used. The method is asynchronous and returns
        /// immediately; callers should not rely on its completion for further logic.</remarks>
        /// <param name="text">The payload text to process and share. This can be a URL, Wi‑Fi QR payload, telephone number, vCard,
        /// calendar event, or other supported format. Cannot be null or whitespace.</param>
        internal static async Task SharePayloadTypes(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            // WhatsApp short link
            if (text.StartsWith("https://wa.me/", StringComparison.OrdinalIgnoreCase))
            {
                await Launcher.Default.OpenAsync(new Uri(text));
            }

            // Wi‑Fi QR payload: show details and offer to copy or open Wi‑Fi settings
            else if (text.StartsWith("WIFI:", StringComparison.OrdinalIgnoreCase))
            {
                string ssid = string.Empty, pass = string.Empty, auth = string.Empty;
                string payload = text[5..];
                
                foreach (string part in payload.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (part.StartsWith("S:"))
                    {
                        ssid = Uri.UnescapeDataString(part.AsSpan(2));
                    }
                    else if (part.StartsWith("P:"))
                    {
                        pass = Uri.UnescapeDataString(part.AsSpan(2));
                    }
                    else if (part.StartsWith("T:"))
                    {
                        auth = part[2..];
                    }
                }

                // string message = $"SSID: {ssid}\nPassword: {pass}\nEncryption: {auth}";
                string action = await Application.Current!.Windows[0].Page!.DisplayActionSheetAsync(CodeLang.WiFiNetworkDetected_Text, CodeLang.ButtonClose_Text, null, CodeLang.ButtonCopy_Text, CodeLang.WiFiOpenSettings_Text);

                if (action == CodeLang.ButtonCopy_Text)
                {
                    await Clipboard.Default.SetTextAsync($"SSID:{ssid};P:{pass};");
                }
                else if (action == CodeLang.WiFiOpenSettings_Text)
                {
#if ANDROID
                    try
                    {
                        var intent = new Android.Content.Intent(Android.Provider.Settings.ActionWifiSettings);
                        intent.SetFlags(Android.Content.ActivityFlags.NewTask);
                        Android.App.Application.Context.StartActivity(intent);
                    }
                    catch
                    {
                        // fallback to launcher
                        await Launcher.Default.OpenAsync(new Uri("ms-settings:network-wifi"));
                    }
#elif WINDOWS
                    await Launcher.Default.OpenAsync(new Uri("ms-settings:network-wifi"));
#elif IOS
                    // iOS doesn't reliably allow opening Wi‑Fi settings from apps on all iOS versions.
                    await Application.Current!.Windows[0].Page!.DisplayAlertAsync("", CodeLang.WiFiJoinNetwork_Text, CodeLang.ButtonClose_Text);
#else
                    await Application.Current!.Windows[0].Page!.DisplayAlertAsync("", CodeLang.WiFiOpenSettingsNotSupported_Text, CodeLang.ButtonClose_Text);
#endif
                }
            }

            // Generic URI handlers (mailto, sms, mms, geo, etc.)
            else if (text.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) ||
                text.StartsWith("sms:", StringComparison.OrdinalIgnoreCase) ||
                text.StartsWith("mms:", StringComparison.OrdinalIgnoreCase) ||
                text.StartsWith("geo:", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    await Launcher.Default.OpenAsync(new Uri(text));
                }
                catch (Exception Exception)
                {
                    Debug.WriteLine($"ClassPayloadTypes.SharePayloadTypes - Failed to open URI: {text}\n{Exception.Message}");
                }
            }

            // Telephone numbers - prefer PhoneDialer where available
            else if (text.StartsWith("tel:", StringComparison.OrdinalIgnoreCase))
            {
                string number = text[4..];
                try
                {
                    PhoneDialer.Default.Open(number);
                }
                catch
                {
                    await Launcher.Default.OpenAsync(new Uri(text));
                }
            }

            // Contact (vCard) - write to a temp .vcf and let the system open/share it
            else if (text.StartsWith("BEGIN:VCARD", StringComparison.OrdinalIgnoreCase))
            {
                string file = System.IO.Path.Combine(FileSystem.Current.CacheDirectory, $"contact_{DateTime.Now:yyyyMMddHHmmss}.vcf");
                System.IO.File.WriteAllText(file, text);
                await Launcher.Default.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(file)
                });
            }

            // Calendar event (iCal) - write to a temp .ics and let the system open/share it
            else if (text.StartsWith("BEGIN:VCALENDAR", StringComparison.OrdinalIgnoreCase) || text.Contains("BEGIN:VEVENT"))
            {
                string file = System.IO.Path.Combine(FileSystem.Current.CacheDirectory, $"event_{DateTime.Now:yyyyMMddHHmmss}.ics");
                System.IO.File.WriteAllText(file, text);
                await Launcher.Default.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(file)
                });
            }

            // Bookmark - treat as URL - Does not work - No longer supported ???
            else if (text.StartsWith("MEBKM:", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    await Launcher.Default.OpenAsync(new Uri(text));
                }
                catch (Exception Exception)
                {
                    // No Activity found to handle Intent { act=android.intent.action.VIEW dat=MEBKM: flg=0x14000000 xflg=0x4 }
                    Debug.WriteLine("SharePayloadTypes Bookmark: " + Exception.Message);
                }
            }

            // Fallback: use existing generic share method
            // Generic URI handlers (http, https, ftp, file, etc.) - GS1 Digital link
            else
            {
                _ = ClassUtilities.ShareBarcodeResultAsync(text);
            }
        }
    }
}

/*
GS1 - Global Standards One
https://www.gs1.org/standards/gs1-digital-link
https://ref.gs1.org/standards/digital-link/uri-syntax/
https://ref.gs1.org/test-suites/resolver/

GS1 AI stands for GS1 Application Identifier, a numeric prefix that defines the meaning and format of data in barcodes and RFID tags.

Overview
A GS1 Application Identifier (AI) is a two- to four-digit number used in the GS1 system to indicate the type and format of
the data that follows in a barcode or RFID tags.
It allows scanners and software to correctly interpret the encoded information, which can include product identifiers,
batch numbers, serial numbers, expiration dates, and other attributes.

Structure and Function
Prefix: The AI itself is the numeric prefix that signals the type of data.
Data Field: The information following the AI can be fixed-length (e.g., GTIN, dates) or variable-length (e.g., batch
or serial numbers). Variable-length fields often require a FNC1 separator to indicate the end of the field.
Encoding: AIs are used in various GS1 barcode types, including GS1-128, GS1 DataMatrix, GS1 DataBar, and GS1 QR Codes.

Purpose and Advantages
Standardization: Provides a globally recognized method to encode additional product or logistical information.
Traceability: Enables tracking of products through the supply chain by encoding batch, lot, or serial numbers.
Data Clarity: Ensures that scanning systems can accurately interpret multiple data elements within a single barcode.

Examples of Common AIs
(01): GTIN (Global Trade Item Number)
(10): Batch or lot number
(17): Expiration date
(21): Serial number

Each AI has a specific format and length, ensuring consistent interpretation across industries and countries.

In summary, GS1 AIs are essential for encoding structured, meaningful data in barcodes, enabling efficient product
identification, traceability, and supply chain management.

------------------------------------------------------------------------------------------------------------------------------

GS1 Digital Link Standard: URI Syntax
-------------------------------------
4.3 Primary identification keys
The following rules indicate which GS1 Application Identifiers (GS1 AI) for simple GS1 identifiers are considered as primary identification keys for GS1 Digital Link URI.

gtin-code	    =	"01"	; GTIN
itip-code	    =	"8006"	; ITIP
gmn-code	    =	"8013"	; Global Model Number
cpid-code	    =	"8010"	; CPID
gln-code	    =	"414"	; Physical Location GLN
payTo-code	    =	"415"	; GLN of invoicing party
partyGln-code   =	"417"	; Party GLN
gsrnp-code	    =	"8017"	; GSRN of the Provider
gsrn-code	    =	"8018"	; GSRN of the Recipient
gcn-code	    =	"255"	; GCN
sscc-code	    =	"00"	; SSCC
gdti-code	    =	"253"	; GDTI
ginc-code	    =	"401"	; GINC
gsin-code	    =	"402"	; GSIN
grai-code	    =	"8003"	; GRAI
giai-code	    =	"8004"	; GIAI

4.4 Key qualifiers
The following rules indicate which GS1 Application Identifiers (GS1 AI) for GS1 identifier extensions are considered as
key qualifiers for a GS1 Digital Link URI.
The combination of a primary identification key and key qualifier forms a compound GS1 identifier.

cpv-code	    =	"22"	; Consumer Product Variant
lot-code	    =	"10"	; Batch/Lot identifier
ser-code	    =	"21"	; GTIN Serial Number
cpsn-code	    =	"8011"	; CPID Serial Number
glnx-code	    =	"254"	; GLN extension
refno-code	    =	"8020"	; Payment Reference Number
srin-code	    =	"8019"	; Service Relation Instance Number
tpx-code	    =	"235"	; third-party controlled serialised extension to GTIN
uic-ext-code	=	"7040"	; GS1 UIC with Extension 1 and Importer Index

4.5 Primary identification key formats
The following rules express the format of the values of the primary identification keys.
Note : the GS1 General Specifications [GENSPECS] define further restrictions on some of these values, particularly for those
which include a GS1 check digit, GS1 check character pair, indicator digit or extension digit.
Please refer to the GS1 General Specifications [GENSPECS] for further details.

gtin-value	    =	14DIGIT	; GTIN-8, GTIN-12 and GTIN-13 SHALL be expressed as 14 digits, with leading zeroes serving as filler digits
itip-value	    =	14DIGIT 2DIGIT 2DIGIT ; 14 digits then 2 digits then 2 digits
gmn-value	    =	1*25XCHAR ; 1-25 characters from 82-chr subset
cpid-value	    =	1*30YCHAR ; 1-30 characters from 39-chr subset
gln-value	    =	13DIGIT	; exactly 13 digits
payTo-value	    =	13DIGIT	; exactly 13 digits
partyGln-value	=	13DIGIT	; exactly 13 digits
gsrnp-value	    =	18DIGIT	; exactly 18 digits
gsrn-value	    =	18DIGIT	; exactly 18 digits
gcn-value	    =	13DIGIT [1*12DIGIT]	; 13 digits then optional 1-12 digits
sscc-value	    =	18DIGIT	; exactly 18 digits
gdti-value	    =	13DIGIT [1*17XCHAR]	; 13 digits then optional 1-17 characters from the 82-character subset
ginc-value	    =	1*30XCHAR ; 1-30 characters from the 82-character subset
gsin-value	    =	17DIGIT	; exactly 17 digits
grai-value	    =	13DIGIT [1*16XCHAR]	; 13 digits then optional 1-16 characters from the 82-character subset of ISO/IEC 646
giai-value	    =	1*30XCHAR ; 1-30 characters from 82-chr subset

4.6 Key qualifier formats 
The following rules express the format of the values of the key qualifiers of primary identification keys: 
cpv-value       = 1*20XCHAR ; 1-20 characters from 82-chr subset 
lot-value       = 1*20XCHAR ; 1-20 characters from 82-chr subset 
ser-value       = 1*20XCHAR ; 1-20 characters from 82-chr subset 
cpsn-value      = 1*12DIGIT ; 1-12 digits 
glnx-value      = 1*20XCHAR ; 1-20 characters from 82-chr subset 
refno-value     = 1*25XCHAR ; 1-25 characters from 82-chr subset 
srin-value      = 1*10DIGIT ; 1-10 digits 
tpx-value       = 1*28XCHAR ; 1-28 characters from 82-chr subset 
uic-ext-value   = 1DIGIT 3XCHAR ; 1 digit then 3 characters from 82-chr subset

4.7 Primary identification key concatenation
The following rules express how each primary identification key code and its value should be 
concatenated (for use within the URI path information): 
gtin-comp       = "/" gtin-code "/" gtin-value 
itip-comp       = "/" itip-code "/" itip-value 
gmn-comp        = "/" gmn-code "/" gmn-value 
cpid-comp       = "/" cpid-code "/" cpid-value 
gln-comp        = "/" gln-code "/" gln-value 
payTo-comp      = "/" payTo-code "/" payTo-value 
partyGln-comp   = "/" partyGln-code "/" partyGln-value 
gsrnp-comp      = "/" gsrnp-code "/" gsrnp-value 
gsrn-comp       = "/" gsrn-code "/" gsrn-value 
gcn-comp        = "/" gcn-code "/" gcn-value 
sscc-comp       = "/" sscc-code "/" sscc-value 
gdti-comp       = "/" gdti-code "/" gdti-value 
ginc-comp       = "/" ginc-code "/" ginc-value 
gsin-comp       = "/" gsin-code "/" gsin-value 
grai-comp       = "/" grai-code "/" "0" grai-value 
giai-comp       = "/" giai-code "/" giai-value 

4.8 Key qualifier concatenation
The following rules express how each key qualifier and its value should be concatenated (for use 
within the URI path information): 
cpv-comp        = "/" cpv-code "/" cpv-value
lot-comp        = "/" lot-code "/" lot-value
ser-comp        = "/" ser-code "/" ser-value
cpsn-comp       = "/" cpsn-code "/" cpsn-value
glnx-comp       = "/" glnx-code "/" glnx-value
refno-comp      = "/" refno-code "/" refno-value
srin-comp       = "/" srin-code "/" srin-value
tpx-comp        = "/" tpx-code "/" tpx-value
uic-ext-comp    = "/" uic-ext-code "/" uic-ext-value

4.9 Path element order 
The following rules express how the URI path information should be structured for each primary 
identification key. Note that some primary identification keys such as SSCC do not have any 
associated key qualifier. Other primary identification keys such as GTIN, may have multiple key 
qualifiers. The square bracket notation indicates that the enclosed key qualifier component may be 
omitted but the sequence in which they appear is important and must be preserved. For example, 
the rule for gtin-path would permit any of these: 

/01/09520123456788/22/2A/10/ABC123/21/12345XYZ 
/01/09520123456788/10/ABC123/ 
/01/09520123456788/10/ABC123/21/12345XYZ 
/01/09520123456788/21/12345XYZ 

but does not permit strings such as: 
/01/09520123456788/21/12345XYZ/10/ABC123 

in which the sequential ordering of the key qualifier components is not preserved. 

gtin-path       = gtin-comp  [cpv-comp] [lot-comp] [ser-comp]   = /01/14DIGIT [/22/1*20XCHAR] [/10/1*20XCHAR] [/21/1*20XCHAR]
itip-path       = itip-comp  [cpv-comp] [lot-comp] [ser-comp]   = /8006/14DIGIT 2DIGIT 2DIGIT [/22/1*20XCHAR] [/10/1*20XCHAR] [/21/1*20XCHAR]
gmn-path        = gmn-comp                                      = /8013/1*25XCHAR
cpid-path       = cpid-comp  [cpsn-comp]                        = /8010/1*30YCHAR [/8011/1*30YCHAR]
gln-path        = gln-comp   [glnx-comp]                        = /414/13DIGIT [/254/1*20XCHAR]
payTo-path      = payTo-comp refNo-comp                         = /415/13DIGIT /8020/1*25XCHAR
partyGln-path   = partyGln-comp                                 = /417/13DIGIT
gsrnp-path      = gsrnp-comp [srin-comp]                        = /8017/18DIGIT [/8019/1*10DIGIT]
gsrn-path       = gsrn-comp  [srin-comp]                        = /8018/18DIGIT [/8019/1*10DIGIT]
gcn-path        = gcn-comp                                      = /255/13DIGIT [1*12DIGIT]
sscc-path       = sscc-comp                                     = /00/18DIGIT
gdti-path       = gdti-comp                                     = /253/13DIGIT [1*17XCHAR]
ginc-path       = ginc-comp                                     = /401/1*30XCHAR
gsin-path       = gsin-comp                                     = /402/17DIGIT
grai-path       = grai-comp                                     = /8003/13DIGIT [1*16XCHAR]
giai-path       = giai-comp                                     = /8004/1*30XCHAR

upui-path       = upui-comp
eoid-path       = eoid-comp
fid-path        = fid-comp
mid-path        = mid-comp

The following rule simply states that any of the above is considered as a gs1path (which will be referenced in a later rule). 
gs1path =   gtin-path / itip-path / gmn-path / cpid-path / gln-path /  
            payTo-path / partyGln-path / gsrnp-path / gsrn-path /  
            gcn-path / sscc-path / gdti-path / ginc-path / gsin-path / 
            grai-path / giai-path / 
            upui-path / eoid-path / fid-path / mid-path

        =   01 / 8006 / 8013 / 8010 / 414 / 415 / 417 / 8017 / 8018 / 255 / 00 / 253 / 401 / 402 / 8003 / 8004

 
 
GS1 Identification Keys with a Check Digit

• GTIN    /01/ (Global Trade Item Number): Has a check digit at the last (14th) position.
• ITIP  /8006/ (Individual Trade Item Piece): Has a check digit at the 14th position.
• GMN   /8013/ (Global Model Number): Includes a pair of check characters rather than a single check digit.
• GLN    /414/ (Global Location Number): Has a check digit at the last (13th) position.
• GSRN  /8018/ (Global Service Relation Number): Includes a check digit.
• GCN    /255/ (Global Coupon Number): Includes a check digit.
• SSCC    /00/ (Serial Shipping Container Code): Has a check digit at the last (18th) position.
• GDTI   /253/ (Global Document Type Identifier): Includes a check digit.
• GINC   /401/ (Global Identification Number for Consignment): Includes a check digit. ???
• GSIN   /402/ (Global Shipment Identification Number): Includes a check digit.
• GRAI  /8003/ (Global Returnable Asset Identifier): Includes a check digit.

GS1 Identification Keys WITHOUT a Check Digit

• CPID  /8010/ (Component/Part Identifier): Does not have a check digit.
• GIAI  /8004/ (Global Individual Asset Identifier): Does not have a check digit.

The ITIP (Individual Trade Item Piece) identifier does contain a check digit.
Because an ITIP code is embedded directly within a GS1 Application Identifier (AI 8006 or AI 8026), its internal structure relies on standard GTIN formatting.

How the Check Digit Works in an ITIP

The complete ITIP /8006/ value is 18 digits long and is broken down as follows:
• Digits 1–14: The GTIN of the trade item piece. The 14th digit is the standard Modulo-10 check digit calculated specifically for this 14-digit sequence.
• Digits 15–16: The Piece Index (the specific number of this piece).
• Digits 17–18: The Total Pieces (the total number of pieces that make up the trade item).
So, while the check digit does not sit at the very end of the entire 18-digit ITIP string, it is present at the 14th digit position to validate the core GTIN component of the piece.


Is that check digit for all keys calculated the same way? 
Yes, almost all numeric GS1 identification keys use the same Modulo-10 algorithm, though exceptions like the
Global Model Number (GMN) use a different check character format.

The Standard Modulo-10 Calculation Steps

For standard keys like the GTIN, GLN, SSCC, and GSIN, the check digit is computed using a consistent step-by-step
math formula starting from the rightmost digit of the key body:
1. Align from the right: Start at the last digit of the key body and move left.
2. Apply alternating weights: Multiply the value of each position sequentially by alternating weights
   of 3 and 1 (starting with multiplying the first digit on the right by 3).
3. Sum the products: Add all the multiplication results together to get a total sum.
4. Find the next multiple of 10: Subtract the sum from the nearest equal or higher multiple of 10.
5. Determine the check digit: The resulting difference is your check digit (if the sum already ends in zero, the check digit is 0).

Key Exceptions

• Global Model Number (GMN): Uses a pair of check characters (alphanumeric check characters) instead of
  a single Modulo-10 numeric digit.
• GIAI and CPID: These keys do not have a check digit at all.

 
 
 */