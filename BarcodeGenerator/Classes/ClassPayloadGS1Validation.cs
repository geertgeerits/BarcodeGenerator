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
        public static string cErrorMessage = string.Empty;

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
        public static async Task<bool> IsValidGS1IdentifierAsync(string cPayloadTypeURL, Editor editor)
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
            cErrorMessage = string.Empty;
            int nValueLength = 0;
            int nValueLengthMax = 0;
            List<string> listAssociatedAppId = [];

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
                    case "415":                 // payTo-code 415 - GLN of invoicing party = 13DIGIT ; exactly 13 digits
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
                        break;
                    case "02":                  // content 02 = 14DIGIT
                        nValueLength = 14;
                        listAssociatedAppId.Add("(00)");
                        listAssociatedAppId.Add("(37)");
                        break;
                    case "8006":                // itip-code 8006 - International Ticketing Information Protocol (ITIP) = 14DIGIT 2DIGIT 2DIGIT ; 14 digits then 2 digits then 2 digits
                        nValueLength = 14;
                        nValueLengthMax = 18;
                        break;
                    case "402":                 // gsin-code 402 - Global Shipment Identification Number (GSIN) = 17DIGIT ; exactly 17 digits
                        nValueLength = 17;
                        break;
                    case "00":                  // sscc-code 00 - Serial Shipping Container Code (SSCC) = 18DIGIT ; exactly 18 digits 
                    case "8017":                // gsrnp-code 8017 -  GSRN of the Provider = 18DIGIT ; exactly 18 digits
                    case "8018":                // gsrn-code 8018 - GSRN of the Recipient = 18DIGIT ; exactly 18 digits
                        nValueLength = 18;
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

                // Check if the GS1 application ID has an associated application ID in the GS1 identifier
                if (!HasAssociatedApplicationIdentifier(listAssociatedAppId, gs1Identifier))
                {
                    return false;
                }
            }

            // Character identification formats (76 AIs)
            else if (cKey is "10" or "21" or "22" or "235" or "240" or "241" or "243" or "250" or "251" or "254"
                or "400" or "401" or "403" or "420" or "427" or "4300" or "4301" or "4302" or "4303" or "4304" or "4305" or "4306"
                or "4308" or "4310" or "4311" or "4312" or "4313" or "4314" or "4315" or "4316" or "4318" or "4319" or "4320"
                or "7002" or "7005" or "7008" or "7009" or "7010" or "7020" or "7021" or "7022" or "7023" or "7041" or "710"
                or "711" or "712" or "713" or "714" or "715" or "716" or "717"
                or "7240" or "7242" or "7253" or "7254" or "7255" or "7256" or "7257" or "7259"
                or "8002" or "8004" or "8009" or "8012" or "8020" or "8110" or "8112"
                or "90" or "91" or "92" or "93" or "94" or "95" or "96" or "97" or "98" or "99")
            {
                switch (cKey)
                {
                    case "7010":                // prodMethod code 7010 - Production Method = 1*2XCHAR ; 1-2 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 2;
                        break;
                    case "427":                 // originSubdivision code 427 - Country Subdivision Code = 1*3XCHAR ; 1-3 characters from 82-character subset
                    case "7008":                // aquaticSpecies code 7008 - Aquatic Species = 1*3XCHAR ; 1-3 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 3;
                        break;
                    case "7041":                // ufrgtUnitType code 7041 - Unit of Freight Type = 1*4XCHAR ; 1-4 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 4;
                        break;
                    case "7009":                // fishingGearType code 7009 - Fishing Gear Type = 1*5XCHAR ; 1-5 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 5;
                        break;
                    case "7255":                // suffix code 7255 - Suffix = 1*10XCHAR ; 1-10 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 10;
                        break;
                    case "7005":                // catchArea code 7005 - Catch Area = 1*12XCHAR ; 1-12 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 12;
                        break;
                    case "10":                  // lot-code 10 - Batch/Lot identifier = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "21":                  // ser-code 21 - GTIN Serial Number = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "22":                  // cpv-code 22 - Consumer Product Variant (CPV) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "243":                 // pcn-code 243 - Product Component / Part Number = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "254":                 // glnx-code 254 - GLN extension = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "420":                 // shipToPost code 420 - Ship-to postal code = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "710":                 // nhrnPZN code 710 - National Health Reimbursement Number (NHRN) / Pharmazentralnummer (PZN) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "711":                 // nhrnCIP code 711 - National Health Reimbursement Number (NHRN) / Classification of Pharmaceutical Products (CIP) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "712":                 // nhrnCN code 712 - National Health Reimbursement Number (NHRN) / Code National (CN) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "713":                 // nhrnDRN code 713 - National Health Reimbursement Number (NHRN) / Drug Reimbursement Number (DRN) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "714":                 // nhrnAIM code 714 - National Health Reimbursement Number (NHRN) / Arzneimittelindex (AIM) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "715":                 // nhrnUS code 715 - National Health Reimbursement Number (NHRN) / United States = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "716":                 // nhrnAIC code 716 - National Health Reimbursement Number (NHRN) / Australian Medicines Index (AIC) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "717":                 // nhrnSRN code 717 - National Health Reimbursement Number (NHRN) / Swedish Reimbursement Number (SRN) = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "4318":                // rtnToPost code 4318 - Return-to postal code = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "7020":                // refurbLot code 7020 - Refurbished Lot Number = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "7021":                // funcStat code 7021 - Functional Status = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "7022":                // revStat code 7022 - Revision Status = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "7240":                // protocol code 7240 - Protocol Identifier = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "8002":                // cmtNo code 8002 - Component / Part Number = 1*20XCHAR ; 1-20 characters from 82-character subset
                    case "8012":                // version code 8012 - Version / Model Number = 1*20XCHAR ; 1-20 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 20;
                        break;
                    case "7242":                // gcn-ext-code 7242 - Global Coupon Number Extension = 1*25XCHAR ; 1-25 characters from 82-character subset
                    case "8020":                // refno-code 8020 - Payment Reference Number = 1*25XCHAR ; 1-25 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 25;
                        break;
                    case "235":                 // tpx-code 235 - third-party controlled serialised extension to GTIN = 1*28XCHAR ; 1-28 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 28;
                        break;
                    case "90":                  // mutual code 90 - Mutually Defined = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "240":                 // additionalId code 240 - Additional Product Identification = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "241":                 // custPartNo code 241 - Customer Part Number = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "250":                 // secondarySerial Number code 250 - Secondary Serial Number = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "251":                 // refToSourceParameter code 251 - Reference to Source Parameter = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "400":                 // orderNumber code 400 - Purchase Order Number = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "401":                 // ginc-code 401 - Global Identification Number for Consignment (GINC) = 1*30XCHAR ; 1 - 30 characters from the 82-character subset
                    case "403":                 // route code 403 - Route Code = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "4308":                // shipToPhone code 4308 - Ship-to phone number = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "4319":                // rtnToPhone code 4319 - Return-to phone number = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "7002":                // meatCut code 7002 - Meat Cut Code = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "7023":                // giaiAssembly code 7023 - Global Individual Asset Identifier (GIAI) Assembly = 1*30XCHAR ; 1-30 characters from 82-character subset
                    case "8004":                // giai-code 8004 - Global Individual Asset Identifier (GIAI) = 1*30XCHAR  ; 1-30 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 30;
                        break;
                    case "4300":                // shipToComp code 4300 - Ship-to company name = 1*35XCHAR ; 1-35 characters from 82-character subset
                    case "4301":                // shipToName code 4301 - Ship-to name = 1*35XCHAR ; 1-35 characters from 82-character subset
                    case "4310":                // rtnToComp code 4310 - Return-to company name = 1*35XCHAR ; 1-35 characters from 82-character subset
                    case "4311":                // rtnToName code 4311 - Return-to name = 1*35XCHAR ; 1-35 characters from 82-character subset
                    case "4320":                // srvDescription code 4320 - Service Description = 1*35XCHAR ; 1-35 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 35;
                        break;
                    case "7253":                // familyName code 7253 - Family Name = 1*40XCHAR ; 1-40 characters from 82-character subset
                    case "7254":                // givenName code 7254 - Given Name = 1*40XCHAR ; 1-40 characters from 82-character subset
                    case "7259":                // baby code 7259 - Baby Name = 1*40XCHAR ; 1-40 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 40;
                        break;
                    case "8009":                // gsln-code 8009 - Global Shipment Location Number (GSLN) = 1*50XCHAR ; 1-50 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 50;
                        break;
                    case "4302":                // shipToAdd1 code 4302 - Ship-to address line 1 = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4303":                // shipToAdd2 code 4303 - Ship-to address line 2 = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4304":                // shipToSub code 4304 - Ship-to sub-division = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4305":                // shipToLocality code 4305 - Ship-to locality = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4306":                // shipToReg code 4306 - Ship-to region = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4312":                // rtnToAdd1 code 4312 - Return-to address line 1 = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4313":                // rtnToAdd2 code 4313 - Return-to address line 2 = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4314":                // rtnToSub code 4314 - Return-to sub-division = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4315":                // rtnToLoc code 4315 - Return-to locality = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "4316":                // rtnToReg code 4316 - Return-to region = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "7257":                // personAddr code 7257 - Person Address = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "8110":                // couponIDNA code 8110 - Coupon Identification Number (CIN) = 1*70XCHAR ; 1-70 characters from 82-character subset
                    case "8112":                // paperlessCouponIDNA code 8112 - Paperless Coupon Identification Number (CIN) = 1*70XCHAR ; 1-70 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 70;
                        break;
                    case "91":                  // internalCode 91 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "92":                  // internalCode 92 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "93":                  // internalCode 93 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "94":                  // internalCode 94 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "95":                  // internalCode 95 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "96":                  // internalCode 96 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "97":                  // internalCode 97 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "98":                  // internalCode 98 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "99":                  // internalCode 99 - Internal Company Code = 1*90XCHAR ; 1-90 characters from 82-character subset
                    case "7256":                // fullName code 7256 - Full Name = 1*90XCHAR ; 1-90 characters from 82-character subset
                        nValueLength = 1;
                        nValueLengthMax = 90;
                        break;
                }

                // If the GS1 identifier does not have a length of nValueLength-nValueLengthMax characters, return false
                if (cValue.Length < nValueLength || cValue.Length > nValueLengthMax)
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, nValueLength, nValueLengthMax)}";
                    return false;
                }

                // The characters of the GS1 identifier must be from the 82-character subset
                else if (!ValueIsInCharacterSubset(cValue, _XCHAR_82CharacterSubset))
                {
                    return false;
                }

                // Check if the GS1 application ID has an associated application ID in the GS1 identifier
                if (!HasAssociatedApplicationIdentifier(listAssociatedAppId, gs1Identifier))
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

            // Key qualifier formats ( x 9 -> 3)

            // cpsn-code 8011 - CPID Serial Number = 1*12DIGIT ; 1-12 digits
            else if (cKey == "8011")
            {
                // If the GS1 identifier does not have a length of 1-12 digits, return false
                if (cValue.Length is < 1 or > 12)
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 1, 12)}";
                    return false;
                }

                // The characters of the GS1 identifier must be numeric
                if (!ValueIsDigit(cValue))
                {
                    return false;
                }
            }

            // srin-code 8019 - Service Relation Instance Number = 1*10DIGIT ; 1-10 digits
            else if (cKey == "8019")
            {
                // If the GS1 identifier does not have a length of 1-10 digits, return false
                if (cValue.Length is < 1 or > 10)
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 1, 10)}";
                    return false;
                }

                // The characters of the GS1 identifier must be numeric
                if (!ValueIsDigit(cValue))
                {
                    return false;
                }
            }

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

            // Validate the GS1 identifier using the ValidateDataAttributeAsync method, which checks the overall structure and format of the GS1 identifier
            if (!await ValidateDataAttributeAsync(editor, cKey, cValue))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validation method for GS1 identifier data attributes
        /// </summary>
        /// <param name="dataAttribute"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static async Task<bool> ValidateDataAttributeAsync(Editor editor, string dataAttribute, string value)
        {
            // Variables
            string gs1Identifier = editor.Text;
            cErrorMessage = CodeLang.ErrorGS1ValueLengthInvalid_Text;
            List<string> listAssociatedAppId = [];

            Debug.WriteLine($"Validating data attribute: {dataAttribute} - Value: {value}");

            // Boolean

            // BOOLEAN - 1 * 1 DIGIT - 0 / 1 - 0 = false, 1 = true
            if (dataAttribute is "4321" or "4322" or "4323")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 1)}  -> 0 / 1";

                if (value.Length != 1 || value != "0" || value != "1" || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // Characters

            // 1 * 34 XCHAR - IBAN (International Bank Account Number) - (415)0000000000123(8020)ABC(8007)DE75512108001245126199 is valid - DE75512108001245126195 is invalid
            // https://ref.gs1.org/standards/genspecs/ - If element string then mandatory associated element string 8020 and 415 
            else if (dataAttribute is "8007")
            {
                if (value.Length is < 1 or > 34 || !ValueIsInCharacterSubset(value, _IBAN_CharacterSet))
                {
                    return false;
                }

                if (!ClassPayloadValidation.IsValidIban(null!, value))
                {
                    cErrorMessage = $"{CodeLang.ErrorIbanInvalid_Text}";
                    return false;
                }

                // For checking if the GS1 application ID has an associated application ID in the GS1 identifier
                listAssociatedAppId.Add("(415)");
                listAssociatedAppId.Add("(8020)");
            }

            // 1 * 90 ZCHAR
            else if (dataAttribute is "8030")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 1, 90)}";

                if (value.Length is < 1 or > 90 || !ValueIsInCharacterSubset(value, _ZCHAR_64CharacterSubset))
                {
                    return false;
                }
            }

            // 2 XCHAR
            else if (dataAttribute is "4307" or "4317")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthCharacters_Text, 2)}";

                if (value.Length != 2 || !ValueIsInCharacterSubset(value, _XCHAR_82CharacterSubset))
                {
                    return false;
                }
            }

            // 2 XCHAR 1 * 28 XCHAR
            else if (dataAttribute is "7230" or "7231" or "7232" or "7233" or "7234" or "7235" or "7236" or "7237" or "7238" or "7239")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 3, 30)}";

                if (value.Length is < 3 or > 30 || !ValueIsInCharacterSubset(value, _XCHAR_82CharacterSubset))
                {
                    return false;
                }
            }

            // Digits

            // 1 * 4 DIGIT
            else if (dataAttribute is "7004")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 1, 4)}";

                if (value.Length is < 1 or > 4 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 1 * 6 DIGIT
            else if (dataAttribute is "242")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 1, 6)}";

                if (value.Length is < 1 or > 6 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 1 * 8 DIGIT
            else if (dataAttribute is "30" or "37")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 1, 8)}";

                if (value.Length is < 1 or > 8 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 1 * 15 DIGIT
            else if (dataAttribute is "3900" or "3901" or "3902" or "3903" or "3904" or "3905" or "3906" or "3907" or "3908" or "3909"
                or "3920" or "3921" or "3922" or "3923" or "3924" or "3925" or "3926" or "3927" or "3928" or "3929")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 1, 15)}";

                if (value.Length is < 1 or > 15 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 1 DIGIT
            else if (dataAttribute is "7252")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 1)}";

                if (value.Length != 1 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 1 DIGIT "/" 1 DIGIT
            else if (dataAttribute is "7258")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 3)}  -> 0/0";

                if (value.Length != 3 || !ValueIsDigit(value[..1]) || value[1] != '/' || !ValueIsDigit(value[2..]))
                {
                    return false;
                }
            }

            // 2 DIGIT
            else if (dataAttribute is "20" or "7241")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 2)}";

                if (value.Length != 2 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 3 DIGIT
            else if (dataAttribute is "422" or "424" or "426")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 3)}";

                if (value.Length != 3 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 3 DIGIT 1 * 12 DIGIT
            else if (dataAttribute is "423" or "425")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 4, 15)}";

                if (value.Length is < 4 or > 15 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 3 DIGIT 1 * 15 DIGIT - ISO currency code
            else if (dataAttribute is "3910" or "3911" or "3912" or "3913" or "3914" or "3915" or "3916" or "3917" or "3918" or "3919"
                or "3930" or "3931" or "3932" or "3933" or "3934" or "3935" or "3936" or "3937" or "3938" or "3939")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 4, 18)}";

                if (value.Length is < 4 or > 18 || !ValueIsDigit(value) || !IsKnownISOCurrencyCode(value[..3]))
                {
                    return false;
                }
            }

            // 4 DIGIT
            else if (dataAttribute is "3940" or "3941" or "3942" or "3943" or "8111")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 4)}";

                if (value.Length != 4 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 6 DIGIT ["-"]
            else if (dataAttribute is "4330" or "4331" or "4332" or "4333")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 6, 7)}  -> 000000 / 000000-";

                if (value.Length is < 6 or > 7 || !ValueIsDigit(value[..6]))
                {
                    return false;
                }

                if (value.Length == 7 && !value.EndsWith('-'))
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 7)}  -> 000000-";
                    return false;
                }
            }

            // 13 DIGIT
            else if (dataAttribute is "7001")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 13)}";

                if (value.Length != 13 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 14 DIGIT
            else if (dataAttribute is "8001")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 14)}";

                if (value.Length != 14 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 14 DIGIT 2 DIGIT 2 DIGIT
            else if (dataAttribute is "8026")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 18)}";

                if (value.Length != 18 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 15 DIGIT
            else if (dataAttribute is "8040" or "8041")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 15)}";

                if (value.Length != 15 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 18 DIGIT [1 * 2 DIGIT]
            else if (dataAttribute is "8043")
            {
                switch (value.Length)
                {
                    case 18 when ValueIsDigit(value):
                        break;
                    case 19 when ValueIsDigit(value):
                        break;
                    case 20 when ValueIsDigit(value):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 18, 20)}";
                        return false;
                }
            }

            // 20 DIGIT
            else if (dataAttribute is "4309")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 20)}";

                if (value.Length != 20 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // 32 DIGIT
            else if (dataAttribute is "8042")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 32)}";

                if (value.Length != 32 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            // Mixed/others: digits and characters

            // 3 DIGIT 1 * 9 XCHAR - ISO country code
            else if (dataAttribute is "421")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 4, 12)}";

                if (value.Length is < 4 or > 12 || !ValueIsDigit(value[..3]) || !IsKnownISOCountryCode(value[..3]))
                {
                    return false;
                }
            }

            // 3 DIGIT 1 * 27 XCHAR - ISO country code
            else if (dataAttribute is "7030" or "7031" or "7032" or "7033" or "7034" or "7035" or "7036" or "7037" or "7038" or "7039")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 4, 30)}";

                if (value.Length is < 4 or > 30 || !ValueIsDigit(value[..3]) || !IsKnownISOCountryCode(value[..3]))
                {
                    return false;
                }
            }

            // Dates / times (x 16)

            // 6 DIGIT (date YYMMDD)
            else if (dataAttribute is "11" or "12" or "13" or "15" or "16" or "17" or "4326" or "7006")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 6)}";

                if (value.Length != 6 || !ValueIsDigit(value) || !IsDate(value, "yyMMdd"))
                {
                    return false;
                }
            }

            // 6 DIGIT [4 DIGIT] (date/time YYMMDD[hhmm])
            else if (dataAttribute is "7011")
            {
                switch (value.Length)
                {
                    case 6 when ValueIsDigit(value) && IsDate(value, "yyMMdd"):
                        break;
                    case 10 when ValueIsDigit(value) && IsDate(value[..6], "yyMMdd") && IsTime(value.Substring(6, 4), "HHmm"):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 6, 10)}  -> 6 / 10";
                        return false;
                }
            }

            // 6 DIGIT [6 DIGIT] (date YYMMDD[YYMMDD])
            else if (dataAttribute is "7007")
            {
                switch (value.Length)
                {
                    case 6 when ValueIsDigit(value) && IsDate(value, "yyMMdd"):
                        break;
                    case 12 when ValueIsDigit(value) && IsDate(value[..6], "yyMMdd") && IsDate(value.Substring(6, 6), "yyMMdd"):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 6, 12)}  -> 6 / 12";
                        return false;
                }
            }

            // 8 DIGIT (date YYYYMMDD)
            else if (dataAttribute is "7250")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 8)}";

                if (value.Length != 8 || !ValueIsDigit(value) || !IsDate(value, "yyyyMMdd"))
                {
                    return false;
                }
            }

            // 8 DIGIT [2 DIGIT] [2 DIGIT] (date/time YYMMDDhh[mm][ss])
            else if (dataAttribute is "8008")
            {
                switch (value.Length)
                {
                    case 8 when ValueIsDigit(value) && IsDate(value[..6], "yyMMdd") && IsTime(value.Substring(6, 2), "HH"):
                        break;
                    case 10 when ValueIsDigit(value) && IsDate(value[..6], "yyMMdd") && IsTime(value.Substring(6, 4), "HHmm"):
                        break;
                    case 12 when ValueIsDigit(value) && IsDate(value[..6], "yyMMdd") && IsTime(value.Substring(6, 6), "HHmmss"):
                        break;
                    default:
                        cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 8, 12)}  -> 8 / 10 / 12";
                        return false;
                }
            }

            // 10 DIGIT (date/time YYMMDDhhmm)
            else if (dataAttribute is "4324" or "4325" or "7003")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 10)}";

                if (value.Length != 10 || !ValueIsDigit(value) || !IsDate(value[..6], "yyMMdd") || !IsTime(value.Substring(6, 4), "HHmm"))
                {
                    return false;
                }
            }

            // 12 DIGIT (date/time YYYYMMDDhhmm)
            else if (dataAttribute is "7251")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 12)}";

                if (value.Length != 12 || !ValueIsDigit(value) || !IsDate(value[..8], "yyyyMMdd") || !IsTime(value.Substring(8, 4), "HHmm"))
                {
                    return false;
                }
            }

            // Default 6 digits - Except for the following keys, which have specific validation rules and are handled separately above.

            // 6 DIGIT
            else if ((dataAttribute.StartsWith('3') && dataAttribute.Length == 4)
                || dataAttribute is "8005" or "3950" or "3951" or "3952" or "3953" or "3954" or "3955" )
            {
                // Pad the value to nValueLength digits and replace only the value belonging to AI
                if (value.Length < 6)
                {
                    value = FillWithLeadingZeros(editor, ref gs1Identifier, dataAttribute, value, 6);
                }
                
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 6)}";

                if (value.Length > 6 || !ValueIsDigit(value))
                {
                    return false;
                }
            }

            //  Check if the GS1 identifier has an associated application identifier
            if (!HasAssociatedApplicationIdentifier(listAssociatedAppId, gs1Identifier))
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
        public static string GetKnownGs1AppIDValue(string cAppId)
        {
            return ClassLoadDataFromFile._knownGs1AppIDs.TryGetValue(cAppId, out string? value) ? value : string.Empty;
        }

        /// <summary>
        /// Read a key from the language resource file and return the corresponding long description
        /// </summary>
        /// <param name="cAppId"></param>
        /// <returns></returns>
        public static string GetKnownGs1AppIDValueFromLangResource(string cAppId)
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
        public static string GetKnownGs1ValuePattern(string cAppId)
        {
            return ClassLoadDataFromFile._knownGs1ValuePatterns.TryGetValue(cAppId, out string? value) ? value : string.Empty;
        }

        /// <summary>
        /// Get the length of the IBAN code for a country code and return the value from the predefined list of known country codes
        /// </summary>
        /// <param name="cCountryCode"></param>
        /// <returns></returns>
        public static int GetKnownIbanLengthValue(string cCountryCode)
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
        public static string GetKnownISOCountry(string cCountryCodeNum)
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
        public static string GetKnownISOCurrency(string cCurrencyCodeNum)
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
        /// Check if the GS1 application ID has an associated application ID in the GS1 identifier
        /// </summary>
        /// <param name="listAssociatedAppId"></param>
        /// <param name="gs1Identifier"></param>
        /// <returns></returns>
        private static bool HasAssociatedApplicationIdentifier(List<string> listAssociatedAppId, string gs1Identifier)
        {
            if (listAssociatedAppId.Count > 0)
            {
                string cAppId = string.Empty;
                
                foreach (string associatedAppId in listAssociatedAppId)
                {
                    if (!gs1Identifier.Contains(associatedAppId))
                    {
                        if (string.IsNullOrEmpty(cAppId))
                        {
                            cAppId = associatedAppId;
                        }
                        else
                        {
                            cAppId = $"{cAppId} + {associatedAppId}";
                        }
                    }
                }
                
                if (!string.IsNullOrEmpty(cAppId))
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorGS1AppIDAssociated_Text, cAppId)}";
                    return false;
                }
            }

            return true;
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