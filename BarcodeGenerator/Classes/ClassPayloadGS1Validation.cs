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
        //private static readonly string _YSYMBOL = "-#/";
        //private static readonly string _ZSYMBOL = "-_=";
        private static readonly string _XSYMBOL = "\"-._!%&+,/*[]';:<>=?";

        // 39-character subset of ISO/IEC 646 (for GS1 identifiers) - YCHAR = DIGIT / UPPERALPHA / YSYMBOL 
        //private static readonly string _YCHAR_39CharacterSubset = _DIGIT + _UPPERALPHA + _YSYMBOL;

        // 64-character subset of ISO/IEC 646 (for GS1 identifiers) - ZCHAR = DIGIT / UPPERALPHA / LOWERALPHA / ZSYMBOL
        //private static readonly string _ZCHAR_64CharacterSubset = _DIGIT + _UPPERALPHA + _LOWERALPHA + _ZSYMBOL;

        // 82-character subset of ISO/IEC 646 (for GS1 identifiers) - XCHAR = DIGIT / UPPERALPHA / LOWERALPHA / XSYMBOL
        private static readonly string _XCHAR_82CharacterSubset = _DIGIT + _UPPERALPHA + _LOWERALPHA + _XSYMBOL;

        // Character set for IBAN (International Bank Account Number) validation - 1 * 34 XCHAR = 1-34 characters
        private static readonly string _IBAN_CharacterSet = _DIGIT + _UPPERALPHA;

        // Selection between amount and coupon for the application identifier (AI) 390n - "Amount" or "Coupon"
        //private static string cSelectAmountCoupon = "Amount";

        // Selection between trade and logistic measures for the application identifier (AI) 3nnn - "Trade" or "Logistic"
        //private static string cSelectTradeLogistic = "Trade";

        // Error message for GS1 identifier validation
        internal static string cErrorMessage = string.Empty;

        // App IDs that are allowed to appear only once in the GS1 identifier
        //private static readonly List<string> listAllowedOnce = [ "(310", "(320", "(356", "(357", "(311", "(321", "(322", "(323",
        //    "(312", "(324", "(325", "(326", "(313", "(327", "(328", "(329", "(314", "(350", "(351", "(352", "(315", "(316", "(360",
        //    "(361", "(364", "(365", "(366", "(337", "(330", "(340", "(331", "(341", "(342", "(343", "(332", "(344", "(345", "(346",
        //    "(333", "(347", "(348", "(349", "(334", "(353", "(354", "(355", "(335", "(336", "(362", "(363", "(367", "(368", "(369",
        //    "(390", "(391", "(392", "(393", "(394", "(395" ];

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
                bIsValid &= await IsValidGS1IdentifierPart2Async(editor, kvp.Key, kvp.Value);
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
        /// Load the GS1 application identifier data for validation based on the provided key and value
        /// </summary>
        /// <param name="editor">The editor associated with the identifier data.</param>
        /// <param name="cKey">The GS1 application identifier.</param>
        /// <param name="cValue">The value associated with the application identifier.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> when the
        /// identifier value is valid; otherwise, <see langword="false"/>.</returns>
        private static async Task<bool> IsValidGS1IdentifierPart2Async(Editor editor, string cKey, string cValue)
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
                "3100" or "3101" or "3102" or "3103" or "3104" or "3105" => GS1AIData.Ai_3100,
                "3110" or "3111" or "3112" or "3113" or "3114" or "3115" => GS1AIData.Ai_3110,
                "3120" or "3121" or "3122" or "3123" or "3124" or "3125" => GS1AIData.Ai_3120,
                "3130" or "3131" or "3132" or "3133" or "3134" or "3135" => GS1AIData.Ai_3130,
                "3140" or "3141" or "3142" or "3143" or "3144" or "3145" => GS1AIData.Ai_3140,
                "3150" or "3151" or "3152" or "3153" or "3154" or "3155" => GS1AIData.Ai_3150,
                "3160" or "3161" or "3162" or "3163" or "3164" or "3165" => GS1AIData.Ai_3160,
                "3200" or "3201" or "3202" or "3203" or "3204" or "3205" => GS1AIData.Ai_3200,
                "3210" or "3211" or "3212" or "3213" or "3214" or "3215" => GS1AIData.Ai_3210,
                "3220" or "3221" or "3222" or "3223" or "3224" or "3225" => GS1AIData.Ai_3220,
                "3230" or "3231" or "3232" or "3233" or "3234" or "3235" => GS1AIData.Ai_3230,
                "3240" or "3241" or "3242" or "3243" or "3244" or "3245" => GS1AIData.Ai_3240,
                "3250" or "3251" or "3252" or "3253" or "3254" or "3255" => GS1AIData.Ai_3250,
                "3260" or "3261" or "3262" or "3263" or "3264" or "3265" => GS1AIData.Ai_3260,
                "3270" or "3271" or "3272" or "3273" or "3274" or "3275" => GS1AIData.Ai_3270,
                "3280" or "3281" or "3282" or "3283" or "3284" or "3285" => GS1AIData.Ai_3280,
                "3290" or "3291" or "3292" or "3293" or "3294" or "3295" => GS1AIData.Ai_3290,
                "3300" or "3301" or "3302" or "3303" or "3304" or "3305" => GS1AIData.Ai_3300,
                "3310" or "3311" or "3312" or "3313" or "3314" or "3315" => GS1AIData.Ai_3310,
                "3320" or "3321" or "3322" or "3323" or "3324" or "3325" => GS1AIData.Ai_3320,
                "3330" or "3331" or "3332" or "3333" or "3334" or "3335" => GS1AIData.Ai_3330,
                "3340" or "3341" or "3342" or "3343" or "3344" or "3345" => GS1AIData.Ai_3340,
                "3350" or "3351" or "3352" or "3353" or "3354" or "3355" => GS1AIData.Ai_3350,
                "3360" or "3361" or "3362" or "3363" or "3364" or "3365" => GS1AIData.Ai_3360,
                "3370" or "3371" or "3372" or "3373" or "3374" or "3375" => GS1AIData.Ai_3370,
                "3400" or "3401" or "3402" or "3403" or "3404" or "3405" => GS1AIData.Ai_3400,
                "3410" or "3411" or "3412" or "3413" or "3414" or "3415" => GS1AIData.Ai_3410,
                "3420" or "3421" or "3422" or "3423" or "3424" or "3425" => GS1AIData.Ai_3420,
                "3430" or "3431" or "3432" or "3433" or "3434" or "3435" => GS1AIData.Ai_3430,
                "3440" or "3441" or "3442" or "3443" or "3444" or "3445" => GS1AIData.Ai_3440,
                "3450" or "3451" or "3452" or "3453" or "3454" or "3455" => GS1AIData.Ai_3450,
                "3460" or "3461" or "3462" or "3463" or "3464" or "3465" => GS1AIData.Ai_3460,
                "3470" or "3471" or "3472" or "3473" or "3474" or "3475" => GS1AIData.Ai_3470,
                "3480" or "3481" or "3482" or "3483" or "3484" or "3485" => GS1AIData.Ai_3480,
                "3490" or "3491" or "3492" or "3493" or "3494" or "3495" => GS1AIData.Ai_3490,
                "3500" or "3501" or "3502" or "3503" or "3504" or "3505" => GS1AIData.Ai_3500,
                "3510" or "3511" or "3512" or "3513" or "3514" or "3515" => GS1AIData.Ai_3510,
                "3520" or "3521" or "3522" or "3523" or "3524" or "3525" => GS1AIData.Ai_3520,
                "3530" or "3531" or "3532" or "3533" or "3534" or "3535" => GS1AIData.Ai_3530,
                "3540" or "3541" or "3542" or "3543" or "3544" or "3545" => GS1AIData.Ai_3540,
                "3550" or "3551" or "3552" or "3553" or "3554" or "3555" => GS1AIData.Ai_3550,
                "3560" or "3561" or "3562" or "3563" or "3564" or "3565" => GS1AIData.Ai_3560,
                "3570" or "3571" or "3572" or "3573" or "3574" or "3575" => GS1AIData.Ai_3570,
                "3600" or "3601" or "3602" or "3603" or "3604" or "3605" => GS1AIData.Ai_3600,
                "3610" or "3611" or "3612" or "3613" or "3614" or "3615" => GS1AIData.Ai_3610,
                "3620" or "3621" or "3622" or "3623" or "3624" or "3625" => GS1AIData.Ai_3620,
                "3630" or "3631" or "3632" or "3633" or "3634" or "3635" => GS1AIData.Ai_3630,
                "3640" or "3641" or "3642" or "3643" or "3644" or "3645" => GS1AIData.Ai_3640,
                "3650" or "3651" or "3652" or "3653" or "3654" or "3655" => GS1AIData.Ai_3650,
                "3660" or "3661" or "3662" or "3663" or "3664" or "3665" => GS1AIData.Ai_3660,
                "3670" or "3671" or "3672" or "3673" or "3674" or "3675" => GS1AIData.Ai_3670,
                "3680" or "3681" or "3682" or "3683" or "3684" or "3685" => GS1AIData.Ai_3680,
                "3690" or "3691" or "3692" or "3693" or "3694" or "3695" => GS1AIData.Ai_3690,
                "3900" or "3901" or "3902" or "3903" or "3904" or "3905" or "3906" or "3907" or "3908" or "3909" => GS1AIData.Ai_3900,
                "3910" or "3911" or "3912" or "3913" or "3914" or "3915" or "3916" or "3917" or "3918" or "3919" => GS1AIData.Ai_3910,
                "3920" or "3921" or "3922" or "3923" or "3924" or "3925" or "3926" or "3927" or "3928" or "3929" => GS1AIData.Ai_3920,
                "3930" or "3931" or "3932" or "3933" or "3934" or "3935" or "3936" or "3937" or "3938" or "3939" => GS1AIData.Ai_3930,
                "3940" or "3941" or "3942" or "3943" => GS1AIData.Ai_3940,
                "3950" or "3951" or "3952" or "3953" or "3954" or "3955" => GS1AIData.Ai_3950,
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
            return await IsValidGS1IdentifierPart3Async(aiData, editor, cKey, cValue);
        }

        /// <summary>
        /// Determines whether a GS1 identifier value is valid for the specified application identifier
        /// </summary>
        /// <param name="data"></param>
        /// <param name="editor"></param>
        /// <param name="cKey"></param>
        /// <param name="cValue"></param>
        /// <returns></returns>
        private static async Task<bool> IsValidGS1IdentifierPart3Async(GS1AIData data, Editor editor, string cKey, string cValue)
        {
            // Variables
            string gs1Identifier = editor.Text;
            cErrorMessage = string.Empty;

            // Check if the key in the GS1 identifier exists in the array of valid keys
            if (!IsKnownGs1AppID(cKey))
            {
                cErrorMessage = CodeLang.ErrorGS1AppIDInvalid_Text;
                return false;
            }

            // Validate the check digit or characters if applicable
            string checkValue = string.Empty;

            if (data.CheckDigit && cKey == "8013")
            {
                // gmn-code 8013 - Global Model Number (GMN) = 4DIGIT 1*21XCHAR ; 4 digits 1-21 characters from 82-character subset
                // GS1 Company Prefix            Model reference                       Check characters
                // ------------------->          ----------------------------------->
                // N1  ...     Ni    Xi+1  ...     variable length     Xj(j <= 23)     Xj+1  Xj+2
                // Take te value with the check characters (the last two characters) and calculate the check characters using the MOD 1021 prime-weighted algorithm method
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

            else if (data.CheckDigit)
            {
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
                else if (cKey is "00" or "01" or "02" or "402" or "410" or "411" or "412" or "413 " or "414"
                    or "415" or "416" or "417" or "8017" or "8018")
                {
                    int ValueLength = int.Parse(data.Format[1..]);
                    cValue = FillWithLeadingZeros(editor, ref gs1Identifier, cKey, cValue, ValueLength);
                    checkValue = cValue;
                }

                if (!ClassPayloadValidation.ValidateValueCheckDigitModulo10(checkValue, checkValue.Length))
                {
                    return false;
                }
            }

            // dimensions = 14 DIGIT - AI (8001) - Roll products - width, length, core diameter, direction, splices 
            // N1 to N4: slit width in millimetres (width of the roll) 
            // N5 to N9: actual length in metres
            // N10 to N12: internal core diameter in millimetres 
            // N13: winding direction(face out 0, face in 1, undefined 9)
            // N14: number of splices(0 to 8 = actual number, 9 = number unknown)
            else if (cKey == "8001")
            {
                // Validate the value on digit 13 - winding direction(face out 0, face in 1, undefined 9)
                if (cValue[12] != '0' && cValue[12] != '1' && cValue[12] != '9')
                {
                    cErrorMessage = $"{string.Format(CodeLang.ErrorGS1ValueMustBeAtPosition_Text, 13, "0/1/9")}";
                    return false;
                }
            }

            // 1 * 34 XCHAR - IBAN (International Bank Account Number)
            // https://ref.gs1.org/standards/genspecs/ - (415)0000000000123(8020)ABC(8007)DE75512108001245126199 is valid - DE75512108001245126195 is invalid
            else if (cKey is "8007")
            {
                if (cValue.Length is < 5 or > 34 || !ValueIsInCharacterSubset(cValue, _IBAN_CharacterSet) || !ClassPayloadValidation.IsValidIban(null!, cValue))
                {
                    cErrorMessage = $"{CodeLang.ErrorIbanInvalid_Text}";
                    return false;
                }
            }

            // N3+X..9 or N3+X..27 - Three-digit country code of the numerical international standard ISO 3166
            else if (cKey is "421" or "7030" or "7031" or "7032" or "7033" or "7034" or "7035" or "7036" or "7037" or "7038" or "7039")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenCharacters_Text, 4, data.LengthMaximum)}";
                if (cValue.Length < 4 || cValue.Length > data.LengthMaximum || !ValueIsDigit(cValue[..3]) || !IsKnownISOCountryCodeNum3(cValue[..3]))
                {
                    return false;
                }
            }

            // N3 - Three-digit country code of the numerical international standard ISO 3166
            else if (cKey is "422" or "424" or "426")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, 3)}";
                if (cValue.Length != 3 || !ValueIsDigit(cValue) || !IsKnownISOCountryCodeNum3(cValue))
                {
                    return false;
                }
            }

            // N3+N..12 - Three-digit country code of the numerical international standard ISO 3166 (1 to 5 country codes) 
            else if (cKey is "423" or "425")
            {
                // Check if the length of the value is 3, 6, 9, 12, or 15 digits
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthDigits_Text, "3/6/9/12/15")}";
                if (cValue.Length is not 3 and not 6 and not 9 and not 12 and not 15 || !ValueIsDigit(cValue))
                {
                    return false;
                }

                // Check if the 1 to 5 country codes are a known ISO country code
                for (int i = 0; i < cValue.Length; i += 3)
                {
                    if (!IsKnownISOCountryCodeNum3(cValue.Substring(i, 3)))
                    {
                        return false;
                    }
                }
            }

            // X2 - Alpha-2 country code from ISO 3166 country codes
            else if (cKey is "4307" or "4317")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthCharacters_Text, 2)}";
                if (cValue.Length != 2 || !ValueIsInCharacterSubset(cValue, _UPPERALPHA) || !IsKnownISOCountryCodeAlpha2(cValue))
                {
                    return false;
                }
            }

            // N3+N..15 - Three-digit currency code of the numerical ISO currency code - amountISOCode, priceISOCode
            else if (cKey is "3910" or "3911" or "3912" or "3913" or "3914" or "3915" or "3916" or "3917" or "3918" or "3919"
                or "3930" or "3931" or "3932" or "3933" or "3934" or "3935" or "3936" or "3937" or "3938" or "3939")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorLengthBetweenDigits_Text, 4, data.LengthMaximum)}";
                if (cValue.Length < 4 || cValue.Length > data.LengthMaximum || !ValueIsDigit(cValue) || !IsKnownISOCurrencyCode(cValue[..3]))
                {
                    return false;
                }
            }

            // BOOLEAN - 1 * 1 DIGIT - 0 / 1 - 0 = false, 1 = true - dangerousGoods, authToLeave, sigRequired
            else if (cKey is "4321" or "4322" or "4323" && cValue != "0" && cValue != "1")
            {
                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1ValueMustBe_Text, 0, 1)}";
                return false;
            }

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
            }

            // Validate the value against the regex pattern defined in the GS1AIData for the specific Application Identifier (AI)
            if (!Regex.IsMatch(cValue, data.Pattern))
            {
                cErrorMessage = CodeLang.ErrorGS1ValueContainsCharacterOrLengthInvalid_Text;
                return false;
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

            //// Check if the GS1 identifier has any application identifiers from the list 'listAllowedOnce' appearing more than once
            //if (!CountOccurrencesAppId(gs1Identifier))
            //{
            //    return false;
            //}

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
        /// Check if the provided country code is a valid ISO numeric 3 country code by searching in the predefined list of known ISO country codes
        /// </summary>
        /// <param name="cCountryCode"></param>
        /// <returns></returns>
        private static bool IsKnownISOCountryCodeNum3(string cCountryCode)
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
                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1CountryInvalid_Text, cCountryCode)}";
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in IsKnownISOCountryCode: {ex.Message}");
                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1CountryInvalid_Text, cCountryCode)}";
                return false;
            }
        }

        /// <summary>
        /// Check if the provided country code is a valid ISO numeric 3 country code by searching in the predefined list of known ISO country codes
        /// </summary>
        /// <param name="cCountryCode"></param>
        /// <returns></returns>
        private static bool IsKnownISOCountryCodeAlpha2(string cCountryCode)
        {
            try
            {
                for (int i = 0; i < ClassLoadDataFromFile._knownIsoCountryCodes.GetLength(0); i++)
                {
                    if (ClassLoadDataFromFile._knownIsoCountryCodes[i, 1] == cCountryCode)
                    {
                        return true;
                    }
                }

                // If the country code is not found, return false
                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1CountryInvalid_Text, cCountryCode)}";
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in IsKnownISOCountryCode: {ex.Message}");
                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1CountryInvalid_Text, cCountryCode)}";
                return false;
            }
        }

        /// <summary>
        /// Get the Alpha-3 code of the country for a Num-3 country code and return the value from the predefined list of known numeric country code
        /// </summary>
        /// <param name="cCountryCodeNum3"></param>
        /// <returns></returns>
        internal static string GetKnownISOCountryAlpha3(string cCountryCodeNum3)
        {
            try
            {
                for (int i = 0; i < ClassLoadDataFromFile._knownIsoCountryCodes.GetLength(0); i++)
                {
                    if (ClassLoadDataFromFile._knownIsoCountryCodes[i, 3] == cCountryCodeNum3)
                    {
                        return ClassLoadDataFromFile._knownIsoCountryCodes[i, 2];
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
                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1CurrencyInvalid_Text, cCurrencyCode)}";
                return false;
            }

            catch (Exception ex)
            {
                Debug.WriteLine($"Error in IsKnownISOCurrencyCode: {ex.Message}");
                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1CurrencyInvalid_Text, cCurrencyCode)}";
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

        ///// <summary>
        ///// Validates whether a string represents a date in the `yyMMdd` format using the invariant culture.
        ///// </summary>
        ///// <remarks>Parsing uses `DateTime.TryParseExact` with `DateTimeStyles.None`. When validation
        ///// fails, `cErrorMessage` is set to `CodeLang.ErrorGS1DateInvalid_Text`.</remarks>
        ///// <param name="input">Text to validate as a date in `yyMMdd` format.</param>
        ///// <param name="format">The date format to validate against.</param>
        ///// <returns>`true` if `input` is a valid date in `yyMMdd` format; otherwise, `false`.</returns>
        //private static bool IsDate(string input, string format)
        //{
        //    if (string.IsNullOrWhiteSpace(input))
        //    {
        //        return false;
        //    }

        //    // Try parsing with exact format "yyMMdd"
        //    bool bIsValid = DateTime.TryParseExact(
        //        input,
        //        format,
        //        CultureInfo.InvariantCulture,
        //        DateTimeStyles.None,
        //        out _ // discard parsed DateTime
        //    );

        //    if (!bIsValid)
        //    {
        //        cErrorMessage = CodeLang.ErrorGS1DateInvalid_Text;
        //    }

        //    return bIsValid;
        //}

        ///// <summary>
        ///// Validate if a string is a time in the specified format
        ///// </summary>
        ///// <param name="input"></param>
        ///// <param name="format"></param>
        ///// <returns></returns>
        //private static bool IsTime(string input, string format)
        //{
        //    if (string.IsNullOrWhiteSpace(input))
        //    {
        //        return false;
        //    }

        //    // Try parsing with exact format "HHmm"
        //    bool bIsValid = DateTime.TryParseExact(
        //        input,
        //        format,
        //        CultureInfo.InvariantCulture,
        //        DateTimeStyles.None,
        //        out _ // discard parsed DateTime
        //    );

        //    if (!bIsValid)
        //    {
        //        cErrorMessage = CodeLang.ErrorGS1TimeInvalid_Text;
        //    }

        //    return bIsValid;
        //}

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
        private static bool HasInvalidApplicationIdentifier(List<string>? listInvalidAppId, string gs1Identifier, string key)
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
        private static bool HasMandatoryApplicationIdentifierAND(List<string>? listMandatoryAppIdAND, string gs1Identifier)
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
        private static bool HasMandatoryApplicationIdentifierOR(List<string>? listMandatoryAppIdOR, string gs1Identifier)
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
        private static bool HasMandatoryApplicationIdentifierXOR(List<string>? listMandatoryAppIdXOR, string gs1Identifier)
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

        ///// <summary>
        ///// Check if the GS1 identifier has any application identifiers from the list 'listAllowedOnce' appearing more than once
        ///// </summary>
        ///// <param name="gs1Identifier"></param>
        ///// <returns></returns>
        //private static bool CountOccurrencesAppId(string gs1Identifier)
        //{
        //    foreach (string appId in listAllowedOnce)
        //    {
        //        if (gs1Identifier.Contains(appId))
        //        {
        //            int count = 0;
        //            int minIndex = gs1Identifier.IndexOf(appId, StringComparison.OrdinalIgnoreCase);

        //            while (minIndex != -1)
        //            {
        //                count++;
        //                minIndex = gs1Identifier.IndexOf(appId, minIndex + appId.Length, StringComparison.OrdinalIgnoreCase);
        //            }

        //            if (count > 1)
        //            {
        //                cErrorMessage = $"{string.Format(CodeLang.ErrorGS1AppIDAllowedOnce_Text, $"{appId}n)")}";
        //                return false;
        //            }
        //        }
        //    }

        //    return true;
        //}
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
3112:   (01)123(3112)222 = (01)00000000000123(3112)000222 is valid - (3112)0002223 is invalid
8001:   (01)00000000000123(8001)12345678901294 is valid - (8001)12345678901284 is invalid
8003:   (8003)09520123456788ABC is valid - (8003)9520123456789ABC is invalid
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