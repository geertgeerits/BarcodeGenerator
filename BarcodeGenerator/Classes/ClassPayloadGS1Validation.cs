using System.Resources;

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

        // Error message for GS1 identifier validation
        internal static string cErrorMessage = string.Empty;

        // App IDs that are allowed to appear only once in the GS1 identifier
        private static readonly List<string> listAllowedOnce = [ "(310", "(320", "(356", "(357", "(311", "(321", "(322", "(323",
            "(312", "(324", "(325", "(326", "(313", "(327", "(328", "(329", "(314", "(350", "(351", "(352", "(315", "(316", "(360",
            "(361", "(364", "(365", "(366", "(337", "(330", "(340", "(331", "(341", "(342", "(343", "(332", "(344", "(345", "(346",
            "(333", "(347", "(348", "(349", "(334", "(353", "(354", "(355", "(335", "(336", "(362", "(363", "(367", "(368", "(369" ];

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
                bIsValid &= await IsValidGS1IdentifierPart2Async(editor, kvp.Key, kvp.Value);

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

            if (gs1DigitalLink == "")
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
            string cShowShortAppIds = string.Empty;
            cErrorMessage = string.Empty;
            int nValueLength = 0;
            int nValueLengthMax = 0;

            // Lists to store missing and not allowed application IDs
            List<string> listMissingAppIdAND = [];
            List<string> listMissingAppIdOR = [];
            List<string> listMissingAppIdXOR = [];
            List<string> listInvalidAppId = [];

            // Check if the key in the GS1 identifier exists in the array of valid keys
            if (!IsKnownGs1AppID(cKey))
            {
                cErrorMessage = CodeLang.ErrorGS1AppIDInvalid_Text;
                return false;
            }

            // Numeric identification formats with check digit modulo 10 (18 AIs)
            /* Examples of valid and invalid GS1 identifiers:
            00:     (00)195201234567891232(02)09520123456788(37)25(10)ABC123 is valid - (02)09520123456789 is invalid
            01:     (01)09520123456788 is valid - (01)09520123456789 is invalid
            02:     (00)195201234567891232(02)09520123456788(37)25(10)ABC123 is valid - (02)09520123456789 is invalid
            255:    (255)0952012345678 is valid - (255)0952012345679 is invalid
            402:    (402)9520123456788 is valid - (402)09520123456789000 is invalid
            414:    (414)9520123456788 is valid - (414)9520123456780 is invalid
            8003:   (8003)9520123456788 is valid - (8003)9520123456789 is invalid
            8006:   (8006)095201234567881122 is valid - (8006)095201234567891122 is invalid
            8007:   (415)0000000000123(8020)ABC(8007)DE75512108001245126199 is valid - (415)0000000000123(8020)ABC(8007)DE75512108001245126195 is invalid
            8018:   (8018)195201234567891232 is valid - (8018)195201234567891230 is invalid
            */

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
                        listMissingAppIdAND.Add("(8020)");
                        break;
                    case "416":                 // prodServLoc-code 416 - GLN of product / service location = 13DIGIT ; exactly 13 digits
                    case "417":                 // partyGln-code 417 - Party GLN = 13DIGIT ; exactly 13 digits
                        nValueLength = 13;
                        break;
                    case "253":                 // gdti-code 253 - Global Document Type Identifier (GDTI) = 13DIGIT [1*17XCHAR] ; 13 digits then optional 1 - 17 characters ; from the 82-character subset
                        nValueLength = 13;
                        nValueLengthMax = 30;
                        break;
                    case "8003":                // grai-code 8003 - Global Returnable Asset Identifier (GRAI) = 13DIGIT [1*16XCHAR] ; 13 digits then optional 1 - 16 characters ; from the 82-character subset
                        nValueLength = 13;
                        nValueLengthMax = 29;
                        break;
                    case "255":                 // gcn-code 255 - Global Coupon Number (GCN) = 13DIGIT [1*12DIGIT] ; 13 digits then optional 1 - 12 digits
                        nValueLength = 13;
                        nValueLengthMax = 25;
                        break;
                    case "01":                  // gtin-code 01 - Global Trade Item Number (GTIN) = 14DIGIT ; GTIN-8, GTIN-12 and GTIN-13 SHALL be expressed as 14 digits, with leading zeroes serving as filler digits
                        nValueLength = 14;
                        listInvalidAppId.AddRange(new[] { "(02)", "(37)", "(255)" });
                        if (cValue.StartsWith('0'))
                        {
                            listMissingAppIdOR.AddRange(new[] { "(30)", "(3nnn)" });
                            cShowShortAppIds = "(30) (3nnn)";
                        }
                        else if (cValue.StartsWith('9'))
                        {
                            listMissingAppIdOR.AddRange(new[] { "(30)", "(3nnn)", "(8001)", "(242)" });
                            cShowShortAppIds = "(30) (3nnn) (8001) (242)";
                        }
                        break;
                    case "02":                  // content 02 = 14DIGIT
                        nValueLength = 14;
                        listMissingAppIdAND.AddRange(new[] { "(00)", "(37)" });
                        if (cValue.StartsWith('9'))
                        {
                            listMissingAppIdOR.AddRange(new[] { "(30)", "(3nnn)", "(8001)" });
                            cShowShortAppIds = "(30) (3nnn) (8001)";
                        }
                        break;
                    case "8006":                // itip-code 8006 - International Ticketing Information Protocol (ITIP) = 14DIGIT 2DIGIT 2DIGIT ; 14 digits then 2 digits then 2 digits
                        nValueLength = 14;
                        nValueLengthMax = 18;
                        listInvalidAppId.AddRange(new[] { "(01)", "(37)" });
                        break;
                    case "402":                 // gsin-code 402 - Global Shipment Identification Number (GSIN) = 17DIGIT ; exactly 17 digits
                        nValueLength = 17;
                        break;
                    case "00":                  // sscc-code 00 - Serial Shipping Container Code (SSCC) = 18DIGIT ; exactly 18 digits 
                    case "8017":                // gsrnp-code 8017 -  GSRN of the Provider = 18DIGIT ; exactly 18 digits
                        nValueLength = 18;
                        break;
                    case "8018":                // gsrn-code 8018 - GSRN of the Recipient = 18DIGIT ; exactly 18 digits
                        nValueLength = 18;
                        listInvalidAppId.Add("(8017)");
                        break;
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

                if (cKey == "8003")
                {
                    /* Why the confusion about "13 or 14 digits" for AI 8003?
                    The core asset identity (Company Prefix +Asset Type + Check Digit) technically totals 13 digits of unique payload data.
                    However, GS1 standard data structures always require a mandatory leading filler zero in the leftmost position when
                    encoding AI 8003. This zero pads the field to an absolute total of 14 digits, making it structurally consistent
                    for processing systems and barcode symbologies.
                    ABNF syntax for GRAI [AI (8003)] corrected to align with GS1 General Specifications,
                    use of "0" as pad character, not as part of GRAI value */

                    int valueStart = GetValueStart(gs1Identifier, cKey, cValue);
                    int originalLength = cValue.Length;
                    cValue = $"0{cValue}";
                    gs1Identifier = gs1Identifier.Remove(valueStart, originalLength).Insert(valueStart, cValue);
                    editor.Text = gs1Identifier;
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
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "427":                 // originSubdivision-code 427 - Country Subdivision Code = 1*3XCHAR ; 1-3 characters
                        nValueLength = 1;
                        nValueLengthMax = 3;
                        listMissingAppIdAND.Add("(422)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "7008":                // aquaticSpecies-code 7008 - Aquatic Species = 1*3XCHAR ; 1-3 characters
                        nValueLength = 1;
                        nValueLengthMax = 3;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "7041":                // ufrgtUnitType-code 7041 - Unit of Freight Type = 1*4XCHAR ; 1-4 characters
                        nValueLength = 1;
                        nValueLengthMax = 4;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "7009":                // fishingGearType-code 7009 - Fishing Gear Type = 1*10XCHAR ; 1-10 characters
                        nValueLength = 1;
                        nValueLengthMax = 10;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "7255":                // suffix-code 7255 - Suffix = 1*10XCHAR ; 1-10 characters
                        nValueLength = 1;
                        nValueLengthMax = 10;
                        listMissingAppIdXOR.AddRange(new[] { "(8017)", "(8018)" });
                        break;
                    case "7005":                // catchArea-code 7005 - Catch Area = 1*12XCHAR ; 1-12 characters
                        nValueLength = 1;
                        nValueLengthMax = 12;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "10":                  // lot-code 10 - Batch/Lot identifier = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                    case "22":                  // cpv-code 22 - Consumer Product Variant (CPV) = 1*20XCHAR ; 1-20 characters
                    case "243":                 // pcn-code 243 - Product Component / Part Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdAND.Add("(01)");
                        break;
                    case "254":                 // glnx-code 254 - GLN extension = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdAND.Add("(414)");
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
                        listMissingAppIdAND.Add("(01)");
                        break;
                    case "4318":                // rtnToPost-code 4318 - Return-to postal code = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "7020":                // refurbLot-code 7020 - Refurbished Lot Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdAND.Add("(416)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "7021":                // funcStat-code 7021 - Functional Status = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "7022":                // revStat-code 7022 - Revision Status = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdAND.Add("(7021)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "7240":                // protocol-code 7240 - Protocol Identifier = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "8002":                // cmtNo-code 8002 - Component / Part Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        break;
                    case "8012":                // version-code 8012 - Version / Model Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "21":                  // ser-code 21 - GTIN Serial Number = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listInvalidAppId.Add("(235)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "420":                 // shipToPost-code 420 - Ship-to postal code = 1*20XCHAR ; 1-20 characters
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        listInvalidAppId.Add("(421)");
                        break;
                    case "7242":                // vcn-code 7242 - Version Control Number = 1*25XCHAR ; 1-25 characters
                        nValueLength = 1;
                        nValueLengthMax = 25;
                        listMissingAppIdXOR.AddRange(new[] { "(8017)", "(8018)" });
                        break;
                    case "8020":                // refno-code 8020 - Payment Reference Number = 1*25XCHAR ; 1-25 characters
                        nValueLength = 1;
                        nValueLengthMax = 25;
                        listMissingAppIdAND.Add("(415)");
                        break;
                    case "235":                 // tpx-code 235 - third-party controlled serialised extension to GTIN = 1*28XCHAR ; 1-28 characters
                        nValueLength = 1;
                        nValueLengthMax = 28;
                        listMissingAppIdAND.Add("(01)");
                        break;
                    case "90":                  // mutual-code 90 - Mutually Defined = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        break;
                    case "240":                 // additionalId-code 240 - Additional Product Identification = 1*30XCHAR ; 1-30 characters
                    case "241":                 // custPartNo-code 241 - Customer Part Number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                    case "250":                 // secondarySerial Number-code 250 - Secondary Serial Number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMissingAppIdAND.Add("(21)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "251":                 // refToSourceParameter-code 251 - Reference to Source Parameter = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                        break;
                    case "400":                 // orderNumber-code 400 - Purchase Order Number = 1*30XCHAR ; 1-30 characters
                    case "401":                 // ginc-code 401 - Global Identification Number for Consignment (GINC) = 1*30XCHAR ; 1 - 30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        break;
                    case "403":                 // route-code 403 - Route Code = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "4308":                // shipToPhone-code 4308 - Ship-to phone number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "4319":                // rtnToPhone-code 4319 - Return-to phone number = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "7002":                // meatCut-code 7002 - Meat Cut Code = 1*30XCHAR ; 1-30 characters
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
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
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "4310":                // rtnToComp-code 4310 - Return-to company name = 1*35XCHAR ; 1-35 characters
                    case "4311":                // rtnToName-code 4311 - Return-to name = 1*35XCHAR ; 1-35 characters
                    case "4320":                // srvDescription-code 4320 - Service Description = 1*35XCHAR ; 1-35 characters
                        nValueLength = 1;
                        nValueLengthMax = 35;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "7253":                // familyName-code 7253 - Family Name = 1*40XCHAR ; 1-40 characters
                    case "7254":                // givenName-code 7254 - Given Name = 1*40XCHAR ; 1-40 characters
                        nValueLength = 1;
                        nValueLengthMax = 40;
                        listMissingAppIdXOR.AddRange(new[] { "(8017)", "(8018)" });
                        break;
                    case "7259":                // baby-code 7259 - Baby Name = 1*40XCHAR ; 1-40 characters
                        nValueLength = 1;
                        nValueLengthMax = 40;
                        listInvalidAppId.AddRange(new[] { "(7253)", "(7254)", "(7255)", "(7256)" });
                        listMissingAppIdAND.Add("(8018)");
                        break;
                    case "8009":                // gsln-code 8009 - Global Shipment Location Number (GSLN) = 1*50XCHAR ; 1-50 characters
                        nValueLength = 1;
                        nValueLengthMax = 50;
                        listMissingAppIdOR.AddRange(new[] { "(01)", "(00)" });
                        break;
                    case "4302":                // shipToAdd1-code 4302 - Ship-to address line 1 = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "4303":                // shipToAdd2-code 4303 - Ship-to address line 2 = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMissingAppIdAND.AddRange(new[] { "(4302)", "(00)" });
                        break;
                    case "4304":                // shipToSub-code 4304 - Ship-to sub-division = 1*70XCHAR ; 1-70 characters
                    case "4305":                // shipToLocality-code 4305 - Ship-to locality = 1*70XCHAR ; 1-70 characters
                    case "4306":                // shipToReg-code 4306 - Ship-to region = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "4312":                // rtnToAdd1-code 4312 - Return-to address line 1 = 1*70XCHAR ; 1-70 characters
                    case "4313":                // rtnToAdd2-code 4313 - Return-to address line 2 = 1*70XCHAR ; 1-70 characters
                    case "4314":                // rtnToSub-code 4314 - Return-to sub-division = 1*70XCHAR ; 1-70 characters
                    case "4315":                // rtnToLoc-code 4315 - Return-to locality = 1*70XCHAR ; 1-70 characters
                    case "4316":                // rtnToReg-code 4316 - Return-to region = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "7257":                // personAddr-code 7257 - Person Address = 1*70XCHAR ; 1-70 characters
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        listMissingAppIdAND.Add("(8018)");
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
                        listInvalidAppId.AddRange(new[] { "(7253)", "(7254)", "(7255)", "(7259)" });
                        listMissingAppIdXOR.AddRange(new[] { "(8017)", "(8018)" });
                        break;
                    case "4307":                // shipToEmail-code 4307 - Ship-to email address = 
                        nValueLength = 2;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "4317":                // rtnToEmail-code 4317 - Return-to email address =
                        nValueLength = 3;
                        nValueLengthMax = 30;
                        break;
                    case "7230" or "7231" or "7232" or "7233" or "7234" or "7235" or "7236" or "7237" or "7238" or "7239":  // certificationRefCode = 2XCHAR 1*28XCHAR
                        nValueLength = 3;
                        nValueLengthMax = 30;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(8004)" });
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
                        listMissingAppIdAND.Add("(8018)");
                        break;
                    case "7004":                // activePotency = 1-4 DIGIT 
                        nValueLength = 1;
                        nValueLengthMax = 4;
                        listMissingAppIdAND.AddRange(new[] { "(01)", "(10)" });
                        break;
                    case "242":                 // mtoVariant = 1-6 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 6;
                        //if (gs1Identifier.Contains("(01)9"))
                        //{
                        //    listMissingAppIdAND.Add("(01)");
                        //}
                        //else if (gs1Identifier.Contains("(02)9"))
                        //{
                        //    listMissingAppIdAND.Add("(02)");
                        //}
                        //else if (gs1Identifier.Contains("(8006)9"))
                        //{
                        //    listMissingAppIdAND.Add("(8006)");
                        //}
                        //else if (gs1Identifier.Contains("(8026)9"))
                        //{
                        //    listMissingAppIdAND.Add("(8026)");
                        //}
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                    case "30":                  // varCount = 1-8 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 8;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "37":                  // count = 1-8 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 8;
                        listMissingAppIdAND.Add("(00)");
                        listMissingAppIdXOR.AddRange(new[] { "(02)", "(8026)" });
                        break;
                    case "8019":                // srin code = 1-10 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 10;
                        listMissingAppIdOR.AddRange(new[] { "(8017)", "(8018)" });
                        break;
                    case "8011":                // cpsn code = 1-12 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 12;
                        listMissingAppIdAND.Add("(8010)");
                        break;
                    case "3900" or "3901" or "3902" or "3903" or "3904" or "3905" or "3906" or "3907" or "3908" or "3909":  // amount = 1-15 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 15;
                        // Amount payable – single monetary area
                        listInvalidAppId.AddRange(new[] { "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)",
                            "(3917)", "(3918)", "(3919)" });
                        cShowShortAppIds = "(391n)";
                        // Coupon value
                        //listInvalidAppId.AddRange(new[] { "(3940)", "(3941)", "(3942)", "(3943)", "(3944)", "(3945)", "(3946)",
                        //    "(3947)", "(3948)", "(3949)", "(8111)" });
                        //cShowShortAppIds = "(394n) (8111)";
                        listMissingAppIdOR.AddRange(new[] { "(8020)", "(415)", "(255)" });
                        break;
                    case "3920" or "3921" or "3922" or "3923" or "3924" or "3925" or "3926" or "3927" or "3928" or "3929":  // priceCode = 1-15 DIGIT
                        nValueLength = 1;
                        nValueLengthMax = 15;
                        listInvalidAppId.AddRange(new[] { "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)",
                            "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(3956)",
                            "(3957)", "(3958)", "(3959)" });
                        cShowShortAppIds = "(393n) (395n)";
                        break;
                    case "20":                  // variant-code = 2 DIGIT
                        nValueLength = 2;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                    case "7241":                // aidcMediaType = 2 DIGIT
                        nValueLength = 2;
                        listMissingAppIdXOR.AddRange(new[] { "(8017)", "(8018)" });
                        break;
                    case "422":                 // origin = 3 DIGIT
                        nValueLength = 3;
                        listInvalidAppId.Add("(426)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                    case "424":                 // countryProcess = 3 DIGIT
                        nValueLength = 3;
                        listInvalidAppId.Add("(426)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "426":                 // countryFullProcess = 3 DIGIT
                        nValueLength = 3;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "3940" or "3941" or "3942" or "3943":  // percentOffCode = 4 DIGIT
                        nValueLength = 4;
                        listInvalidAppId.Add("(8111)");
                        listMissingAppIdAND.Add("(255)");
                        break;
                    case "8111":                // points = 4 DIGIT
                        nValueLength = 4;
                        listMissingAppIdAND.Add("(255)");
                        break;
                    case "7001":                // nsn-code = 13 DIGIT
                        nValueLength = 13;
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                    case "8001":                // dimensions = 14 DIGIT - AI (8001) - Roll products - width, length, core diameter, direction, splices
                        nValueLength = 14;
                        break;
                    case "8040":                // imei = 15 DIGIT
                        nValueLength = 15;
                        listMissingAppIdAND.AddRange(new[] { "(01)", "(21)" });
                        break;
                    case "8041":                // imei2 = 15 DIGIT
                        nValueLength = 15;
                        listMissingAppIdAND.AddRange(new[] { "(01)", "(21)", "(8040)" });
                        break;
                    case "423":                 // scountryInitialProcess = 3 DIGIT 1-12 DIGIT
                    case "425":                 // countryDisassembly = 3 DIGIT 1-12 DIGIT
                        nValueLength = 4;
                        nValueLengthMax = 15;
                        listInvalidAppId.Add("(426)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                        break;
                    case "8026":                // itipContent = 14 DIGIT 2 DIGIT 2  DIGIT
                        nValueLength = 18;
                        listInvalidAppId.AddRange(new[] { "(02)", "(8006)" });
                        listMissingAppIdAND.AddRange(new[] { "(00)", "(37)" });
                        break;
                    case "4309":                // shipToGeo = 20 DIGIT
                        nValueLength = 20;
                        listMissingAppIdAND.Add("(00)");
                        break;
                    case "8042":                // eSim = 32 DIGIT
                        nValueLength = 32;
                        listMissingAppIdAND.AddRange(new[] { "(01)", "(21)", "(8040)" });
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

                listMissingAppIdAND.Add("(00)");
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

                listMissingAppIdAND.AddRange(new[] { "(8020)", "(415)" });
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
                    listMissingAppIdAND.Add("(21)");
                }
                else if (gs1Identifier.Contains("(21)"))
                {
                    listMissingAppIdXOR.AddRange(new[] { "(01)", "(8006)" });
                }
                else
                {
                    listMissingAppIdAND.AddRange(new[] { "(8010)", "(8011)" });
                }
                
                if (!gs1Identifier.Contains("(01)") && !gs1Identifier.Contains("(8006)") && !gs1Identifier.Contains("(21)")
                    && !gs1Identifier.Contains("(8010)") && !gs1Identifier.Contains("(8011)"))
                {
                    listMissingAppIdXOR.AddRange(new[] { "(8003)", "(8004)", "(8017)", "(8018)", "(00)", "(253)", "(255)" });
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

                listMissingAppIdAND.AddRange(new[] { "(8018)", "(7259)" });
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

                listMissingAppIdAND.AddRange(new[] { "(8020)", "(415)" });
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

                listMissingAppIdAND.Add("(00)");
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

                listMissingAppIdAND.AddRange(new[] { "(01)", "(21)", "(8040)" });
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

                listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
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
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                    case "12":
                        listMissingAppIdAND.AddRange(new[] { "(8020)", "(415)" });
                        break;
                    case "17":
                        listMissingAppIdAND.Add("(255)");
                        listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(8006)", "(8026)" });
                        break;
                }

                if (cKey == "4326")
                {
                    listMissingAppIdAND.Add("(00)");
                }
                else if (cKey == "7006")
                {
                    listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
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

                listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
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

                listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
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
                listMissingAppIdAND.Add("(8018)");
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

                listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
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
                    listMissingAppIdAND.Add("(00)");
                }
                else if(cKey is "7003")
                {
                    listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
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

                listMissingAppIdAND.Add("(8018)");
            }

            // Default 6 digits - Except for the following keys, which have specific validation rules and are handled separately above.

            // 6 DIGIT
            else if ((cKey.StartsWith('3') && cKey.Length == 4)
                || cKey is "8005" or "3950" or "3951" or "3952" or "3953" or "3954" or "3955")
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

                // Check if the GS1 application ID has missing or not allowed application ID in the GS1 identifier
                if ((cKey.StartsWith("337") && cKey.Length == 4))
                {
                    listMissingAppIdAND.Add("(01)");
                }

                if (cKey is "3950" or "3951" or "3952" or "3953" or "3954" or "3955")
                {
                    listInvalidAppId.AddRange(new[] { "(8005)", "(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)",
                        "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)",
                        "(3936)", "(3937)", "(3938)", "(3939)" });
                    cShowShortAppIds = "(8005) (392n) (393n)";
                    listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)", "(00)" });
                }
                
                else if (cKey == "8005")
                {
                    listMissingAppIdXOR.AddRange(new[] { "(01)", "(02)" });
                }
            }

            // Check the GS1 identifier for specific validation rules based on the application identifier (AI)

            // Check if the GS1 identifier has a missing application identifier (AI) based on the application identifier (AI)
            if (cKey.StartsWith("392") || cKey.StartsWith("393") || cKey.StartsWith("395"))
            {
                listMissingAppIdAND.Add("(01)");
                listMissingAppIdXOR.AddRange(new[] { "(30)", "(3100)", "(3101)", "(3102)", "(3103)", "(3104)", "(3105)",
                            "(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)", "(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)",
                            "(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)", "(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)",
                            "(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)", "(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)",
                            "(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)", "(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)",
                            "(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)", "(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)",
                            "(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)", "(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)",
                            "(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)", "(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)",
                            "(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)",
                            "(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)", "(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)",
                            "(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)", "(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)",
                            "(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)", "(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)",
                            "(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)", "(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)",
                            "(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)", "(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)",
                            "(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)", "(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)",
                            "(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)", "(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)",
                            "(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)", "(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)",
                            "(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)", "(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)" });
                cShowShortAppIds = "(30) (31nn) (32nn) (35nn) (36nn)";
            }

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

                listMissingAppIdAND.Add("(01)");
            }

            // Check the GS1 identifier for irregularities

            // Check if the GS1 application ID has an invalid application ID in the GS1 identifier
            if (!HasInvalidApplicationIdentifier(listInvalidAppId, gs1Identifier, cShowShortAppIds))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier AND
            if (!HasMissingApplicationIdentifierAND(listMissingAppIdAND, gs1Identifier))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier OR
            if (!HasMissingApplicationIdentifierOR(listMissingAppIdOR, gs1Identifier, cShowShortAppIds))
            {
                return false;
            }

            // Check if the GS1 identifier has a missing application identifier XOR
            if (!HasMissingApplicationIdentifierXOR(listMissingAppIdXOR, gs1Identifier, cShowShortAppIds))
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
        /// <returns></returns>
        private static bool HasInvalidApplicationIdentifier(List<string> listInvalidAppId, string gs1Identifier, string cShowShortAppIds)
        {
            if (listInvalidAppId.Count > 0)
            {
                string cAppId = string.Empty;

                foreach (string invalidAppId in listInvalidAppId)
                {
                    if (gs1Identifier.Contains(invalidAppId))
                    {
                        if (string.IsNullOrEmpty(cAppId))
                        {
                            cAppId = invalidAppId;
                        }
                        else
                        {
                            cAppId = $"{cAppId} {invalidAppId}";
                        }
                    }
                }

                // If there are to many application identifiers present, do not show the whole list, but only a short version of them
                if (!string.IsNullOrEmpty(cShowShortAppIds))
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorGS1AppIDNotAllowed_Text, cShowShortAppIds)}";
                    return false;
                }

                else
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
        /// <param name="listMissingAppIdAND"></param>
        /// <param name="gs1Identifier"></param>
        /// <returns></returns>
        private static bool HasMissingApplicationIdentifierAND(List<string> listMissingAppIdAND, string gs1Identifier)
        {
            if (listMissingAppIdAND.Count > 0)
            {
                string cAppId = string.Empty;
                
                foreach (string missingAppId in listMissingAppIdAND)
                {
                    if (!gs1Identifier.Contains(missingAppId))
                    {
                        if (string.IsNullOrEmpty(cAppId))
                        {
                            cAppId = missingAppId;
                        }
                        else
                        {
                            cAppId = $"{cAppId} {missingAppId}";
                        }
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
        /// <param name="listMissingAppIdOR">The list of alternative GS1 application IDs.</param>
        /// <param name="gs1Identifier">The GS1 identifier string to validate.</param>
        /// <returns>True if at least one ID is found; otherwise, false.</returns>
        private static bool HasMissingApplicationIdentifierOR(List<string> listMissingAppIdOR, string gs1Identifier, string cShowShortAppIds)
        {
            // If there are no rules to check, it implicitly passes
            if (listMissingAppIdOR == null || listMissingAppIdOR.Count == 0)
            {
                return true;
            }

            // "OR" logic: True if ANY of the IDs are contained in the identifier
            bool hasAny = listMissingAppIdOR.Any(appId => gs1Identifier.Contains(appId));

            if (!hasAny)
            {
                string combinedAppIds = string.Empty;

                // If NONE were found, construct the error message with all missing IDs
                if (!string.IsNullOrEmpty(cShowShortAppIds))
                {
                    combinedAppIds = string.Join(" ", cShowShortAppIds);
                }

                else
                {
                    combinedAppIds = string.Join(" ", listMissingAppIdOR);
                }

                cErrorMessage = string.Format(CodeLang.ErrorGS1AppIDMissingOR_Text, combinedAppIds);
                return false;
            }

            return true;
        }

    /// <summary>
    /// Check whether exactly one of the application identifiers in the GS1 identifier XOR is present.
    /// XOR means that one of the element strings SHALL appear on the physical entity and the other element string SHALL NOT.
    /// </summary>
    /// <param name="listMissingAppIdXOR"></param>
    /// <param name="gs1Identifier"></param>
    /// <returns></returns>
    private static bool HasMissingApplicationIdentifierXOR(List<string> listMissingAppIdXOR, string gs1Identifier, string cShowShortAppIds)
        {
            if (listMissingAppIdXOR.Count == 0)
            {
                return true;
            }

            int presentAppIdCount = 0;

            foreach (string appId in listMissingAppIdXOR)
            {
                if (gs1Identifier.Contains(appId))
                {
                    presentAppIdCount++;
                }
            }

            if (presentAppIdCount == 1)
            {
                return true;
            }

            // If there are to many application identifiers present, do not show the whole list, but only a short version of them
            string appIds;
            
            if (!string.IsNullOrEmpty(cShowShortAppIds))
            {
                appIds = string.Join(" ", cShowShortAppIds);
            }
            
            else
            {
                appIds = string.Join(" ", listMissingAppIdXOR);
            }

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

        private static List<string> AddApplicationIdentifierToList(List<string> listAppId, string appIdStart)
        {
            if (appIdStart == "3nnn")
            {
                listAppId.AddRange(new[] { "(3100)", "(3101)", "(3102)", "(3103)", "(3104)", "(3105)",
                    "(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)",
                    "(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)",
                    "(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)",
                    "(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)",
                    "(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)",
                    "(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)",
                    "(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)",
                    "(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)",
                    "(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)",
                    "(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)",
                    "(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)",
                    "(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)",
                    "(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)",
                    "(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)",
                    "(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)",
                    "(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)",
                    "(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)",
                    "(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)",
                    "(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)",
                    "(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)",
                    "(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)",
                    "(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)",
                    "(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)",
                    "(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)",
                    "(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)",
                    "(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)",
                    "(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)",
                    "(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)",
                    "(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)",
                    "(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)",
                    "(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)",
                    "(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)",
                    "(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)",
                    "(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)",
                    "(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)",
                    "(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)",
                    "(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)",
                    "(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)",
                    "(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)",
                    "(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)",
                    "(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)",
                    "(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)",
                    "(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)",
                    "(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)",
                    "(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)",
                    "(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)",
                    "(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)",
                    "(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)",
                    "(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)",
                    "(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)",
                    "(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)",
                    "(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)",
                    "(3900)", "(3901)", "(3902)", "(3903)", "(3904)",
                    "(3905)", "(3906)", "(3907)", "(3908)", "(3909)",
                    "(3910)", "(3911)", "(3912)", "(3913)", "(3914)",
                    "(3915)", "(3916)", "(3917)", "(3918)", "(3919)",
                    "(3920)", "(3921)", "(3922)", "(3923)", "(3924)",
                    "(3925)", "(3926)", "(3927)", "(3928)", "(3929)",
                    "(3930)", "(3931)", "(3932)", "(3933)", "(3934)",
                    "(3935)", "(3936)", "(3937)", "(3938)", "(3939)",
                    "(3940)", "(3941)", "(3942)", "(3943)", "(3944)",
                    "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)"
                });
            }
            
            if (appIdStart == "31nn")
            {
                //string cAppId31 = new("(3950)", "(3951)");
            }

            return listAppId;
        }
    }
}

/*
Note that the following data attributes are intentionally omitted: 
■ Extended Packaging URL [ AI (8200) ] is not expected to be used within a GS1 Digital Link URI, 
as it is an alternate approach to enable extended packaging applications pre-dating the 
development of the GS1 Digital Link Standard: URI Syntax.  
■ Identification of a Made-to-order (MtO) trade item (GTIN) [AI (03)] and Highly Individualised 
Device Registration Identifier (HIDRI) [AI (8014)] are defined for the Master Unique Device 
Identifier - Device Identifier (M-UDI-DI) restricted application, and as such are not permitted for 
use in a GS1 Digital Link URI syntax.

Manual: https://ref.gs1.org/standards/digital-link/uri-syntax/1.7.0/GS1-Digital-Link-Standard-URI-Syntax-i1-7-r-2026-08-06.pdf

https://ref.gs1.org/
https://ref.gs1.org/ai/
https://ref.gs1.org/standards/digital-link/uri-syntax/
https://github.com/gs1/DigitalLinkDocs
https://gs1-2027.com/tools-and-libraries-for-working-with-gs1-digital-link/
https://www.gs1digital.link/digital-link-verification-tool/
*/