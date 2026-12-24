using System.Resources;
using System.Text.RegularExpressions;

namespace BarcodeGenerator
{
    internal partial class ClassPayloadGS1Validation
    {
        // Character sets
        private static readonly string _DIGIT = "0123456789";
        private static readonly string _UPPERALPHA = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly string _LOWERALPHA = "abcdefghijklmnopqrstuvwxyz";
        private static readonly string _YSYMBOL = "-#/";
        private static readonly string _ZSYMBOL = "-_=";
        private static readonly string _XSYMBOL = "\"-._!%&+,/*[]';:<>=?";

        // 39-character subset of ISO/IEC 646 (for GS1 identifiers) - YCHAR = DIGIT / UPPERALPHA / YSYMBOL 
        private static readonly string _YCHAR_39CharacterSubset = _DIGIT + _UPPERALPHA + _YSYMBOL;

        // 64-character subset of ISO/IEC 646 (for GS1 identifiers) - ZCHAR = DIGIT / UPPERALPHA / LOWERALPHA / ZSYMBOL
        private static readonly string _ZCHAR_64CharacterSubset = _DIGIT + _UPPERALPHA + _LOWERALPHA + _ZSYMBOL;

        // 82-character subset of ISO/IEC 646 (for GS1 identifiers) - XCHAR = DIGIT / UPPERALPHA / LOWERALPHA / XSYMBOL
        private static readonly string _XCHAR_82CharacterSubset = _DIGIT + _UPPERALPHA + _LOWERALPHA + _XSYMBOL;

        // Character set for IBAN (International Bank Account Number) validation - 1 * 34 XCHAR = 1-34 characters
        private static readonly string _IBAN_CharacterSet = _DIGIT + _UPPERALPHA;

        // Selection between amount and coupon for the application identifier (AI) 390n - "Amount" or "Coupon"
        private static string cSelectAmountCoupon = "Amount";

        // Selection between trade and logistic measures for the application identifier (AI) 3nnn - "Trade" or "Logistic"
        //private static string cSelectTradeLogistic = "Trade";

        // Error message for GS1 identifier validation
        internal static string cErrorMessage = string.Empty;

        // App IDs that are allowed to appear only once in the GS1 identifier
        private static readonly List<string> listAllowedOnce = [ "(310", "(320", "(356", "(357", "(311", "(321", "(322", "(323",
            "(312", "(324", "(325", "(326", "(313", "(327", "(328", "(329", "(314", "(350", "(351", "(352", "(315", "(316", "(360",
            "(361", "(364", "(365", "(366", "(337", "(330", "(340", "(331", "(341", "(342", "(343", "(332", "(344", "(345", "(346",
            "(333", "(347", "(348", "(349", "(334", "(353", "(354", "(355", "(335", "(336", "(362", "(363", "(367", "(368", "(369",
            "(390", "(391", "(392", "(393", "(394", "(395" ];

        /// <summary>
        /// Splits the GS1 identifier into key-value pairs, where the key is surrounded by and left parenthesis and
        /// a right parenthesis, and adds them to the dictionary dicGs1 - example: (01)09520123456788(21)ABC123
        /// </summary>
        /// <param name="gs1Identifier">The GS1 identifier to split into key-value pairs.</param>
        private static void SplitKeyValuePairsParenthesis(string gs1Identifier)
        {
            ClassLoadDataFromFile.dicGs1.Clear();

            if (string.IsNullOrWhiteSpace(gs1Identifier))
            {
                return;
            }

            int index = 0;
            while (index < gs1Identifier.Length)
            {
                if (gs1Identifier[index] == '(')
                {
                    int closingParenIndex = gs1Identifier.IndexOf(')', index);
                    if (closingParenIndex > index)
                    {
                        string key = gs1Identifier[(index + 1)..closingParenIndex];
                        index = closingParenIndex + 1;

                        // Find the next opening parenthesis or the end of the string
                        int nextOpeningParenIndex = gs1Identifier.IndexOf('(', index);
                        string value = nextOpeningParenIndex > index ? gs1Identifier[index..nextOpeningParenIndex] : gs1Identifier[index..];
                        ClassLoadDataFromFile.dicGs1[key] = value;
                        index += value.Length;
                    }
                    else
                    {
                        break; // Malformed input, exit the loop
                    }
                }
                else
                {
                    index++;
                }
            }
        }

        /// <summary>
        /// Determines whether the specified string is a valid GS1 identifier
        /// </summary>
        /// <param name="cPayloadTypeURL">The payload type URL.</param>
        /// <param name="editor">The Editor containing the GS1 identifier string to validate.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if the GS1 identifier is valid; otherwise, false.</returns>
        internal static async Task<bool> IsValidGS1IdentifierAsync(string cPayloadTypeURL, Editor editor)
        {
            bool bIsValid = true;

            // Split the GS1 identifier into key-value pairs and add them to the dictionary
            SplitKeyValuePairsParenthesis(editor.Text);

            Debug.WriteLine($"Length dictionary _knownGs1AppIDs: {ClassLoadDataFromFile._knownGs1AppIDs.Count}");

            // Validate each key-value pair in the dictionary
            foreach (KeyValuePair<string, string> kvp in ClassLoadDataFromFile.dicGs1)
            {
                Debug.WriteLine($"AI: {kvp.Key}, Value: {kvp.Value}, Value length: {kvp.Value.Length}");

                // For validation without the validation in 'IsValidGS1IdentifierPart2Async',
                // comment out the line below and uncomment 'bIsValid = true;'. This is useful for testing and debugging purposes.
                // To enable the validation in 'IsValidGS1IdentifierPart2Async', uncomment the line below
                // and comment out 'bIsValid = true;'.
                //bIsValid &= await IsValidGS1IdentifierPart2Async(editor, kvp.Key, kvp.Value);
                bIsValid &= await LoadGS1AIData(editor, kvp.Key, kvp.Value);
                //bIsValid = true;

                // If the GS1 identifier is not valid, display an error message and return false to indicate that the validation failed
                if (!bIsValid)
                {
                    await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                        CodeLang.ErrorTitle_Text,
                        $"{CodeLang.GS1ApplicationIdentifier_Text} {kvp.Key} - {GetKnownGs1AppIDValue(kvp.Key)} - {GetKnownGs1ValuePattern(kvp.Key)}\n\n{GetKnownGs1AppIDValueFromLangResource(kvp.Key)}.\n\n{cErrorMessage}",
                        CodeLang.ButtonClose_Text);

                    _ = editor.Focus();
                    return false;
                }
            }

            // Split the GS1 identifier into key-value pairs and add them to the dictionary
            // Needs to be done again because the GS1 identifier may have been modified during validation (e.g., padding with leading zeroes)
            SplitKeyValuePairsParenthesis(editor.Text);

            // Order the GS1 identifier to a valid GS1 Digital Link
            string gs1DigitalLink = ClassBarcodeFormat.OrderGS1DigitalLink();

            // Format the GS1 identifier to a valid GS1 Digital Link
            gs1DigitalLink = await ClassBarcodeFormat.FormatGS1DigitalLink(cPayloadTypeURL, gs1DigitalLink);

            if (string.IsNullOrEmpty(gs1DigitalLink))
            {
                _ = editor.Focus();
                return false;
            }

            editor.Text = gs1DigitalLink;
            return bIsValid;
        }

        /// <summary>
        /// Determines whether the specified string is a valid GS1 identifier
        /// </summary>
        /// <param name="editor">The Editor containing the GS1 identifier string to validate.</param>
        /// <param name="cKey">The GS1 key to validate.</param>
        /// <param name="cValue">The GS1 value to validate.</param>
        /// <returns>true if the specified string is a valid GS1 identifier; otherwise, false.</returns>
        private static async Task<bool> IsValidGS1IdentifierPart2Async(Editor editor, string cKey, string cValue)
        {
            // GS1 Digital Link Test Suite: https://ref.gs1.org/test-suites/resolver/
            // GS1 Digital Link Validator: https://qrbolt.com/en/validate-gs1
            // FeatherQR Playground: https://guitarrapc.github.io/FeatherQR/

            // Variables
            string gs1Identifier = editor.Text;
            cErrorMessage = string.Empty;
            int nValueLength = 0;
            int nValueLengthMax = 0;

            // Lists to store missing and not allowed application IDs
            List<string> listInvalidAppId = [];
            List<string> listMandatoryAppIdAND = [];
            List<string> listMandatoryAppIdOR = [];
            List<string> listMandatoryAppIdXOR = [];

            // Check if the key in the GS1 identifier exists in the array of valid keys
            if (!IsKnownGs1AppID(cKey))
            {
                cErrorMessage = CodeLang.ErrorGS1AppIDInvalid_Text;
                return false;
            }

            // Numeric identification formats with check digit modulo 10 (18 AIs)
            if (cKey is "00" or "01" or "02" or "253" or "255" or "402" or "410" or "411" or "412" or "413" or "414" or "415"
                or "416" or "417" or "8003" or "8006" or "8017" or "8018")
            {
                switch (cKey)
                {
                    case "410":                 // shipToLoc-code 410 - GLN of ship-to location = 13DIGIT ; exactly 13 digits
                    case "411":                 // billToLoc-code 411 - GLN of bill-to location = 13DIGIT ; exactly 13 digits
                    case "412":                 // purchaseFrom-code 412 - GLN of ship-from location = 13DIGIT ; exactly 13 digits
                    case "413":                 // shipForLoc-code 413 - GLN of ship-for location = 13DIGIT ; exactly 13 digits
                    case "414":                 // gln-code 414 - Physical / Global Location Number (GLN) = 13DIGIT ; exactly 13 digits
                        nValueLength = 13;
                        break;
                    case "415":                 // payTo-code 415 - GLN of invoicing party = 13DIGIT ; exactly 13 digits
                        nValueLength = 13;
                        listMandatoryAppIdAND.Add("(8020)");
                        break;
                    case "416":                 // prodServLoc-code 416 - GLN of product / service location = 13DIGIT ; exactly 13 digits
                    case "417":                 // partyGln-code 417 - Party GLN = 13DIGIT ; exactly 13 digits
                        nValueLength = 13;
                        break;
                    case "253":                 // gdti-code 253 - Global Document Type Identifier (GDTI) = 13DIGIT [1*17XCHAR] ; 13 digits then optional 1 - 17 characters ; from the 82-character subset
                        nValueLength = 13;
                        nValueLengthMax = 30;
                        break;
                    case "8003":                // grai-code 8003 - Global Returnable Asset Identifier (GRAI) = 0 + 13DIGIT [1*16XCHAR] ; 13 digits then optional 1 - 16 characters ; from the 82-character subset
                        nValueLength = 14;
                        nValueLengthMax = 30;
                        break;
                    case "255":                 // gcn-code 255 - Global Coupon Number (GCN) = 13DIGIT [1*12DIGIT] ; 13 digits then optional 1 - 12 digits
                        nValueLength = 13;
                        nValueLengthMax = 25;
                        listInvalidAppId.AddRange(["(01)", "(02)", "(415)", "(8006)", "(8020)", "(8026)"]);
                        break;
                    case "01":                  // gtin-code 01 - Global Trade Item Number (GTIN) = 14DIGIT ; GTIN-8, GTIN-12 and GTIN-13 SHALL be expressed as 14 digits, with leading zeroes serving as filler digits
                        nValueLength = 14;
                        listInvalidAppId.AddRange(["(02)", "(37)", "(255)"]);
                        //if (cValue.StartsWith('0'))
                        //{
                        //    listMandatoryAppIdOR.AddRange(["(30)", "(3nnn)"]);
                        //}
                        //else if (cValue.StartsWith('9'))
                        //{
                        //    listMandatoryAppIdAND.Add("(242)");
                        //    listMandatoryAppIdOR.AddRange(["(30)", "(3nnn)", "(8001)"]);
                        //}
                        break;
                    case "02":                  // content 02 = 14DIGIT
                        nValueLength = 14;
                        listInvalidAppId.Add("(01)");
                        listMandatoryAppIdAND.AddRange(["(00)", "(37)"]);
                        if (cValue.StartsWith('9'))
                        {
                            listMandatoryAppIdOR.AddRange(["(30)", "(3nnn)", "(8001)"]);
                        }
                        break;
                    case "8006":                // itip-code 8006 - International Ticketing Information Protocol (ITIP) = 14DIGIT 2DIGIT 2DIGIT ; 14 digits then 2 digits then 2 digits
                        nValueLength = 14;
                        nValueLengthMax = 18;
                        listInvalidAppId.AddRange(["(01)", "(37)"]);
                        break;
                    case "402":                 // gsin-code 402 - Global Shipment Identification Number (GSIN) = 17DIGIT ; exactly 17 digits
                        nValueLength = 17;
                        break;
                    case "00":                  // sscc-code 00 - Serial Shipping Container Code (SSCC) = 18DIGIT ; exactly 18 digits 
                    case "8017":                // gsrnp-code 8017 -  GSRN of the Provider = 18DIGIT ; exactly 18 digits
                        nValueLength = 18;
                        listInvalidAppId.Add("(8018)");
                        break;
                    case "8018":                // gsrn-code 8018 - GSRN of the Recipient = 18DIGIT ; exactly 18 digits
                        nValueLength = 18;
                        listInvalidAppId.Add("(8017)");
                        break;
                }

                if (cKey == "8003")
                {
                    /* Why the confusion about "13 or 14 digits" for AI 8003?
                    The core asset identity (Company Prefix +Asset Type + Check Digit) technically totals 13 digits of unique payload data.
                    However, GS1 standard data structures always require a mandatory leading filler zero in the leftmost position when
                    encoding AI 8003. This zero pads the field to an absolute total of 14 digits, making it structurally consistent
                    for processing systems and barcode symbologies.
                    ABNF syntax for GRAI [AI (8003)] corrected to align with GS1 General Specifications,
                    use of "0" as pad character, not as part of GRAI value */

                    if (cValue[0] != '0' && cValue.Length < nValueLengthMax)
                    {
                        int valueStart = GetValueStart(gs1Identifier, cKey, cValue);
                        int originalLength = cValue.Length;
                        cValue = $"0{cValue}";
                        gs1Identifier = gs1Identifier.Remove(valueStart, originalLength).Insert(valueStart, cValue);
                        editor.Text = gs1Identifier;
                    }
                }

                // Pad the value to nValueLength digits and replace only the value belonging to AI
                if (cValue.Length < nValueLength)
                {
                    cValue = FillWithLeadingZeros(editor, ref gs1Identifier, cKey, cValue, nValueLength);
                }

                // If the value length is greater than the expected length, return false
                switch (nValueLengthMax)
                {
                    case 0:
                        if (cValue.Length > nValueLength)
                        {
                            cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, nValueLength)}";
                            return false;
                        }
                        break;
                    default:
                        if (cValue.Length > nValueLengthMax)
                        {
                            cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, nValueLength, nValueLengthMax)}";
                            return false;
                        }
                        break;
                }

                // The value must have a valid check digit - (01)09520123456788 is valid, (01)09520123456789 is invalid
                if (!ClassPayloadValidation.ValidateValueCheckDigitModulo10(cValue, nValueLength))
                {
                    return false;
                }

                // The rest of the characters of the GS1 identifier must be from the 82-character subset (from character nValueLength to the end)
                if (cKey is "253" or "8003")
                {
                    if (cValue.Length > nValueLength && !ValueIsInCharacterSubset(cValue[nValueLength..], _XCHAR_82CharacterSubset))
                    {
                        return false;
                    }
                }

                // The rest of the characters of the GS1 identifier must be numeric (from character nValueLength to the end)
                else if (cKey is "255" or "8006")
                {
                    if (cValue.Length > nValueLength && !ValueIsDigit(cValue[nValueLength..]))
                    {
                        return false;
                    }
                }

                if (cKey == "8006" && cValue.Length < nValueLengthMax)
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, nValueLengthMax)}";
                    return false;
                }
            }

            // Character identification formats using the 82-character subset (88 AIs)
            else if (cKey is "10" or "21" or "22" or "235" or "240" or "241" or "243" or "250" or "251" or "254"
                or "400" or "401" or "403" or "420" or "427" or "4300" or "4301" or "4302" or "4303" or "4304" or "4305" or "4306"
                or "4307" or "4308" or "4310" or "4311" or "4312" or "4313" or "4314" or "4315" or "4316" or "4317" or "4318" or "4319" or "4320"
                or "7002" or "7005" or "7008" or "7009" or "7010" or "7020" or "7021" or "7022" or "7023" or "7041" or "710"
                or "711" or "712" or "713" or "714" or "715" or "716" or "717"
                or "7230" or "7231" or "7232" or "7233" or "7234" or "7235" or "7236" or "7237" or "7238" or "7239"
                or "7240" or "7242" or "7253" or "7254" or "7255" or "7256" or "7257" or "7259"
                or "8002" or "8004" or "8009" or "8012" or "8020" or "8110" or "8112"
                or "90" or "91" or "92" or "93" or "94" or "95" or "96" or "97" or "98" or "99")
            {
                switch (cKey)
                {
                    case "7010":                // prodMethod-code 7010 - Production Method = 1*2XCHAR ; 1-2 characters
                        nValueLength = 1;
                        nValueLengthMax = 2;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "427":                 // originSubdivision-code 427 - Country Subdivision Code = 1*3XCHAR ; 1-3 characters
                        nValueLength = 1;
                        nValueLengthMax = 3;
                        listMandatoryAppIdAND.Add("(422)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "7008":                // aquaticSpecies-code 7008 - Aquatic Species = 1*3XCHAR ; 1-3 characters
                        nValueLength = 1;
                        nValueLengthMax = 3;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "7041":                // ufrgtUnitType-code 7041 - Unit of Freight Type = 1*4XCHAR ; 1-4 characters
                        nValueLength = 1;
                        nValueLengthMax = 4;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "7009":                // fishingGearType-code 7009 - Fishing Gear Type = 1*10XCHAR ; 1-10 characters
                        nValueLength = 1;
                        nValueLengthMax = 10;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "7255":                // suffix-code 7255 - Suffix = 1*10XCHAR ; 1-10 characters
                        nValueLength = 1;
                        nValueLengthMax = 10;
                        listInvalidAppId.AddRange(["(7256)", "(7259)"]);
                        listMandatoryAppIdXOR.AddRange(["(8017)", "(8018)"]);
                        break;
                    case "7005":                // catchArea-code 7005 - Catch Area = 1*12XCHAR ; 1-12 characters
                        nValueLength = 1;
                        nValueLengthMax = 12;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "10":                  // lot-code 10 - Batch/Lot identifier = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        break;
                    case "22":                  // cpv-code 22 - Consumer Product Variant (CPV) = 1*20XCHAR ; 1-20 characters
                    case "243":                 // pcn-code 243 - Product Component / Part Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdAND.Add("(01)");
                        break;
                    case "254":                 // glnx-code 254 - GLN extension = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdAND.Add("(414)");
                        break;
                    case "710":                 // nhrnPZN-code 710 - National Health Reimbursement Number (NHRN) / Pharmazentralnummer (PZN) = 1*20XCHAR ; 1-20 characters
                    case "711":                 // nhrnCIP-code 711 - National Health Reimbursement Number (NHRN) / Classification of Pharmaceutical Products (CIP) = 1*20XCHAR ; 1-20 characters
                    case "712":                 // nhrnCN-code 712 - National Health Reimbursement Number (NHRN) / Code National (CN) = 1*20XCHAR ; 1-20 characters
                    case "713":                 // nhrnDRN-code 713 - National Health Reimbursement Number (NHRN) / Drug Reimbursement Number (DRN) = 1*20XCHAR ; 1-20 characters
                    case "714":                 // nhrnAIM-code 714 - National Health Reimbursement Number (NHRN) / Arzneimittelindex (AIM) = 1*20XCHAR ; 1-20 characters
                    case "715":                 // nhrnUS-code 715 - National Health Reimbursement Number (NHRN) / United States = 1*20XCHAR ; 1-20 characters
                    case "716":                 // nhrnAIC-code 716 - National Health Reimbursement Number (NHRN) / Australian Medicines Index (AIC) = 1*20XCHAR ; 1-20 characters
                    case "717":                 // nhrnSRN-code 717 - National Health Reimbursement Number (NHRN) / Swedish Reimbursement Number (SRN) = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdAND.Add("(01)");
                        break;
                    case "4318":                // rtnToPost-code 4318 - Return-to postal code = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "7020":                // refurbLot-code 7020 - Refurbished Lot Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdAND.Add("(416)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "7021":                // funcStat-code 7021 - Functional Status = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "7022":                // revStat-code 7022 - Revision Status = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdAND.Add("(7021)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "7240":                // protocol-code 7240 - Protocol Identifier = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "8002":                // cmtNo-code 8002 - Component / Part Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        break;
                    case "8012":                // version-code 8012 - Version / Model Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "21":                  // ser-code 21 - GTIN Serial Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listInvalidAppId.Add("(235)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "420":                 // shipToPost-code 420 - Ship-to postal code = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listInvalidAppId.Add("(421)");
                        break;
                    case "7242":                // vcn-code 7242 - Version Control Number = 1*25XCHAR ; 1-25 characters
                        nValueLength = 1;
                        nValueLengthMax = 25;
                        listMandatoryAppIdXOR.AddRange(["(8017)", "(8018)"]);
                        break;
                    case "8020":                // refno-code 8020 - Payment Reference Number = 1*25XCHAR ; 1-25 characters
                        nValueLength = 1;
                        nValueLengthMax = 25;
                        listMandatoryAppIdAND.Add("(415)");
                        break;
                    case "235":                 // tpx-code 235 - third-party controlled serialised extension to GTIN = 1*28XCHAR ; 1-28 characters
                        nValueLength = 1;
                        nValueLengthMax = 28;
                        listMandatoryAppIdAND.Add("(01)");
                        break;
                    case "90":                  // mutual-code 90 - Mutually Defined = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        break;
                    case "240":                 // additionalId-code 240 - Additional Product Identification = 1*30XCHAR ; 1-30 characters
                    case "241":                 // custPartNo-code 241 - Customer Part Number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        break;
                    case "250":                 // secondarySerial Number-code 250 - Secondary Serial Number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMandatoryAppIdAND.Add("(21)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "251":                 // refToSourceParameter-code 251 - Reference to Source Parameter = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                        break;
                    case "400":                 // orderNumber-code 400 - Purchase Order Number = 1*30XCHAR ; 1-30 characters
                    case "401":                 // ginc-code 401 - Global Identification Number for Consignment (GINC) = 1*30XCHAR ; 1 - 30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        break;
                    case "403":                 // route-code 403 - Route Code = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "4308":                // shipToPhone-code 4308 - Ship-to phone number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "4319":                // rtnToPhone-code 4319 - Return-to phone number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "7002":                // meatCut-code 7002 - Meat Cut Code = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "7023":                // giaiAssembly-code 7023 - Global Individual Asset Identifier (GIAI) Assembly = 1*30XCHAR ; 1-30 characters
                    case "8004":                // giai-code 8004 - Global Individual Asset Identifier (GIAI) = 1*30XCHAR  ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        break;
                    case "4300":                // shipToComp-code 4300 - Ship-to company name = 1*35XCHAR ; 1-35 characters
                    case "4301":                // shipToName-code 4301 - Ship-to name = 1*35XCHAR ; 1-35 characters
                        nValueLength = 1;
                        nValueLengthMax = 35;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "4310":                // rtnToComp-code 4310 - Return-to company name = 1*35XCHAR ; 1-35 characters
                    case "4311":                // rtnToName-code 4311 - Return-to name = 1*35XCHAR ; 1-35 characters
                    case "4320":                // srvDescription-code 4320 - Service Description = 1*35XCHAR ; 1-35 characters
                        nValueLength = 1;
                        nValueLengthMax = 35;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "7253":                // familyName-code 7253 - Family Name = 1*40XCHAR ; 1-40 characters
                    case "7254":                // givenName-code 7254 - Given Name = 1*40XCHAR ; 1-40 characters
                        nValueLength = 1;
                        nValueLengthMax = 40;
                        listInvalidAppId.AddRange(["(7256)", "(7259)"]);
                        listMandatoryAppIdXOR.AddRange(["(8017)", "(8018)"]);
                        break;
                    case "7259":                // baby-code 7259 - Baby Name = 1*40XCHAR ; 1-40 characters
                        nValueLength = 1;
                        nValueLengthMax = 40;
                        listInvalidAppId.AddRange(["(7253)", "(7254)", "(7255)", "(7256)"]);
                        listMandatoryAppIdAND.Add("(8018)");
                        break;
                    case "8009":                // gsln-code 8009 - Global Shipment Location Number (GSLN) = 1*50XCHAR ; 1-50 characters
                        nValueLength = 1;
                        nValueLengthMax = 50;
                        listMandatoryAppIdOR.AddRange(["(01)", "(00)"]);
                        break;
                    case "4302":                // shipToAdd1-code 4302 - Ship-to address line 1 = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "4303":                // shipToAdd2-code 4303 - Ship-to address line 2 = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMandatoryAppIdAND.AddRange(["(4302)", "(00)"]);
                        break;
                    case "4304":                // shipToSub-code 4304 - Ship-to sub-division = 1*70XCHAR ; 1-70 characters
                    case "4305":                // shipToLocality-code 4305 - Ship-to locality = 1*70XCHAR ; 1-70 characters
                    case "4306":                // shipToReg-code 4306 - Ship-to region = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "4312":                // rtnToAdd1-code 4312 - Return-to address line 1 = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "4313":                // rtnToAdd2-code 4313 - Return-to address line 2 = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMandatoryAppIdAND.AddRange(["(00)", "(4312)"]);
                        break;
                    case "4314":                // rtnToSub-code 4314 - Return-to sub-division = 1*70XCHAR ; 1-70 characters
                    case "4315":                // rtnToLoc-code 4315 - Return-to locality = 1*70XCHAR ; 1-70 characters
                    case "4316":                // rtnToReg-code 4316 - Return-to region = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "7257":                // personAddr-code 7257 - Person Address = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMandatoryAppIdAND.Add("(8018)");
                        break;
                    case "8110":                // couponIDNA-code 8110 - Coupon Identification Number (CIN) = 1*70XCHAR ; 1-70 characters
                    case "8112":                // paperlessCouponIDNA-code 8112 - Paperless Coupon Identification Number (CIN) = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        break;
                    case "91" or "92" or "93" or "94" or "95" or "96" or "97" or "98" or "99": // internalCode 91-99 - Internal Company Code = 1*90XCHAR ; 1-90 characters
                        nValueLength = 1;
                        nValueLengthMax = 90;
                        break;
                    case "7256":                // fullName-code 7256 - Full Name = 1*90XCHAR ; 1-90 characters
                        nValueLength = 1;
                        nValueLengthMax = 90;
                        listInvalidAppId.AddRange(["(7253)", "(7254)", "(7255)", "(7259)"]);
                        listMandatoryAppIdXOR.AddRange(["(8017)", "(8018)"]);
                        break;
                    case "4307":                // shipToCountry-code 4307 - Ship-to / Deliver-to country code = 
                    case "4317":                // rtnToEmail-code 4317 - Return-to email address =
                        nValueLength = 2;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "7230" or "7231" or "7232" or "7233" or "7234" or "7235" or "7236" or "7237" or "7238" or "7239":  // certificationRefCode = 2XCHAR 1*28XCHAR
                        nValueLength = 3;
                        nValueLengthMax = 30;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(8004)"]);
                        break;
                }

                // If the value length is smaller or greater than the expected length, return false
                switch (nValueLengthMax)
                {
                    case 0:
                        if (cValue.Length != nValueLength)
                        {
                            cErrorMessage = $"{string.Format(CodeLang.ErrorLengthCharacters_Text, nValueLength)}";
                            return false;
                        }
                        break;
                    default:
                        if (cValue.Length < nValueLength || cValue.Length > nValueLengthMax)
                        {
                            cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, nValueLength, nValueLengthMax)}";
                            return false;
                        }
                        break;
                }

                // The characters of the GS1 identifier must be from the 82-character subset
                if (!ValueIsInCharacterSubset(cValue, _XCHAR_82CharacterSubset))
                {
                    return false;
                }
            }

            // Numeric identification formats without check digit (46 AIs)
            else if (cKey is "20" or "30" or "37" or "242" or "422" or "423" or "424" or "425" or "426"
                or "3900" or "3901" or "3902" or "3903" or "3904" or "3905" or "3906" or "3907" or "3908" or "3909" or "3920"
                or "3921" or "3922" or "3923" or "3924" or "3925" or "3926" or "3927" or "3928" or "3929"
                or "3940" or "3941" or "3942" or "3943" or "4309" or "7001" or "7004" or "7241" or "7252"
                or "8001" or "8011" or "8019" or "8026" or "8040" or "8041" or "8042" or "8111")
            {
                switch (cKey)
                {
                    case "7252":                // bioSex = 1 DIGIT
                        nValueLength = 1;
                        listMandatoryAppIdAND.Add("(8018)");
                        break;
                    case "7004":                // activePotency = 1-4 DIGIT 
                        nValueLength = 1;
                        nValueLengthMax = 4;
                        listMandatoryAppIdAND.AddRange(["(01)", "(10)"]);
                        break;
                    case "242":                 // mtoVariant = 1-6 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 6;
                        //if (gs1Identifier.Contains("(01)9"))
                        //{
                        //    listMandatoryAppIdXOR.AddRange(["(02)", "(8006)", "(8026)"]);
                        //}
                        //else if (gs1Identifier.Contains("(02)9"))
                        //{
                        //    listMandatoryAppIdXOR.AddRange(["(01)", "(8006)", "(8026)"]);
                        //}
                        //else if (gs1Identifier.Contains("(8006)9"))
                        //{
                        //    listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8026)"]);
                        //}
                        //else if (gs1Identifier.Contains("(8026)9"))
                        //{
                        //    listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)"]);
                        //}
                        //else
                        //{
                        //    listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        //}
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        break;
                    case "30":                  // varCount = 1-8 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 8;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "37":                  // count = 1-8 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 8;
                        listMandatoryAppIdAND.Add("(00)");
                        listMandatoryAppIdXOR.AddRange(["(02)", "(8026)"]);
                        break;
                    case "8019":                // srin code = 1-10 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 10;
                        listMandatoryAppIdXOR.AddRange(["(8017)", "(8018)"]);
                        break;
                    case "8011":                // cpsn code = 1-12 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 12;
                        listMandatoryAppIdAND.Add("(8010)");
                        break;
                    case "3900" or "3901" or "3902" or "3903" or "3904" or "3905" or "3906" or "3907" or "3908" or "3909":  // coupon value = 1-15 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 15;
                        // Amount payable – single monetary area
                        if (cSelectAmountCoupon == "Amount")
                        {
                            listInvalidAppId.AddRange(["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)",
                                "(3917)", "(3918)", "(3919)"]);
                            listMandatoryAppIdAND.AddRange(["(8020)", "(415)"]);
                        }
                        // Coupon value - single monetary area
                        else if (cSelectAmountCoupon == "Coupon")
                        {
                            listInvalidAppId.AddRange(["(3940)", "(3941)", "(3942)", "(3943)", "(3944)", "(3945)", "(3946)",
                                "(3947)", "(3948)", "(3949)", "(8111)"]);
                            listMandatoryAppIdAND.Add("(255)");
                        }
                        break;
                    case "3920" or "3921" or "3922" or "3923" or "3924" or "3925" or "3926" or "3927" or "3928" or "3929":  // priceCode = 1-15 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 15;
                        listInvalidAppId.Add("(393n)");
                        listMandatoryAppIdXOR.AddRange(["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"]);
                        break;
                    case "20":                  // variant-code = 2 DIGIT
                        nValueLength = 2;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        break;
                    case "7241":                // aidcMediaType = 2 DIGIT
                        nValueLength = 2;
                        listMandatoryAppIdXOR.AddRange(["(8017)", "(8018)"]);
                        break;
                    case "422":                 // origin = 3 DIGIT
                        nValueLength = 3;
                        listInvalidAppId.Add("(426)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        break;
                    case "424":                 // countryProcess = 3 DIGIT
                        nValueLength = 3;
                        listInvalidAppId.Add("(426)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "426":                 // countryFullProcess = 3 DIGIT
                        nValueLength = 3;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "3940" or "3941" or "3942" or "3943":  // percentOffCode coupon = 4 DIGIT - The fourth digit of this AI indicates the number of decimal places
                        nValueLength = 4;
                        listInvalidAppId.Add("(8111)");
                        listMandatoryAppIdAND.Add("(255)");
                        break;
                    case "8111":                // Loyalty points of a coupons = 4 DIGIT
                        nValueLength = 4;
                        listMandatoryAppIdAND.Add("(255)");
                        break;
                    case "7001":                // nsn-code = 13 DIGIT
                        nValueLength = 13;
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        break;
                    case "8001":                // dimensions = 14 DIGIT - AI (8001) - Roll products - width, length, core diameter, direction, splices
                        nValueLength = 14;
                        listMandatoryAppIdAND.Add("(01)");
                        break;
                    case "8040":                // imei = 15 DIGIT
                        nValueLength = 15;
                        listMandatoryAppIdAND.AddRange(["(01)", "(21)"]);
                        break;
                    case "8041":                // imei2 = 15 DIGIT
                        nValueLength = 15;
                        listMandatoryAppIdAND.AddRange(["(01)", "(21)", "(8040)"]);
                        break;
                    case "423":                 // scountryInitialProcess = 3 DIGIT 1-12 DIGIT
                    case "425":                 // countryDisassembly = 3 DIGIT 1-12 DIGIT
                        nValueLength = 4;
                        nValueLengthMax = 15;
                        listInvalidAppId.Add("(426)");
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case "8026":                // itipContent = 14 DIGIT 2 DIGIT 2  DIGIT
                        nValueLength = 18;
                        listInvalidAppId.AddRange(["(02)", "(8006)"]);
                        listMandatoryAppIdAND.AddRange(["(00)", "(37)"]);
                        break;
                    case "4309":                // shipToGeo = 20 DIGIT
                        nValueLength = 20;
                        listMandatoryAppIdAND.Add("(00)");
                        break;
                    case "8042":                // eSim = 32 DIGIT
                        nValueLength = 32;
                        listMandatoryAppIdAND.AddRange(["(01)", "(21)", "(8040)"]);
                        break;
                }

                // If the value length is greater than the expected length, return false
                switch (nValueLengthMax)
                {
                    case 0:
                        if (cValue.Length != nValueLength)
                        {
                            cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, nValueLength)}";
                            return false;
                        }
                        break;
                    default:
                        if (cValue.Length < nValueLength || cValue.Length > nValueLengthMax)
                        {
                            cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, nValueLength, nValueLengthMax)}";
                            return false;
                        }
                        break;
                }

                // The characters of the GS1 identifier must be numeric
                if (!ValueIsDigit(cValue))
                {
                    return false;
                }
            }

            // Primary identification key formats (x 16 -> 2 AIs)

            // gmn-code 8013 - Global Model Number (GMN) = 4DIGIT 1*21XCHAR ; 4 digits 1-21 characters from 82-character subset
            else if (cKey == "8013")
            {
                // If the GS1 identifier does not have a length of 6-25 characters, return false
                if (cValue.Length is < 6 or > 25)  // GMN must be 6-25 characters long when using the MOD 1021 prime-weighted algorithm method for check digit validation
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 6, 25)}";
                    return false;
                }

                // The characters of the GS1 identifier must be from the 82-character subset
                else if (!ValueIsInCharacterSubset(cValue, _XCHAR_82CharacterSubset))
                {
                    return false;
                }

                // Check if the GMN is a valid GS1 identifier by validating the check digit using the MOD 1021 prime-weighted algorithm method
                // The GMN must have a valid check digit - (01)00000000000123(8013)1987654Ad4X4bL5ttr2310c2K is valid, (01)00000000000123(8013)ABC is invalid
                // 1987654Ad4X4bL5ttr2310c2K - is a valid sample GMN (25 characters, the maximum length):
                // 1987654Ad4X4bL5ttr2310c - GS1 Company Prefix (all digits, at the start), followed by a model reference chosen by the company
                // 2K - Check character pair, calculated from the preceding 23 characters

                // Take te value with the check characters (the last two characters) and calculate the check characters using the MOD 1021 prime-weighted algorithm method
                if (cValue.Length > 2)
                {
                    string checkChars = ClassPayloadValidation.CalculateCheckCharactersModulo1021(cValue);
                    if (checkChars != cValue[^2..] || string.IsNullOrEmpty(checkChars))
                    {
                        return false;
                    }
                }
            }

            // cpid-code 8010 - Component / Part Identifier (CPID) = 1*30YCHAR ; 1-30 characters from 39-character subset
            else if (cKey == "8010")
            {
                // If the GS1 identifier does not have a length of 1-30 characters, return false
                if (cValue.Length is < 1 or > 30)
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 1, 30)}";
                    return false;
                }

                // The characters of the GS1 identifier must be from the 39-character subset
                else if (!ValueIsInCharacterSubset(cValue, _YCHAR_39CharacterSubset))
                {
                    return false;
                }
            }

            // Key qualifier formats ( x 9 -> 1)

            // uic-ext-code 7040 - GS1 UIC with Extension 1 and Importer Index = 1DIGIT 3XCHAR ; 1 digit then 3 characters from 82-character subset
            else if (cKey == "7040")
            {
                // If the GS1 identifier does not have a length of 4 characters, return false
                if (cValue.Length != 4)
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthCharacters_Text, 4)}";
                    return false;
                }

                // The first character of the GS1 identifier must be numeric
                if (!ValueIsDigit(cValue[..1]))
                {
                    return false;
                }

                // The characters of the GS1 identifier must be from the 82-character subset (from character 2 to the end)
                else if (cValue.Length > 1)
                {
                    if (!ValueIsInCharacterSubset(cValue[1..], _XCHAR_82CharacterSubset))
                    {
                        return false;
                    }
                }
            }

            // Data attributes

            // Boolean

            // BOOLEAN - 1 * 1 DIGIT - 0 / 1 - 0 = false, 1 = true - dangerousGoods, authToLeave, sigRequired
            else if (cKey is "4321" or "4322" or "4323")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 1)}  -> 0 / 1";

                if (cValue.Length != 1 || cValue != "0" || cValue != "1" || !ValueIsDigit(cValue))
                {
                    return false;
                }

                listMandatoryAppIdAND.Add("(00)");
            }

            // Characters

            // 1 * 34 XCHAR - IBAN (International Bank Account Number) - (415)0000000000123(8020)ABC(8007)DE75512108001245126199 is valid - DE75512108001245126195 is invalid
            // https://ref.gs1.org/standards/genspecs/ - If element string then mandatory associated element string 8020 and 415 
            else if (cKey is "8007")
            {
                if (cValue.Length is < 1 or > 34 || !ValueIsInCharacterSubset(cValue, _IBAN_CharacterSet))
                {
                    return false;
                }

                if (!ClassPayloadValidation.IsValidIban(null!, cValue))
                {
                    cErrorMessage = $"{CodeLang.ErrorIbanInvalid_Text}";
                    return false;
                }

                listMandatoryAppIdAND.AddRange(["(8020)", "(415)"]);
            }

            // 1 * 90 ZCHAR - digSig
            else if (cKey is "8030")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 1, 90)}";

                if (cValue.Length is < 1 or > 90 || !ValueIsInCharacterSubset(cValue, _ZCHAR_64CharacterSubset))
                {
                    return false;
                }

                if (gs1Identifier.Contains("(01)") || gs1Identifier.Contains("(8006)"))
                {
                    listMandatoryAppIdAND.Add("(21)");
                }
                else if (gs1Identifier.Contains("(21)"))
                {
                    listMandatoryAppIdXOR.AddRange(["(01)", "(8006)"]);
                }
                else
                {
                    listMandatoryAppIdAND.AddRange(["(8010)", "(8011)"]);
                }

                if (!gs1Identifier.Contains("(01)") && !gs1Identifier.Contains("(8006)") && !gs1Identifier.Contains("(21)")
                    && !gs1Identifier.Contains("(8010)") && !gs1Identifier.Contains("(8011)"))
                {
                    listMandatoryAppIdXOR.AddRange(["(8003)", "(8004)", "(8017)", "(8018)", "(00)", "(253)", "(255)"]);
                }
            }

            // Digits

            // 1 DIGIT "/" 1 DIGIT - birthSequenceParameter = "7258=" 1DIGIT "/" 1DIGIT
            else if (cKey is "7258")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 3)}  -> 0/0";

                if (cValue.Length != 3 || !ValueIsDigit(cValue[..1]) || cValue[1] != '/' || !ValueIsDigit(cValue[2..]))
                {
                    return false;
                }

                listMandatoryAppIdAND.AddRange(["(8018)", "(7259)"]);
            }

            // 3 DIGIT 1 * 15 DIGIT - ISO currency code - amountISOCode, priceISOCode
            else if (cKey is "3910" or "3911" or "3912" or "3913" or "3914" or "3915" or "3916" or "3917" or "3918" or "3919"
                or "3930" or "3931" or "3932" or "3933" or "3934" or "3935" or "3936" or "3937" or "3938" or "3939")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 4, 18)}";

                if (cValue.Length is < 4 or > 18 || !ValueIsDigit(cValue) || !IsKnownISOCurrencyCode(cValue[..3]))
                {
                    return false;
                }

                if (cKey.StartsWith("391"))
                {
                    listMandatoryAppIdAND.AddRange(["(8020)", "(415)"]);
                }

                else if (cKey.StartsWith("393"))
                {
                    listMandatoryAppIdXOR.AddRange(["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"]);
                }
            }

            // 6 DIGIT ["-"] - maxTempFParameter, maxTempCParameter, minTempFParameter, minTempCParameter - 6DIGIT ["-"]
            else if (cKey is "4330" or "4331" or "4332" or "4333")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 6, 7)}  -> 000000 / 000000-";

                if (cValue.Length is < 6 or > 7 || !ValueIsDigit(cValue[..6]))
                {
                    return false;
                }

                if (cValue.Length == 7 && !cValue.EndsWith('-'))
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 7)}  -> 000000-";
                    return false;
                }

                // Check if the GS1 application ID has a not allowed application ID in the GS1 identifier
                switch (cKey)
                {
                    case "4330":
                        listInvalidAppId.Add("(4331)");
                        break;
                    case "4331":
                        listInvalidAppId.Add("(4330)");
                        break;
                    case "4332":
                        listInvalidAppId.Add("(4333)");
                        break;
                    case "4333":
                        listInvalidAppId.Add("(4332)");
                        break;
                }

                listMandatoryAppIdAND.Add("(00)");
            }

            // 18 DIGIT [1 * 2 DIGIT] - pSimParameter - = "8043=" 18DIGIT [1*2DIGIT]
            else if (cKey is "8043")
            {
                switch (cValue.Length)
                {
                    case 18 when ValueIsDigit(cValue):
                        break;
                    case 19 when ValueIsDigit(cValue):
                        break;
                    case 20 when ValueIsDigit(cValue):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 18, 20)}";
                        return false;
                }

                listMandatoryAppIdAND.AddRange(["(01)", "(21)", "(8040)"]);
            }

            // Mixed/others: digits and characters

            // 3 DIGIT 1 * 9 XCHAR - ISO country code - shipToPostISOParameter = "421=" 3DIGIT 1*9XCHAR
            else if (cKey is "421")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 4, 12)}";

                if (cValue.Length is < 4 or > 12 || !ValueIsDigit(cValue[..3]) || !IsKnownISOCountryCode(cValue[..3]))
                {
                    return false;
                }

                // Check if the GS1 application ID has a not allowed application ID in the GS1 identifier
                listInvalidAppId.Add("(4307)");
            }

            // 3 DIGIT 1 * 27 XCHAR - ISO country code - processorCode = 3DIGIT 1*27XCHAR
            else if (cKey is "7030" or "7031" or "7032" or "7033" or "7034" or "7035" or "7036" or "7037" or "7038" or "7039")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 4, 30)}";

                if (cValue.Length is < 4 or > 30 || !ValueIsDigit(cValue[..3]) || !IsKnownISOCountryCode(cValue[..3]))
                {
                    return false;
                }

                listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
            }

            // Dates / times (x 16)

            // 6 DIGIT (date YYMMDD)
            else if (cKey is "11" or "12" or "13" or "15" or "16" or "17" or "4326" or "7006")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 6)}";

                if (cValue.Length != 6 || !ValueIsDigit(cValue) || !IsDate(cValue, "yyMMdd"))
                {
                    return false;
                }

                switch (cKey)
                {
                    case "11" or "13" or "15" or "16":
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(8006)", "(8026)"]);
                        break;
                    case "12":
                        listMandatoryAppIdAND.AddRange(["(8020)", "(415)"]);
                        break;
                    case "17":
                        //if (cSelectAmountCoupon == "Coupon")
                        //{
                        //    listMandatoryAppIdAND.Add("(255)");
                        //}
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)", "(255)", "(8006)", "(8026)"]);
                        break;
                }

                if (cKey == "4326")
                {
                    listMandatoryAppIdAND.Add("(00)");
                }
                else if (cKey == "7006")
                {
                    listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                }
            }

            // 6 DIGIT [4 DIGIT] (date/time YYMMDD[hhmm]) - testByDateParameter = "7011=" 6DIGIT [4DIGIT]
            else if (cKey is "7011")
            {
                switch (cValue.Length)
                {
                    case 6 when ValueIsDigit(cValue) && IsDate(cValue, "yyMMdd"):
                        break;
                    case 10 when ValueIsDigit(cValue) && IsDate(cValue[..6], "yyMMdd") && IsTime(cValue.Substring(6, 4), "HHmm"):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 6, 10)}  -> 6 / 10";
                        return false;
                }

                listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
            }

            // 6 DIGIT [6 DIGIT] (date YYMMDD[YYMMDD]) - harvestDateParameter = "7007=" 6DIGIT[6DIGIT]
            else if (cKey is "7007")
            {
                switch (cValue.Length)
                {
                    case 6 when ValueIsDigit(cValue) && IsDate(cValue, "yyMMdd"):
                        break;
                    case 12 when ValueIsDigit(cValue) && IsDate(cValue[..6], "yyMMdd") && IsDate(cValue.Substring(6, 6), "yyMMdd"):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 6, 12)}  -> 6 / 12";
                        return false;
                }

                listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
            }

            // 8 DIGIT (date YYYYMMDD) - dobParameter = "7250=" 8DIGIT 
            else if (cKey is "7250")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 8)}";

                if (cValue.Length != 8 || !ValueIsDigit(cValue) || !IsDate(cValue, "yyyyMMdd"))
                {
                    return false;
                }

                // Check if the GS1 application ID has a not allowed application ID in the GS1 identifier
                listInvalidAppId.Add("(7251)");
                listMandatoryAppIdAND.Add("(8018)");
            }

            // 8 DIGIT [2 DIGIT] [2 DIGIT] (date/time YYMMDDhh[mm][ss]) - prodTimeParameter = "8008=" 8DIGIT[2DIGIT][2DIGIT]
            else if (cKey is "8008")
            {
                switch (cValue.Length)
                {
                    case 8 when ValueIsDigit(cValue) && IsDate(cValue[..6], "yyMMdd") && IsTime(cValue.Substring(6, 2), "HH"):
                        break;
                    case 10 when ValueIsDigit(cValue) && IsDate(cValue[..6], "yyMMdd") && IsTime(cValue.Substring(6, 4), "HHmm"):
                        break;
                    case 12 when ValueIsDigit(cValue) && IsDate(cValue[..6], "yyMMdd") && IsTime(cValue.Substring(6, 6), "HHmmss"):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 8, 12)}  -> 8 / 10 / 12";
                        return false;
                }

                listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
            }

            // 10 DIGIT (date/time YYMMDDhhmm)
            else if (cKey is "4324" or "4325" or "7003")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 10)}";

                if (cValue.Length != 10 || !ValueIsDigit(cValue) || !IsDate(cValue[..6], "yyMMdd") || !IsTime(cValue.Substring(6, 4), "HHmm"))
                {
                    return false;
                }

                if (cKey is "4324" or "4325")
                {
                    listMandatoryAppIdAND.Add("(00)");
                }
                else if (cKey is "7003")
                {
                    listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                }
            }

            // 12 DIGIT (date/time YYYYMMDDhhmm) - dobTimeParameter = "7251=" 12DIGIT
            else if (cKey is "7251")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 12)}";

                if (cValue.Length != 12 || !ValueIsDigit(cValue) || !IsDate(cValue[..8], "yyyyMMdd") || !IsTime(cValue.Substring(8, 4), "HHmm"))
                {
                    return false;
                }

                listInvalidAppId.Add("(7250)");
                listMandatoryAppIdAND.Add("(8018)");
            }

            // Default 6 digits - Except for the following keys, which have specific validation rules and are handled separately above.

            // 6 DIGIT
            else if ((cKey.StartsWith('3') && cKey.Length == 4) || cKey is "8005")
            {
                // Pad the value to nValueLength digits and replace only the value belonging to AI
                if (cValue.Length < 6)
                {
                    cValue = FillWithLeadingZeros(editor, ref gs1Identifier, cKey, cValue, 6);
                }

                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 6)}";

                if (cValue.Length > 6 || !ValueIsDigit(cValue))
                {
                    return false;
                }

                switch (cKey)
                {
                    case var _ when cKey.StartsWith("31"):
                    case var _ when cKey.StartsWith("32"):
                    case var _ when cKey.StartsWith("350"):
                    case var _ when cKey.StartsWith("351"):
                    case var _ when cKey.StartsWith("352"):
                    case var _ when cKey.StartsWith("356"):
                    case var _ when cKey.StartsWith("357"):
                    case var _ when cKey.StartsWith("360"):
                    case var _ when cKey.StartsWith("361"):
                    case var _ when cKey.StartsWith("364"):
                    case var _ when cKey.StartsWith("365"):
                    case var _ when cKey.StartsWith("366"):
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                    case var _ when cKey.StartsWith("330"):
                    case var _ when cKey.StartsWith("331"):
                    case var _ when cKey.StartsWith("332"):
                    case var _ when cKey.StartsWith("333"):
                    case var _ when cKey.StartsWith("334"):
                    case var _ when cKey.StartsWith("335"):
                    case var _ when cKey.StartsWith("336"):
                    case var _ when cKey.StartsWith("34"):
                    case var _ when cKey.StartsWith("353"):
                    case var _ when cKey.StartsWith("354"):
                    case var _ when cKey.StartsWith("355"):
                    case var _ when cKey.StartsWith("362"):
                    case var _ when cKey.StartsWith("363"):
                    case var _ when cKey.StartsWith("367"):
                    case var _ when cKey.StartsWith("368"):
                    case var _ when cKey.StartsWith("369"):
                        listMandatoryAppIdXOR.AddRange(["(00)", "(01)"]);
                        break;
                    case var _ when cKey.StartsWith("337"):
                        listMandatoryAppIdXOR.Add("(01)");
                        break;
                    case var _ when cKey.StartsWith("395"):
                        listInvalidAppId.AddRange(["(8005)", "(392n)", "(393n)"]);
                        listMandatoryAppIdXOR.AddRange(["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"]);
                        break;
                    case "8005":
                        listMandatoryAppIdXOR.AddRange(["(01)", "(02)"]);
                        break;
                }
            }

            // Check the GS1 identifier for specific validation rules based on the application identifier (AI)

            // dimensions = 14 DIGIT - AI (8001) - Roll products - width, length, core diameter, direction, splices 
            // N1 to N4: slit width in millimetres (width of the roll) 
            // N5 to N9: actual length in metres
            // N10 to N12: internal core diameter in millimetres 
            // N13: winding direction(face out 0, face in 1, undefined 9)
            // N14: number of splices(0 to 8 = actual number, 9 = number unknown)
            if (cKey == "8001")
            {
                // Validate the value on digit 13 - winding direction(face out 0, face in 1, undefined 9)
                if (cValue[12] != '0' && cValue[12] != '1' && cValue[12] != '9')
                {
                    cErrorMessage = "(8001) The winding direction is invalid.\nThe value on position 13 must be 0 (face out), 1 (face in), or 9 (undefined).";
                    return false;
                }

                listMandatoryAppIdAND.Add("(01)");
            }

            // Check the GS1 identifier for Invalid pairings and Mandatory associations

            // Check if the GS1 application ID has an invalid application ID in the GS1 identifier
            if (!HasInvalidApplicationIdentifier(listInvalidAppId, gs1Identifier, cKey))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier AND
            if (!HasMandatoryApplicationIdentifierAND(listMandatoryAppIdAND, gs1Identifier))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier OR
            if (!HasMandatoryApplicationIdentifierOR(listMandatoryAppIdOR, gs1Identifier))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier XOR
            if (!HasMandatoryApplicationIdentifierXOR(listMandatoryAppIdXOR, gs1Identifier))
            {
                return false;
            }

            // Check if the GS1 identifier has any application identifiers that are allowed to appear only once
            if (!CountOccurrencesAppId(gs1Identifier))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Check if the provided key is a known GS1 Application Identifier (AI) by searching in the predefined list of known AIs
        /// </summary>
        /// <param name="cAppId"></param>
        /// <returns></returns>
        internal static bool IsKnownGs1AppID(string cAppId)
        {
            return ClassLoadDataFromFile._knownGs1AppIDs.ContainsKey(cAppId);
        }

        /// <summary>
        /// Get the short description of the provided application identifier (AI) and return the value from the predefined list of known
        /// GS1 Application Identifiers (AIs). If the AI is not found, return an empty string.
        /// </summary>
        /// <param name="cAppId"></param>
        /// <returns></returns>
        internal static string GetKnownGs1AppIDValue(string cAppId)
        {
            return ClassLoadDataFromFile._knownGs1AppIDs.TryGetValue(cAppId, out string? value) ? value : string.Empty;
        }

        /// <summary>
        /// Read a key from the language resource file and return the corresponding long description
        /// </summary>
        /// <param name="cAppId"></param>
        /// <returns></returns>
        internal static string GetKnownGs1AppIDValueFromLangResource(string cAppId)
        {
            // If the key starts with 3 and the length is 4, if the last character is not 0, then replace the last character with a zero
            if (cAppId.StartsWith('3') && cAppId.Length == 4 && cAppId[^1] != '0')
            {
                cAppId = cAppId[..3] + "0";
            }

            else if (cAppId.StartsWith("703") && cAppId.Length == 4 && cAppId[^1] != '0')
            {
                cAppId = cAppId[..3] + "0";
            }

            else if (cAppId.StartsWith("723") && cAppId.Length == 4 && cAppId[^1] != '0')
            {
                cAppId = cAppId[..3] + "0";
            }

            else if (cAppId.StartsWith('9') && cAppId.Length == 2 && cAppId[^1] != '1')
            {
                cAppId = cAppId[..1] + "1";
            }

            // Search the value in the resource file using the key and return the value. If the value is not found, return an empty string.
            ResourceManager rm = GS1AppIdLang.ResourceManager;
            string? value = rm.GetString(cAppId, CultureInfo.CurrentUICulture);
            return value ?? string.Empty;
        }

        /// <summary>
        /// Get the pattern of the provided application identifier(AI) and return the value from the predefined list of known
        /// GS1 Application Identifiers (AIs). If the AI is not found, return an empty string.
        /// </summary>
        /// <param name="cAppId"></param>
        /// <returns></returns>
        internal static string GetKnownGs1ValuePattern(string cAppId)
        {
            return ClassLoadDataFromFile._knownGs1ValuePatterns.TryGetValue(cAppId, out string? value) ? value : string.Empty;
        }

        /// <summary>
        /// Get the length of the IBAN code for a country code and return the value from the predefined list of known country codes
        /// </summary>
        /// <param name="cCountryCode"></param>
        /// <returns></returns>
        internal static int GetKnownIbanLengthValue(string cCountryCode)
        {
            return ClassLoadDataFromFile._knownIbanData.TryGetValue(cCountryCode, out int value) ? value : 0;
        }

        /// <summary>
        /// Check if the provided country code is a valid ISO country code by searching in the predefined list of known ISO country codes
        /// </summary>
        /// <param name="cCountryCode"></param>
        /// <returns></returns>
        private static bool IsKnownISOCountryCode(string cCountryCode)
        {
            try
            {
                for (int i = 0; i < ClassLoadDataFromFile._knownIsoCountryCodes.GetLength(0); i++)
                {
                    if (ClassLoadDataFromFile._knownIsoCountryCodes[i, 3] == cCountryCode)
                    {
                        return true;
                    }
                }

                // If the country code is not found, return false
                cErrorMessage = CodeLang.ErrorGS1CountryInvalid_Text;
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in IsKnownISOCountryCode: {ex.Message}");
                cErrorMessage = CodeLang.ErrorGS1CountryInvalid_Text;
                return false;
            }
        }

        /// <summary>
        /// Get the name of the country for a country code and return the value from the predefined list of known numeric country code
        /// </summary>
        /// <param name="cCountryCodeNum"></param>
        /// <returns></returns>
        internal static string GetKnownISOCountry(string cCountryCodeNum)
        {
            try
            {
                for (int i = 0; i < ClassLoadDataFromFile._knownIsoCountryCodes.GetLength(0); i++)
                {
                    if (ClassLoadDataFromFile._knownIsoCountryCodes[i, 3] == cCountryCodeNum)
                    {
                        return ClassLoadDataFromFile._knownIsoCountryCodes[i, 0];
                    }
                }

                // If the country code is not found, return an empty string
                return string.Empty;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetKnownISOCountry: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Check if the provided currency code is a valid ISO currency code by searching in the predefined list of known ISO currency codes
        /// </summary>
        /// <param name="cCurrencyCode"></param>
        /// <returns></returns>
        private static bool IsKnownISOCurrencyCode(string cCurrencyCode)
        {
            try
            {
                for (int i = 0; i < ClassLoadDataFromFile._knownIsoCurrencyCodes.GetLength(0); i++)
                {
                    if (ClassLoadDataFromFile._knownIsoCurrencyCodes[i, 3] == cCurrencyCode)
                    {
                        return true;
                    }
                }

                // If the currency code is not found, return false
                cErrorMessage = CodeLang.ErrorGS1CurrencyInvalid_Text;
                return false;
            }

            catch (Exception ex)
            {
                Debug.WriteLine($"Error in IsKnownISOCurrencyCode: {ex.Message}");
                cErrorMessage = CodeLang.ErrorGS1CurrencyInvalid_Text;
                return false;
            }
        }

        /// <summary>
        /// Get the name of the currency for a currency code and return the value from the predefined list of known numeric currency code
        /// </summary>
        /// <param name="cCurrencyCodeNum"></param>
        /// <returns></returns>
        internal static string GetKnownISOCurrency(string cCurrencyCodeNum)
        {
            try
            {
                for (int i = 0; i < ClassLoadDataFromFile._knownIsoCurrencyCodes.GetLength(0); i++)
                {
                    if (ClassLoadDataFromFile._knownIsoCurrencyCodes[i, 3] == cCurrencyCodeNum)
                    {
                        return ClassLoadDataFromFile._knownIsoCurrencyCodes[i, 2];
                    }
                }

                // If the currency code is not found, return an empty string
                return string.Empty;
            }

            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetKnownISOCurrency: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Get the start index of the value for the specified GS1 Application Identifier (AI) in the GS1 identifier string.
        /// </summary>
        /// <param name="gs1Identifier"></param>
        /// <param name="appID"></param>
        /// <param name="expectedValue"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static int GetValueStart(string gs1Identifier, string appID, string expectedValue)
        {
            int queryStart = gs1Identifier.IndexOf('(');
            string pathPart = queryStart >= 0 ? gs1Identifier[..queryStart] : gs1Identifier;
            string[] pathSegments = pathPart.Split(')', StringSplitOptions.RemoveEmptyEntries);
            int valueStart = -1;
            string? value = null;
            int position = 0;

            for (int i = 0; i + 1 < pathSegments.Length; i += 2)
            {
                int keyStart = pathPart.IndexOf(pathSegments[i], position, StringComparison.Ordinal);
                int segmentStart = pathPart.IndexOf(pathSegments[i + 1], keyStart + pathSegments[i].Length, StringComparison.Ordinal);
                if (pathSegments[i] == appID)
                {
                    valueStart = segmentStart;
                    value = pathSegments[i + 1];
                }
                position = segmentStart + pathSegments[i + 1].Length;
            }

            if (queryStart >= 0)
            {
                string queryPart = gs1Identifier[(queryStart + 1)..];
                string[] queryPairs = queryPart.Split('(', StringSplitOptions.RemoveEmptyEntries);
                position = queryStart + 1;
                foreach (string pair in queryPairs)
                {
                    int pairStart = gs1Identifier.IndexOf(pair, position, StringComparison.Ordinal);
                    int equalsIndex = pair.IndexOf(')');
                    if (equalsIndex > 0 && pair[..equalsIndex] == appID)
                    {
                        valueStart = pairStart + equalsIndex + 1;
                        value = pair[(equalsIndex + 1)..];
                    }
                    position = pairStart + pair.Length;
                }
            }

            if (valueStart < 0 || !string.Equals(value, expectedValue, StringComparison.Ordinal))
            {
                Debug.WriteLine("The AI 01 value no longer matches the GS1 identifier.");
            }

            return valueStart;
        }

        /// <summary>
        /// Determines whether a string consists only of digit characters - DIGIT
        /// </summary>
        /// <remarks>An empty string returns <see langword="true"/>. This method expects a non-null value.</remarks>
        /// <param name="value">The string to evaluate.</param>
        /// <returns><see langword="true"/> if all characters in <paramref name="value"/> are digits; otherwise, <see langword="false"/>.</returns>
        private static bool ValueIsDigit(string value)
        {
            foreach (char c in value)
            {
                if (!char.IsDigit(c))
                {
                    cErrorMessage = CodeLang.ErrorGS1NumberOnlyDigits_Text;
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Check if all characters are in the allowed character subset
        /// </summary>
        /// <param name="value"></param>
        /// <param name="characterSubset"></param>
        /// <returns></returns>
        private static bool ValueIsInCharacterSubset(string value, string characterSubset)
        {
            bool bIsValid;

            // If the input string is null or empty, it is considered invalid
            if (string.IsNullOrEmpty(value))
            {
                bIsValid = false;
            }

            // Check if all characters in the value are in the allowed set
            else
            {
                bIsValid = value.All(c => characterSubset.Contains(c));
            }

            if (!bIsValid)
            {
                cErrorMessage = CodeLang.ErrorGS1ValueContainsCharacterInvalid_Text;
            }

            return bIsValid;
        }

        /// <summary>
        /// Validates whether a string represents a date in the `yyMMdd` format using the invariant culture.
        /// </summary>
        /// <remarks>Parsing uses `DateTime.TryParseExact` with `DateTimeStyles.None`. When validation
        /// fails, `cErrorMessage` is set to `CodeLang.ErrorGS1DateInvalid_Text`.</remarks>
        /// <param name="input">Text to validate as a date in `yyMMdd` format.</param>
        /// <param name="format">The date format to validate against.</param>
        /// <returns>`true` if `input` is a valid date in `yyMMdd` format; otherwise, `false`.</returns>
        private static bool IsDate(string input, string format)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            // Try parsing with exact format "yyMMdd"
            bool bIsValid = DateTime.TryParseExact(
                input,
                format,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _ // discard parsed DateTime
            );

            if (!bIsValid)
            {
                cErrorMessage = CodeLang.ErrorGS1DateInvalid_Text;
            }

            return bIsValid;
        }

        /// <summary>
        /// Validate if a string is a time in the specified format
        /// </summary>
        /// <param name="input"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        private static bool IsTime(string input, string format)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            // Try parsing with exact format "HHmm"
            bool bIsValid = DateTime.TryParseExact(
                input,
                format,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _ // discard parsed DateTime
            );

            if (!bIsValid)
            {
                cErrorMessage = CodeLang.ErrorGS1TimeInvalid_Text;
            }

            return bIsValid;
        }

        /// <summary>
        /// Pad the value left with leading zeros
        /// </summary>
        /// <param name="editor"></param>
        /// <param name="gs1Identifier"></param>
        /// <param name="appID"></param>
        /// <param name="value"></param>
        /// <param name="totalLength"></param>
        /// <returns></returns>
        private static string FillWithLeadingZeros(Editor editor, ref string gs1Identifier, string appID, string value, int totalLength)
        {
            if (value.Length < totalLength)
            {
                int valueStart = GetValueStart(gs1Identifier, appID, value);
                int originalLength = value.Length;
                value = value.PadLeft(totalLength, '0');
                gs1Identifier = gs1Identifier.Remove(valueStart, originalLength).Insert(valueStart, value);
                editor.Text = gs1Identifier;
            }

            return value;
        }

        /// <summary>
        /// Check if the GS1 application ID has an invalid application ID in the GS1 identifier
        /// </summary>
        /// <param name="listInvalidAppId"></param>
        /// <param name="gs1Identifier"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static bool HasInvalidApplicationIdentifier(List<string> listInvalidAppId, string gs1Identifier, string key)
        {
            if (listInvalidAppId != null && listInvalidAppId.Count > 0)
            {
                string cAppId = string.Empty;

                foreach (string invalidAppId in listInvalidAppId)
                {
                    // Skip the check if the invalidAppId is the same as the current key
                    if (invalidAppId == $"({key})")
                    {
                        continue;
                    }

                    if (gs1Identifier.Contains(invalidAppId))
                    {
                        cAppId = string.IsNullOrEmpty(cAppId) ? invalidAppId : $"{cAppId} {invalidAppId}";
                    }

                    else if (invalidAppId == "(392n)" && gs1Identifier.Contains("(392"))
                    {
                        cAppId = string.IsNullOrEmpty(cAppId) ? invalidAppId : $"{cAppId} {invalidAppId}";
                    }

                    else if (invalidAppId == "(393n)" && gs1Identifier.Contains("(393"))
                    {
                        cAppId = string.IsNullOrEmpty(cAppId) ? invalidAppId : $"{cAppId} {invalidAppId}";
                    }

                    else if (invalidAppId == "(395n)" && gs1Identifier.Contains("(395"))
                    {
                        cAppId = string.IsNullOrEmpty(cAppId) ? invalidAppId : $"{cAppId} {invalidAppId}";
                    }
                }

                if (!string.IsNullOrEmpty(cAppId))
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorGS1AppIDNotAllowed_Text, cAppId)}";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Check if the GS1 application ID has a missing application ID in the GS1 identifier AND.
        /// AND means that all element strings SHALL appear on the physical entity.
        /// </summary>
        /// <param name="listMandatoryAppIdAND"></param>
        /// <param name="gs1Identifier"></param>
        /// <returns></returns>
        private static bool HasMandatoryApplicationIdentifierAND(List<string> listMandatoryAppIdAND, string gs1Identifier)
        {
            if (listMandatoryAppIdAND != null && listMandatoryAppIdAND.Count > 0)
            {
                string cAppId = string.Empty;

                foreach (string missingAppId in listMandatoryAppIdAND)
                {
                    if (!gs1Identifier.Contains(missingAppId))
                    {
                        cAppId = string.IsNullOrEmpty(cAppId) ? missingAppId : $"{cAppId} {missingAppId}";
                    }
                }

                if (!string.IsNullOrEmpty(cAppId))
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorGS1AppIDMissingAND_Text, cAppId)}";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Check if the GS1 application ID satisfies the OR requirement.
        /// At least one of the element strings in the list SHALL appear on the physical entity.
        /// </summary>
        /// <param name="listMandatoryAppIdOR">The list of alternative GS1 application IDs.</param>
        /// <param name="gs1Identifier">The GS1 identifier string to validate.</param>
        /// <returns>True if at least one ID is found; otherwise, false.</returns>
        private static bool HasMandatoryApplicationIdentifierOR(List<string> listMandatoryAppIdOR, string gs1Identifier)
        {
            // If there are no rules to check, it implicitly passes
            if (listMandatoryAppIdOR == null || listMandatoryAppIdOR.Count == 0)
            {
                return true;
            }

            // "OR" logic: True if ANY of the IDs are contained in the identifier
            bool hasAny = listMandatoryAppIdOR.Any(appId => gs1Identifier.Contains(appId));

            if (listMandatoryAppIdOR.Contains("(3nnn)") && gs1Identifier.Contains("(3"))
            {
                hasAny = true;
            }

            if (!hasAny)
            {
                string combinedAppIds = string.Empty;

                // If NONE were found, construct the error message with all missing IDs
                combinedAppIds = string.Join(" ", listMandatoryAppIdOR);
                cErrorMessage = string.Format(CodeLang.ErrorGS1AppIDMissingOR_Text, combinedAppIds);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Check whether exactly one of the application identifiers in the GS1 identifier XOR is present.
        /// XOR means that one of the element strings SHALL appear on the physical entity and the other element string SHALL NOT.
        /// </summary>
        /// <param name="listMandatoryAppIdXOR"></param>
        /// <param name="gs1Identifier"></param>
        /// <returns></returns>
        private static bool HasMandatoryApplicationIdentifierXOR(List<string> listMandatoryAppIdXOR, string gs1Identifier)
        {
            if (listMandatoryAppIdXOR == null || listMandatoryAppIdXOR.Count == 0)
            {
                return true;
            }

            int presentAppIdCount = 0;

            foreach (string appId in listMandatoryAppIdXOR)
            {
                if (gs1Identifier.Contains(appId))
                {
                    presentAppIdCount++;
                }

                else if (appId == "(31nn)" && gs1Identifier.Contains("(31"))
                {
                    presentAppIdCount++;
                }
                else if (appId == "(32nn)" && gs1Identifier.Contains("(32"))
                {
                    presentAppIdCount++;
                }
                else if (appId == "(35nn)" && gs1Identifier.Contains("(35"))
                {
                    presentAppIdCount++;
                }
                else if (appId == "(36nn)" && gs1Identifier.Contains("(36"))
                {
                    presentAppIdCount++;
                }
            }

            if (presentAppIdCount == 1)
            {
                return true;
            }

            string appIds;
            appIds = string.Join(" ", listMandatoryAppIdXOR);
            cErrorMessage = string.Format(CodeLang.ErrorGS1AppIDMissingXOR_Text, appIds);
            return false;
        }

        /// <summary>
        /// Check if the GS1 identifier has any application identifiers that are allowed to appear only once
        /// </summary>
        /// <param name="gs1Identifier"></param>
        /// <returns></returns>
        private static bool CountOccurrencesAppId(string gs1Identifier)
        {
            foreach (string appId in listAllowedOnce)
            {
                if (gs1Identifier.Contains(appId))
                {
                    int count = 0;
                    int minIndex = gs1Identifier.IndexOf(appId, StringComparison.OrdinalIgnoreCase);

                    while (minIndex != -1)
                    {
                        count++;
                        minIndex = gs1Identifier.IndexOf(appId, minIndex + appId.Length, StringComparison.OrdinalIgnoreCase);
                    }

                    if (count > 1)
                    {
                        cErrorMessage = $"{string.Format(CodeLang.ErrorGS1AppIDAllowedOnce_Text, $"{appId}n)")}";
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Load the GS1 application identifier data for validation based on the provided key and value
        /// </summary>
        /// <param name="editor">The editor associated with the identifier data.</param>
        /// <param name="cKey">The GS1 application identifier.</param>
        /// <param name="cValue">The value associated with the application identifier.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> when the
        /// identifier value is valid; otherwise, <see langword="false"/>.</returns>
        private static async Task<bool> LoadGS1AIData(Editor editor, string cKey, string cValue)
        {
            GS1AIData aiData = cKey switch
            {
                "00" => GS1AIData.Ai_00,
                "01" => GS1AIData.Ai_01,
                "02" => GS1AIData.Ai_02,
                "10" => GS1AIData.Ai_10,
                "11" => GS1AIData.Ai_11,
                "12" => GS1AIData.Ai_12,
                "13" => GS1AIData.Ai_13,
                "15" => GS1AIData.Ai_15,
                "16" => GS1AIData.Ai_16,
                "17" => GS1AIData.Ai_17,
                "20" => GS1AIData.Ai_20,
                "21" => GS1AIData.Ai_21,
                "22" => GS1AIData.Ai_22,
                "30" => GS1AIData.Ai_30,
                "37" => GS1AIData.Ai_37,
                "90" => GS1AIData.Ai_90,
                "91" => GS1AIData.Ai_91,
                "92" => GS1AIData.Ai_92,
                "93" => GS1AIData.Ai_93,
                "94" => GS1AIData.Ai_94,
                "95" => GS1AIData.Ai_95,
                "96" => GS1AIData.Ai_96,
                "97" => GS1AIData.Ai_97,
                "98" => GS1AIData.Ai_98,
                "99" => GS1AIData.Ai_99,
                "235" => GS1AIData.Ai_235,
                "240" => GS1AIData.Ai_240,
                "241" => GS1AIData.Ai_241,
                "242" => GS1AIData.Ai_242,
                "243" => GS1AIData.Ai_243,
                "250" => GS1AIData.Ai_250,
                "251" => GS1AIData.Ai_251,
                "253" => GS1AIData.Ai_253,
                "254" => GS1AIData.Ai_254,
                "255" => GS1AIData.Ai_255,
                "400" => GS1AIData.Ai_400,
                "401" => GS1AIData.Ai_401,
                "402" => GS1AIData.Ai_402,
                "403" => GS1AIData.Ai_403,
                "410" => GS1AIData.Ai_410,
                "411" => GS1AIData.Ai_411,
                "412" => GS1AIData.Ai_412,
                "413" => GS1AIData.Ai_413,
                "414" => GS1AIData.Ai_414,
                "415" => GS1AIData.Ai_415,
                "416" => GS1AIData.Ai_416,
                "417" => GS1AIData.Ai_417,
                "420" => GS1AIData.Ai_420,
                "421" => GS1AIData.Ai_421,
                "422" => GS1AIData.Ai_422,
                "423" => GS1AIData.Ai_423,
                "424" => GS1AIData.Ai_424,
                "425" => GS1AIData.Ai_425,
                "426" => GS1AIData.Ai_426,
                "427" => GS1AIData.Ai_427,
                "710" => GS1AIData.Ai_710,
                "711" => GS1AIData.Ai_711,
                "712" => GS1AIData.Ai_712,
                "713" => GS1AIData.Ai_713,
                "714" => GS1AIData.Ai_714,
                "715" => GS1AIData.Ai_715,
                "716" => GS1AIData.Ai_716,
                "717" => GS1AIData.Ai_717,
                "3100" => GS1AIData.Ai_3100,
                "3101" => GS1AIData.Ai_3100,
                "3102" => GS1AIData.Ai_3100,
                "3103" => GS1AIData.Ai_3100,
                "3104" => GS1AIData.Ai_3100,
                "3105" => GS1AIData.Ai_3100,
                "3110" => GS1AIData.Ai_3110,
                "3111" => GS1AIData.Ai_3110,
                "3112" => GS1AIData.Ai_3110,
                "3113" => GS1AIData.Ai_3110,
                "3114" => GS1AIData.Ai_3110,
                "3115" => GS1AIData.Ai_3110,
                "3120" => GS1AIData.Ai_3120,
                "3121" => GS1AIData.Ai_3120,
                "3122" => GS1AIData.Ai_3120,
                "3123" => GS1AIData.Ai_3120,
                "3124" => GS1AIData.Ai_3120,
                "3125" => GS1AIData.Ai_3120,
                "3130" => GS1AIData.Ai_3130,
                "3131" => GS1AIData.Ai_3130,
                "3132" => GS1AIData.Ai_3130,
                "3133" => GS1AIData.Ai_3130,
                "3134" => GS1AIData.Ai_3130,
                "3135" => GS1AIData.Ai_3130,
                "3140" => GS1AIData.Ai_3140,
                "3141" => GS1AIData.Ai_3140,
                "3142" => GS1AIData.Ai_3140,
                "3143" => GS1AIData.Ai_3140,
                "3144" => GS1AIData.Ai_3140,
                "3145" => GS1AIData.Ai_3140,
                "3150" => GS1AIData.Ai_3150,
                "3151" => GS1AIData.Ai_3150,
                "3152" => GS1AIData.Ai_3150,
                "3153" => GS1AIData.Ai_3150,
                "3154" => GS1AIData.Ai_3150,
                "3155" => GS1AIData.Ai_3150,
                "3160" => GS1AIData.Ai_3160,
                "3161" => GS1AIData.Ai_3160,
                "3162" => GS1AIData.Ai_3160,
                "3163" => GS1AIData.Ai_3160,
                "3164" => GS1AIData.Ai_3160,
                "3165" => GS1AIData.Ai_3160,
                "3200" => GS1AIData.Ai_3200,
                "3201" => GS1AIData.Ai_3200,
                "3202" => GS1AIData.Ai_3200,
                "3203" => GS1AIData.Ai_3200,
                "3204" => GS1AIData.Ai_3200,
                "3205" => GS1AIData.Ai_3200,
                "3210" => GS1AIData.Ai_3210,
                "3211" => GS1AIData.Ai_3210,
                "3212" => GS1AIData.Ai_3210,
                "3213" => GS1AIData.Ai_3210,
                "3214" => GS1AIData.Ai_3210,
                "3215" => GS1AIData.Ai_3210,
                "3220" => GS1AIData.Ai_3220,
                "3221" => GS1AIData.Ai_3220,
                "3222" => GS1AIData.Ai_3220,
                "3223" => GS1AIData.Ai_3220,
                "3224" => GS1AIData.Ai_3220,
                "3225" => GS1AIData.Ai_3220,
                "3230" => GS1AIData.Ai_3230,
                "3231" => GS1AIData.Ai_3230,
                "3232" => GS1AIData.Ai_3230,
                "3233" => GS1AIData.Ai_3230,
                "3234" => GS1AIData.Ai_3230,
                "3235" => GS1AIData.Ai_3230,
                "3240" => GS1AIData.Ai_3240,
                "3241" => GS1AIData.Ai_3240,
                "3242" => GS1AIData.Ai_3240,
                "3243" => GS1AIData.Ai_3240,
                "3244" => GS1AIData.Ai_3240,
                "3245" => GS1AIData.Ai_3240,
                "3250" => GS1AIData.Ai_3250,
                "3251" => GS1AIData.Ai_3250,
                "3252" => GS1AIData.Ai_3250,
                "3253" => GS1AIData.Ai_3250,
                "3254" => GS1AIData.Ai_3250,
                "3255" => GS1AIData.Ai_3250,
                "3260" => GS1AIData.Ai_3260,
                "3261" => GS1AIData.Ai_3260,
                "3262" => GS1AIData.Ai_3260,
                "3263" => GS1AIData.Ai_3260,
                "3264" => GS1AIData.Ai_3260,
                "3265" => GS1AIData.Ai_3260,
                "3270" => GS1AIData.Ai_3270,
                "3271" => GS1AIData.Ai_3270,
                "3272" => GS1AIData.Ai_3270,
                "3273" => GS1AIData.Ai_3270,
                "3274" => GS1AIData.Ai_3270,
                "3275" => GS1AIData.Ai_3270,
                "3280" => GS1AIData.Ai_3280,
                "3281" => GS1AIData.Ai_3280,
                "3282" => GS1AIData.Ai_3280,
                "3283" => GS1AIData.Ai_3280,
                "3284" => GS1AIData.Ai_3280,
                "3285" => GS1AIData.Ai_3280,
                "3290" => GS1AIData.Ai_3290,
                "3291" => GS1AIData.Ai_3290,
                "3292" => GS1AIData.Ai_3290,
                "3293" => GS1AIData.Ai_3290,
                "3294" => GS1AIData.Ai_3290,
                "3295" => GS1AIData.Ai_3290,
                "3300" => GS1AIData.Ai_3300,
                "3301" => GS1AIData.Ai_3300,
                "3302" => GS1AIData.Ai_3300,
                "3303" => GS1AIData.Ai_3300,
                "3304" => GS1AIData.Ai_3300,
                "3305" => GS1AIData.Ai_3300,
                "3310" => GS1AIData.Ai_3310,
                "3311" => GS1AIData.Ai_3310,
                "3312" => GS1AIData.Ai_3310,
                "3313" => GS1AIData.Ai_3310,
                "3314" => GS1AIData.Ai_3310,
                "3315" => GS1AIData.Ai_3310,
                "3320" => GS1AIData.Ai_3320,
                "3321" => GS1AIData.Ai_3320,
                "3322" => GS1AIData.Ai_3320,
                "3323" => GS1AIData.Ai_3320,
                "3324" => GS1AIData.Ai_3320,
                "3325" => GS1AIData.Ai_3320,
                "3330" => GS1AIData.Ai_3330,
                "3331" => GS1AIData.Ai_3330,
                "3332" => GS1AIData.Ai_3330,
                "3333" => GS1AIData.Ai_3330,
                "3334" => GS1AIData.Ai_3330,
                "3335" => GS1AIData.Ai_3330,
                "3340" => GS1AIData.Ai_3340,
                "3341" => GS1AIData.Ai_3340,
                "3342" => GS1AIData.Ai_3340,
                "3343" => GS1AIData.Ai_3340,
                "3344" => GS1AIData.Ai_3340,
                "3345" => GS1AIData.Ai_3340,
                "3350" => GS1AIData.Ai_3350,
                "3351" => GS1AIData.Ai_3350,
                "3352" => GS1AIData.Ai_3350,
                "3353" => GS1AIData.Ai_3350,
                "3354" => GS1AIData.Ai_3350,
                "3355" => GS1AIData.Ai_3350,
                "3360" => GS1AIData.Ai_3360,
                "3361" => GS1AIData.Ai_3360,
                "3362" => GS1AIData.Ai_3360,
                "3363" => GS1AIData.Ai_3360,
                "3364" => GS1AIData.Ai_3360,
                "3365" => GS1AIData.Ai_3360,
                "3370" => GS1AIData.Ai_3370,
                "3371" => GS1AIData.Ai_3370,
                "3372" => GS1AIData.Ai_3370,
                "3373" => GS1AIData.Ai_3370,
                "3374" => GS1AIData.Ai_3370,
                "3375" => GS1AIData.Ai_3370,
                "3400" => GS1AIData.Ai_3400,
                "3401" => GS1AIData.Ai_3400,
                "3402" => GS1AIData.Ai_3400,
                "3403" => GS1AIData.Ai_3400,
                "3404" => GS1AIData.Ai_3400,
                "3405" => GS1AIData.Ai_3400,
                "3410" => GS1AIData.Ai_3410,
                "3411" => GS1AIData.Ai_3410,
                "3412" => GS1AIData.Ai_3410,
                "3413" => GS1AIData.Ai_3410,
                "3414" => GS1AIData.Ai_3410,
                "3415" => GS1AIData.Ai_3410,
                "3420" => GS1AIData.Ai_3420,
                "3421" => GS1AIData.Ai_3420,
                "3422" => GS1AIData.Ai_3420,
                "3423" => GS1AIData.Ai_3420,
                "3424" => GS1AIData.Ai_3420,
                "3425" => GS1AIData.Ai_3420,
                "3430" => GS1AIData.Ai_3430,
                "3431" => GS1AIData.Ai_3430,
                "3432" => GS1AIData.Ai_3430,
                "3433" => GS1AIData.Ai_3430,
                "3434" => GS1AIData.Ai_3430,
                "3435" => GS1AIData.Ai_3430,
                "3440" => GS1AIData.Ai_3440,
                "3441" => GS1AIData.Ai_3440,
                "3442" => GS1AIData.Ai_3440,
                "3443" => GS1AIData.Ai_3440,
                "3444" => GS1AIData.Ai_3440,
                "3445" => GS1AIData.Ai_3440,
                "3450" => GS1AIData.Ai_3450,
                "3451" => GS1AIData.Ai_3450,
                "3452" => GS1AIData.Ai_3450,
                "3453" => GS1AIData.Ai_3450,
                "3454" => GS1AIData.Ai_3450,
                "3455" => GS1AIData.Ai_3450,
                "3460" => GS1AIData.Ai_3460,
                "3461" => GS1AIData.Ai_3460,
                "3462" => GS1AIData.Ai_3460,
                "3463" => GS1AIData.Ai_3460,
                "3464" => GS1AIData.Ai_3460,
                "3465" => GS1AIData.Ai_3460,
                "3470" => GS1AIData.Ai_3470,
                "3471" => GS1AIData.Ai_3470,
                "3472" => GS1AIData.Ai_3470,
                "3473" => GS1AIData.Ai_3470,
                "3474" => GS1AIData.Ai_3470,
                "3475" => GS1AIData.Ai_3470,
                "3480" => GS1AIData.Ai_3480,
                "3481" => GS1AIData.Ai_3480,
                "3482" => GS1AIData.Ai_3480,
                "3483" => GS1AIData.Ai_3480,
                "3484" => GS1AIData.Ai_3480,
                "3485" => GS1AIData.Ai_3480,
                "3490" => GS1AIData.Ai_3490,
                "3491" => GS1AIData.Ai_3490,
                "3492" => GS1AIData.Ai_3490,
                "3493" => GS1AIData.Ai_3490,
                "3494" => GS1AIData.Ai_3490,
                "3495" => GS1AIData.Ai_3490,
                "3500" => GS1AIData.Ai_3500,
                "3501" => GS1AIData.Ai_3500,
                "3502" => GS1AIData.Ai_3500,
                "3503" => GS1AIData.Ai_3500,
                "3504" => GS1AIData.Ai_3500,
                "3505" => GS1AIData.Ai_3500,
                "3510" => GS1AIData.Ai_3510,
                "3511" => GS1AIData.Ai_3510,
                "3512" => GS1AIData.Ai_3510,
                "3513" => GS1AIData.Ai_3510,
                "3514" => GS1AIData.Ai_3510,
                "3515" => GS1AIData.Ai_3510,
                "3520" => GS1AIData.Ai_3520,
                "3521" => GS1AIData.Ai_3520,
                "3522" => GS1AIData.Ai_3520,
                "3523" => GS1AIData.Ai_3520,
                "3524" => GS1AIData.Ai_3520,
                "3525" => GS1AIData.Ai_3520,
                "3530" => GS1AIData.Ai_3530,
                "3531" => GS1AIData.Ai_3530,
                "3532" => GS1AIData.Ai_3530,
                "3533" => GS1AIData.Ai_3530,
                "3534" => GS1AIData.Ai_3530,
                "3535" => GS1AIData.Ai_3530,
                "3540" => GS1AIData.Ai_3540,
                "3541" => GS1AIData.Ai_3540,
                "3542" => GS1AIData.Ai_3540,
                "3543" => GS1AIData.Ai_3540,
                "3544" => GS1AIData.Ai_3540,
                "3545" => GS1AIData.Ai_3540,
                "3550" => GS1AIData.Ai_3550,
                "3551" => GS1AIData.Ai_3550,
                "3552" => GS1AIData.Ai_3550,
                "3553" => GS1AIData.Ai_3550,
                "3554" => GS1AIData.Ai_3550,
                "3555" => GS1AIData.Ai_3550,
                "3560" => GS1AIData.Ai_3560,
                "3561" => GS1AIData.Ai_3560,
                "3562" => GS1AIData.Ai_3560,
                "3563" => GS1AIData.Ai_3560,
                "3564" => GS1AIData.Ai_3560,
                "3565" => GS1AIData.Ai_3560,
                "3570" => GS1AIData.Ai_3570,
                "3571" => GS1AIData.Ai_3570,
                "3572" => GS1AIData.Ai_3570,
                "3573" => GS1AIData.Ai_3570,
                "3574" => GS1AIData.Ai_3570,
                "3575" => GS1AIData.Ai_3570,
                "3600" => GS1AIData.Ai_3600,
                "3601" => GS1AIData.Ai_3600,
                "3602" => GS1AIData.Ai_3600,
                "3603" => GS1AIData.Ai_3600,
                "3604" => GS1AIData.Ai_3600,
                "3605" => GS1AIData.Ai_3600,
                "3610" => GS1AIData.Ai_3610,
                "3611" => GS1AIData.Ai_3610,
                "3612" => GS1AIData.Ai_3610,
                "3613" => GS1AIData.Ai_3610,
                "3614" => GS1AIData.Ai_3610,
                "3615" => GS1AIData.Ai_3610,
                "3620" => GS1AIData.Ai_3620,
                "3621" => GS1AIData.Ai_3620,
                "3622" => GS1AIData.Ai_3620,
                "3623" => GS1AIData.Ai_3620,
                "3624" => GS1AIData.Ai_3620,
                "3625" => GS1AIData.Ai_3620,
                "3630" => GS1AIData.Ai_3630,
                "3631" => GS1AIData.Ai_3630,
                "3632" => GS1AIData.Ai_3630,
                "3633" => GS1AIData.Ai_3630,
                "3634" => GS1AIData.Ai_3630,
                "3635" => GS1AIData.Ai_3630,
                "3640" => GS1AIData.Ai_3640,
                "3641" => GS1AIData.Ai_3640,
                "3642" => GS1AIData.Ai_3640,
                "3643" => GS1AIData.Ai_3640,
                "3644" => GS1AIData.Ai_3640,
                "3645" => GS1AIData.Ai_3640,
                "3650" => GS1AIData.Ai_3650,
                "3651" => GS1AIData.Ai_3650,
                "3652" => GS1AIData.Ai_3650,
                "3653" => GS1AIData.Ai_3650,
                "3654" => GS1AIData.Ai_3650,
                "3655" => GS1AIData.Ai_3650,
                "3660" => GS1AIData.Ai_3660,
                "3661" => GS1AIData.Ai_3660,
                "3662" => GS1AIData.Ai_3660,
                "3663" => GS1AIData.Ai_3660,
                "3664" => GS1AIData.Ai_3660,
                "3665" => GS1AIData.Ai_3660,
                "3670" => GS1AIData.Ai_3670,
                "3671" => GS1AIData.Ai_3670,
                "3672" => GS1AIData.Ai_3670,
                "3673" => GS1AIData.Ai_3670,
                "3674" => GS1AIData.Ai_3670,
                "3675" => GS1AIData.Ai_3670,
                "3680" => GS1AIData.Ai_3680,
                "3681" => GS1AIData.Ai_3680,
                "3682" => GS1AIData.Ai_3680,
                "3683" => GS1AIData.Ai_3680,
                "3684" => GS1AIData.Ai_3680,
                "3685" => GS1AIData.Ai_3680,
                "3690" => GS1AIData.Ai_3690,
                "3691" => GS1AIData.Ai_3690,
                "3692" => GS1AIData.Ai_3690,
                "3693" => GS1AIData.Ai_3690,
                "3694" => GS1AIData.Ai_3690,
                "3695" => GS1AIData.Ai_3690,
                "3900" => GS1AIData.Ai_3900,
                "3901" => GS1AIData.Ai_3900,
                "3902" => GS1AIData.Ai_3900,
                "3903" => GS1AIData.Ai_3900,
                "3904" => GS1AIData.Ai_3900,
                "3905" => GS1AIData.Ai_3900,
                "3906" => GS1AIData.Ai_3900,
                "3907" => GS1AIData.Ai_3900,
                "3908" => GS1AIData.Ai_3900,
                "3909" => GS1AIData.Ai_3900,
                "3910" => GS1AIData.Ai_3910,
                "3911" => GS1AIData.Ai_3910,
                "3912" => GS1AIData.Ai_3910,
                "3913" => GS1AIData.Ai_3910,
                "3914" => GS1AIData.Ai_3910,
                "3915" => GS1AIData.Ai_3910,
                "3916" => GS1AIData.Ai_3910,
                "3917" => GS1AIData.Ai_3910,
                "3918" => GS1AIData.Ai_3910,
                "3919" => GS1AIData.Ai_3910,
                "3920" => GS1AIData.Ai_3920,
                "3921" => GS1AIData.Ai_3920,
                "3922" => GS1AIData.Ai_3920,
                "3923" => GS1AIData.Ai_3920,
                "3924" => GS1AIData.Ai_3920,
                "3925" => GS1AIData.Ai_3920,
                "3926" => GS1AIData.Ai_3920,
                "3927" => GS1AIData.Ai_3920,
                "3928" => GS1AIData.Ai_3920,
                "3929" => GS1AIData.Ai_3920,
                "3930" => GS1AIData.Ai_3930,
                "3931" => GS1AIData.Ai_3930,
                "3932" => GS1AIData.Ai_3930,
                "3933" => GS1AIData.Ai_3930,
                "3934" => GS1AIData.Ai_3930,
                "3935" => GS1AIData.Ai_3930,
                "3936" => GS1AIData.Ai_3930,
                "3937" => GS1AIData.Ai_3930,
                "3938" => GS1AIData.Ai_3930,
                "3939" => GS1AIData.Ai_3930,
                "3940" => GS1AIData.Ai_3940,
                "3941" => GS1AIData.Ai_3940,
                "3942" => GS1AIData.Ai_3940,
                "3943" => GS1AIData.Ai_3940,
                "3950" => GS1AIData.Ai_3950,
                "3951" => GS1AIData.Ai_3950,
                "3952" => GS1AIData.Ai_3950,
                "3953" => GS1AIData.Ai_3950,
                "3954" => GS1AIData.Ai_3950,
                "3955" => GS1AIData.Ai_3950,
                "4300" => GS1AIData.Ai_4300,
                "4301" => GS1AIData.Ai_4301,
                "4302" => GS1AIData.Ai_4302,
                "4303" => GS1AIData.Ai_4303,
                "4304" => GS1AIData.Ai_4304,
                "4305" => GS1AIData.Ai_4305,
                "4306" => GS1AIData.Ai_4306,
                "4307" => GS1AIData.Ai_4307,
                "4308" => GS1AIData.Ai_4308,
                "4309" => GS1AIData.Ai_4309,
                "4310" => GS1AIData.Ai_4310,
                "4311" => GS1AIData.Ai_4311,
                "4312" => GS1AIData.Ai_4312,
                "4313" => GS1AIData.Ai_4313,
                "4314" => GS1AIData.Ai_4314,
                "4315" => GS1AIData.Ai_4315,
                "4316" => GS1AIData.Ai_4316,
                "4317" => GS1AIData.Ai_4317,
                "4318" => GS1AIData.Ai_4318,
                "4319" => GS1AIData.Ai_4319,
                "4320" => GS1AIData.Ai_4320,
                "4321" => GS1AIData.Ai_4321,
                "4322" => GS1AIData.Ai_4322,
                "4323" => GS1AIData.Ai_4323,
                "4324" => GS1AIData.Ai_4324,
                "4325" => GS1AIData.Ai_4325,
                "4326" => GS1AIData.Ai_4326,
                "4330" => GS1AIData.Ai_4330,
                "4331" => GS1AIData.Ai_4331,
                "4332" => GS1AIData.Ai_4332,
                "4333" => GS1AIData.Ai_4333,
                "7001" => GS1AIData.Ai_7001,
                "7002" => GS1AIData.Ai_7002,
                "7003" => GS1AIData.Ai_7003,
                "7004" => GS1AIData.Ai_7004,
                "7005" => GS1AIData.Ai_7005,
                "7006" => GS1AIData.Ai_7006,
                "7007" => GS1AIData.Ai_7007,
                "7008" => GS1AIData.Ai_7008,
                "7009" => GS1AIData.Ai_7009,
                "7010" => GS1AIData.Ai_7010,
                "7011" => GS1AIData.Ai_7011,
                "7020" => GS1AIData.Ai_7020,
                "7021" => GS1AIData.Ai_7021,
                "7022" => GS1AIData.Ai_7022,
                "7023" => GS1AIData.Ai_7023,
                "7030" => GS1AIData.Ai_7030,
                "7031" => GS1AIData.Ai_7031,
                "7032" => GS1AIData.Ai_7032,
                "7033" => GS1AIData.Ai_7033,
                "7034" => GS1AIData.Ai_7034,
                "7035" => GS1AIData.Ai_7035,
                "7036" => GS1AIData.Ai_7036,
                "7037" => GS1AIData.Ai_7037,
                "7038" => GS1AIData.Ai_7038,
                "7039" => GS1AIData.Ai_7039,
                "7040" => GS1AIData.Ai_7040,
                "7041" => GS1AIData.Ai_7041,
                "7230" => GS1AIData.Ai_7230,
                "7231" => GS1AIData.Ai_7231,
                "7232" => GS1AIData.Ai_7232,
                "7233" => GS1AIData.Ai_7233,
                "7234" => GS1AIData.Ai_7234,
                "7235" => GS1AIData.Ai_7235,
                "7236" => GS1AIData.Ai_7236,
                "7237" => GS1AIData.Ai_7237,
                "7238" => GS1AIData.Ai_7238,
                "7239" => GS1AIData.Ai_7239,
                "7240" => GS1AIData.Ai_7240,
                "7241" => GS1AIData.Ai_7241,
                "7242" => GS1AIData.Ai_7242,
                "7250" => GS1AIData.Ai_7250,
                "7251" => GS1AIData.Ai_7251,
                "7252" => GS1AIData.Ai_7252,
                "7253" => GS1AIData.Ai_7253,
                "7254" => GS1AIData.Ai_7254,
                "7255" => GS1AIData.Ai_7255,
                "7256" => GS1AIData.Ai_7256,
                "7257" => GS1AIData.Ai_7257,
                "7258" => GS1AIData.Ai_7258,
                "7259" => GS1AIData.Ai_7259,
                "8001" => GS1AIData.Ai_8001,
                "8002" => GS1AIData.Ai_8002,
                "8003" => GS1AIData.Ai_8003,
                "8004" => GS1AIData.Ai_8004,
                "8005" => GS1AIData.Ai_8005,
                "8006" => GS1AIData.Ai_8006,
                "8007" => GS1AIData.Ai_8007,
                "8008" => GS1AIData.Ai_8008,
                "8009" => GS1AIData.Ai_8009,
                "8010" => GS1AIData.Ai_8010,
                "8011" => GS1AIData.Ai_8011,
                "8012" => GS1AIData.Ai_8012,
                "8013" => GS1AIData.Ai_8013,
                "8017" => GS1AIData.Ai_8017,
                "8018" => GS1AIData.Ai_8018,
                "8019" => GS1AIData.Ai_8019,
                "8020" => GS1AIData.Ai_8020,
                "8026" => GS1AIData.Ai_8026,
                "8030" => GS1AIData.Ai_8030,
                "8040" => GS1AIData.Ai_8040,
                "8041" => GS1AIData.Ai_8041,
                "8042" => GS1AIData.Ai_8042,
                "8043" => GS1AIData.Ai_8043,
                "8110" => GS1AIData.Ai_8110,
                "8111" => GS1AIData.Ai_8111,
                "8112" => GS1AIData.Ai_8112,
                _ => GS1AIData.Ai_01
            };

            // Validate the GS1 identifier value for the specified application identifier
            return await IsValidGS1IdentifierPart2Async4(aiData, editor, cKey, cValue);
        }

        /// <summary>
        /// Determines whether a GS1 identifier value is valid for the specified application identifier
        /// </summary>
        /// <param name="data"></param>
        /// <param name="editor"></param>
        /// <param name="cKey"></param>
        /// <param name="cValue"></param>
        /// <returns></returns>
        private static async Task<bool> IsValidGS1IdentifierPart2Async4(GS1AIData data, Editor editor, string cKey, string cValue)
        {
            // Variables
            string gs1Identifier = editor.Text;
            cErrorMessage = string.Empty;
            //int nValueLength = 0;
            //int nValueLengthMax = 0;

            // Check if the key in the GS1 identifier exists in the array of valid keys
            if (!IsKnownGs1AppID(cKey))
            {
                cErrorMessage = CodeLang.ErrorGS1AppIDInvalid_Text;
                return false;
            }

            // Validate the check digit or characters if applicable
            if (data.CheckDigit && cKey == "8013")
            {
                // Take te value with the check characters (the last two characters) and calculate the check characters using the MOD 1021 prime-weighted algorithm method
                if (cValue.Length > 2)
                {
                    string checkChars = ClassPayloadValidation.CalculateCheckCharactersModulo1021(cValue);
                    if (checkChars != cValue[^2..] || string.IsNullOrEmpty(checkChars))
                    {
                        return false;
                    }
                }
            }
            
            else if (data.CheckDigit)
            {
                string checkValue;
                
                if (cKey is "253" or "255")
                {
                    cValue = FillWithLeadingZeros(editor, ref gs1Identifier, cKey, cValue, 13);
                    checkValue = cValue[..13];
                }
                else if (cKey is "8003")
                {
                    /* Why the confusion about "13 or 14 digits" for AI 8003?
                    The core asset identity (Company Prefix + Asset Type + Check Digit) technically totals 13 digits of unique payload data.
                    However, GS1 standard data structures always require a mandatory leading filler zero in the leftmost position when
                    encoding AI 8003. This zero pads the field to an absolute total of 14 digits, making it structurally consistent
                    for processing systems and barcode symbologies.
                    ABNF syntax for GRAI [AI (8003)] corrected to align with GS1 General Specifications,
                    use of "0" as pad character, not as part of GRAI value */
                    
                    cValue = FillWithLeadingZeros(editor, ref gs1Identifier, cKey, cValue, 14);
                    checkValue = cValue.Substring(1, 13);
                }
                else if (cKey is "8006" or "8026")
                {
                    cValue = FillWithLeadingZeros(editor, ref gs1Identifier, cKey, cValue, 14);
                    checkValue = cValue[..14];
                }
                else
                {
                    int ValueLength = int.Parse(data.Format[1..]);
                    checkValue = FillWithLeadingZeros(editor, ref gs1Identifier, cKey, cValue, ValueLength);
                }

                if (!ClassPayloadValidation.ValidateValueCheckDigitModulo10(checkValue, checkValue.Length))
                {
                    return false;
                }
            }

            // Validate the value against the regex pattern defined in the GS1AIData for the specific Application Identifier (AI)
            if (!Regex.IsMatch(cValue, data.Pattern))
            {
                cErrorMessage = CodeLang.ErrorGS1ValueContainsCharacterInvalid_Text;
                return false;
            }

            // 1 * 34 XCHAR - IBAN (International Bank Account Number) - (415)0000000000123(8020)ABC(8007)DE75512108001245126199 is valid - DE75512108001245126195 is invalid
            // https://ref.gs1.org/standards/genspecs/ - If element string then mandatory associated element string 8020 and 415 
            if (cKey is "8007")
            {
                if (cValue.Length is < 1 or > 34 || !ValueIsInCharacterSubset(cValue, _IBAN_CharacterSet))
                {
                    cErrorMessage = $"{CodeLang.ErrorIbanInvalid_Text}";
                    return false;
                }

                if (!ClassPayloadValidation.IsValidIban(null!, cValue))
                {
                    cErrorMessage = $"{CodeLang.ErrorIbanInvalid_Text}";
                    return false;
                }
            }

            // Check the GS1 identifier for Invalid pairings and Mandatory associations

            // Check if the GS1 application ID has an invalid application ID in the GS1 identifier
            if (!HasInvalidApplicationIdentifier(data.ListInvalidAppId, gs1Identifier, cKey))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier AND
            if (!HasMandatoryApplicationIdentifierAND(data.ListMandatoryAppIdAND, gs1Identifier))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier OR
            if (!HasMandatoryApplicationIdentifierOR(data.ListMandatoryAppIdOR, gs1Identifier))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier XOR
            if (!HasMandatoryApplicationIdentifierXOR(data.ListMandatoryAppIdXOR, gs1Identifier))
            {
                return false;
            }

            // Check if the GS1 identifier has any application identifiers that are allowed to appear only once
            if (!CountOccurrencesAppId(gs1Identifier))
            {
                return false;
            }

            return true;
        }
    }
}

/*
Note that the following data attributes are intentionally omitted: 
- Extended Packaging URL [ AI (8200) ] is not expected to be used within a GS1 Digital Link URI, 
as it is an alternate approach to enable extended packaging applications pre-dating the 
development of the GS1 Digital Link Standard: URI Syntax.  
- Identification of a Made-to-order (MtO) trade item (GTIN) [AI (03)] and Highly Individualised 
Device Registration Identifier (HIDRI) [AI (8014)] are defined for the Master Unique Device 
Identifier - Device Identifier (M-UDI-DI) restricted application, and as such are not permitted for 
use in a GS1 Digital Link URI syntax.

Examples of valid and invalid GS1 identifiers:
00:     (00)195201234567891232(02)09520123456788(37)25(10)ABC123 is valid - (02)09520123456789 is invalid
01:     (01)09520123456788 is valid - (01)09520123456789 is invalid
02:     (00)195201234567891232(02)09520123456788(37)25(10)ABC123 is valid - (02)09520123456789 is invalid
255:    (255)0952012345672 is valid - (255)0952012345679 is invalid
402:    (402)9520123456788 is valid - (402)09520123456789000 is invalid
414:    (414)9520123456788 is valid - (414)9520123456780 is invalid
8003:   (8003)95201234567881122 is valid - (8003)95201234567891122 is invalid
8006:   (8006)095201234567881122 is valid - (8006)095201234567891122 is invalid
8007:   (415)0000000000123(8020)ABC(8007)DE75512108001245126199 is valid - (415)0000000000123(8020)ABC(8007)DE75512108001245126195 is invalid
8018:   (8018)195201234567891232 is valid - (8018)195201234567891230 is invalid

Manual: https://ref.gs1.org/standards/digital-link/uri-syntax/1.7.0/GS1-Digital-Link-Standard-URI-Syntax-i1-7-r-2026-08-06.pdf

https://ref.gs1.org/
https://ref.gs1.org/ai/
https://ref.gs1.org/standards/digital-link/uri-syntax/
https://github.com/gs1/DigitalLinkDocs
https://gs1-2027.com/tools-and-libraries-for-working-with-gs1-digital-link/
https://www.gs1digital.link/digital-link-verification-tool/
https://github.com/gs1/gs1-syntax-dictionary
*/