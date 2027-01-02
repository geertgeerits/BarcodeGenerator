namespace BarcodeGenerator
{
    // Using a class for GS1 AI data because the type contains nested GS1AIData values.
    // https://ref.gs1.org/ai/ - https://github.com/gs1/gs1-syntax-dictionary
    internal sealed class GS1AIData
    {
        internal required string Ai { get; init; }
        internal required string Description { get; init; }  // When the application language is set to a different language during runtime, the description language changes only after a complete restart of the application.
        internal required string Title { get; init; }
        internal required string Format { get; init; }
        internal required string Pattern { get; init; }
        internal bool CheckDigit { get; init; }
        internal int LengthMaximum { get; init; }
        internal string? Mandatory { get; init; }
        internal string? Invalid { get; init; }
        internal bool PrimaryKey { get; init; }
        internal string? Qualifiers { get; init; }
        internal bool DataAttribute { get; init; }
        internal List<string>? ListMandatoryAppIdAND { get; init; }
        internal List<string>? ListMandatoryAppIdOR { get; init; }
        internal List<string>? ListMandatoryAppIdXOR { get; init; }
        internal List<string>? ListInvalidAppId { get; init; }

        // Add GS1 AI data here - Not all of the data must be added to the GS1AIData struct type
        internal static GS1AIData Ai_00 { get; } = new()
        {
            Ai = "00",
            Description = GS1AppIdLang._00,     // Serial Shipping Container Code
            Title = "SSCC",
            Format = "N18",
            Pattern = @"\d{18}",
            CheckDigit = true,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_01 { get; } = new()
        {
            Ai = "01",
            Description = GS1AppIdLang._01,     // Global Trade Item Number
            Title = "GTIN",
            Format = "N14",
            Pattern = @"\d{14}",
            CheckDigit = true,
            Invalid = "02 OR 255 OR 37",
            PrimaryKey = true,
            Qualifiers = "(22 AND 10 AND 21) OR (235)",
            DataAttribute = true,
            ListInvalidAppId = ["(02)", "(255)", "(37)"]
        };

        internal static GS1AIData Ai_02 { get; } = new()
        {
            Ai = "02",
            Description = GS1AppIdLang._02,     // Identification of trade items contained in a logistic unit
            Title = "CONTENT",
            Format = "N14",
            Pattern = @"\d{14}",
            CheckDigit = true,
            Mandatory = "37",
            Invalid = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(37)"],
            ListInvalidAppId = ["(01)"]
        };

        internal static GS1AIData Ai_10 { get; } = new()
        {
            Ai = "10",
            Description = GS1AppIdLang._10,     // Batch or lot number
            Title = "BATCH/LOT",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_11 { get; } = new()
        {
            Ai = "11",
            Description = GS1AppIdLang._11,     // Production date (YYMMDD)
            Title = "PROD DATE",
            Format = "N6",
            Pattern = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_12 = new()
        {
            Ai = "12",
            Description = GS1AppIdLang._12,     // Due date for amount on payment slip (YYMMDD)
            Title = "DUE DATE",
            Format = "N6",
            Pattern = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "8020",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)"]
        };

        internal static GS1AIData Ai_13 { get; } = new()
        {
            Ai = "13",
            Description = GS1AppIdLang._13,     // Packaging date (YYMMDD)
            Title = "PACK DATE",
            Format = "N6",
            Pattern = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_15 { get; } = new()
        {
            Ai = "15",
            Description = GS1AppIdLang._15,     // Best before date (YYMMDD)
            Title = "BEST BEFORE or BEST BY",
            Format = "N6",
            Pattern = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_16 { get; } = new()
        {
            Ai = "16",
            Description = GS1AppIdLang._16,     // Sell by date (YYMMDD)
            Title = "SELL BY",
            Format = "N6",
            Pattern = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_17 { get; } = new()
        {
            Ai = "17",
            Description = GS1AppIdLang._17,     // Expiration date (YYMMDD)
            Title = "USE BY or EXPIRY",
            Format = "N6",
            Pattern = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 255, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(255)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_20 { get; } = new()
        {
            Ai = "20",
            Description = GS1AppIdLang._20,     // Internal product variant
            Title = "VARIANT",
            Format = "N2",
            Pattern = @"(\d{2})",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_21 { get; } = new()
        {
            Ai = "21",
            Description = GS1AppIdLang._21,     // Serial number
            Title = "SERIAL",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "oneOf(01, 8006)",
            Invalid = "235",
            ListMandatoryAppIdXOR = ["(01)", "(8006)"],
            ListInvalidAppId = ["(235)"]
        };

        internal static GS1AIData Ai_22 { get; } = new()
        {
            Ai = "22",
            Description = GS1AppIdLang._22,     // Consumer product variant
            Title = "CPV",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_30 { get; } = new()
        {
            Ai = "30",
            Description = GS1AppIdLang._30,     // Variable count of items (variable measure trade item)
            Title = "VAR. COUNT",
            Format = "N..8",
            Pattern = @"(\d{0,8})",
            LengthMaximum = 8,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_37 { get; } = new()
        {
            Ai = "37",
            Description = GS1AppIdLang._37,     // Count of trade items or trade item pieces contained in a logistic unit
            Title = "COUNT",
            Format = "N..8",
            Pattern = @"(\d{1,8})",
            LengthMaximum = 8,
            Mandatory = "oneOf((00 AND 02), (00 AND 8026))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"],
            ListMandatoryAppIdXOR = ["(02)", "(8026)"]
        };

        internal static GS1AIData Ai_90 { get; } = new()
        {
            Ai = "90",
            Description = GS1AppIdLang._90,     // Information mutually agreed between trading partners
            Title = "INTERNAL",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            DataAttribute = true
        };

        internal static GS1AIData Ai_91 { get; } = new()
        {
            Ai = "91",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_92 { get; } = new()
        {
            Ai = "92",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_93 { get; } = new()
        {
            Ai = "93",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_94 { get; } = new()
        {
            Ai = "94",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_95 { get; } = new()
        {
            Ai = "95",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_96 { get; } = new()
        {
            Ai = "96",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_97 { get; } = new()
        {
            Ai = "97",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_98 { get; } = new()
        {
            Ai = "98",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_99 { get; } = new()
        {
            Ai = "99",
            Description = GS1AppIdLang._91,     // Company internal information
            Title = "INTERNAL",
            Format = "X..90",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,90})",
            LengthMaximum = 90,
            DataAttribute = true
        };

        internal static GS1AIData Ai_235 { get; } = new()
        {
            Ai = "235",
            Description = GS1AppIdLang._235,     // Third Party Controlled, Serialised Extension of Global Trade Item Number
            Title = "TPX",
            Format = "X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,28})",
            LengthMaximum = 28,
            Mandatory = "01",
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_240 { get; } = new()
        {
            Ai = "240",
            Description = GS1AppIdLang._240,     // Additional product identification assigned by the manufacturer
            Title = "ADDITIONAL ID",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_241 { get; } = new()
        {
            Ai = "241",
            Description = GS1AppIdLang._241,     // Customer part number
            Title = "CUST. PART No.",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_242 { get; } = new()
        {
            Ai = "242",
            Description = GS1AppIdLang._242,     // Made-to-Order variation number
            Title = "MTO VARIANT",
            Format = "N..6",
            Pattern = @"(\d{1,6})",
            LengthMaximum = 6,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_243 { get; } = new()
        {
            Ai = "243",
            Description = GS1AppIdLang._243,     // Packaging component number
            Title = "PCN",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_250 { get; } = new()
        {
            Ai = "250",
            Description = GS1AppIdLang._250,     // Secondary serial number
            Title = "SECONDARY SERIAL",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf((01 AND 21), (8006 AND 21))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(21)"],
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_251 { get; } = new()
        {
            Ai = "251",
            Description = GS1AppIdLang._251,     // Reference to source entity
            Title = "REF. TO SOURCE",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_253 { get; } = new()
        {
            Ai = "253",
            Description = GS1AppIdLang._253,     // Global Document Type Identifier
            Title = "GDTI",
            Format = "N13[+X..17]",
            Pattern = @"(\d{13})([!%-?A-Z_a-z\x22]{0,17})",
            CheckDigit = true,
            LengthMaximum = 30,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_254 { get; } = new()
        {
            Ai = "254",
            Description = GS1AppIdLang._254,     // Global Location Number extension component
            Title = "GLN EXTENSION COMPONENT",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "414",
            ListMandatoryAppIdAND = ["(414)"]
        };

        internal static GS1AIData Ai_255 { get; } = new()
        {
            Ai = "255",
            Description = GS1AppIdLang._255,     // Global Coupon Number
            Title = "GCN",
            Format = "N13[+N..12]",
            Pattern = @"(\d{13})(\d{0,12})",
            CheckDigit = true,
            LengthMaximum = 25,
            Invalid = "01 OR 02 OR 415 OR 8006 OR 8020 OR 8026",
            PrimaryKey = true,
            DataAttribute = true,
            ListInvalidAppId = ["(01)", "(02)", "(415)", "(8006)", "(8020)", "(8026)"]
        };

        internal static GS1AIData Ai_400 { get; } = new()
        {
            Ai = "400",
            Description = GS1AppIdLang._400,     // Customer purchase order number
            Title = "ORDER NUMBER",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            DataAttribute = true
        };

        internal static GS1AIData Ai_401 { get; } = new()
        {
            Ai = "401",
            Description = GS1AppIdLang._401,     // Global Identification Number for Consignment
            Title = "GINC",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_402 { get; } = new()
        {
            Ai = "402",
            Description = GS1AppIdLang._402,     // Global Shipment Identification Number
            Title = "GSIN",
            Format = "N17",
            Pattern = @"(\d{17})",
            CheckDigit = true,
            LengthMaximum = 17,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_403 { get; } = new()
        {
            Ai = "403",
            Description = GS1AppIdLang._403,     // Routing code
            Title = "ROUTE",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_410 { get; } = new()
        {
            Ai = "410",
            Description = GS1AppIdLang._410,     // Ship to / Deliver to Global Location Number
            Title = "SHIP TO LOC",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_411 { get; } = new()
        {
            Ai = "411",
            Description = GS1AppIdLang._411,     // Bill to / Invoice to Global Location Number
            Title = "BILL TO",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_412 { get; } = new()
        {
            Ai = "412",
            Description = GS1AppIdLang._412,     // Purchased from Global Location Number
            Title = "PURCHASE FROM",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_413 { get; } = new()
        {
            Ai = "413",
            Description = GS1AppIdLang._413,     // Ship for / Deliver for Global Location Number
            Title = "SHIP FOR LOC",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_414 { get; } = new()
        {
            Ai = "414",
            Description = GS1AppIdLang._414,     // Identification of a physical location - Global Location Number
            Title = "LOC No.",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            PrimaryKey = true,
            Qualifiers = "(254) OR (7040)",
            DataAttribute = true
        };

        internal static GS1AIData Ai_415 { get; } = new()
        {
            Ai = "415",
            Description = GS1AppIdLang._415,     // Global Location Number of the invoicing party
            Title = "PAY TO",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            Mandatory = "8020",
            PrimaryKey = true,
            Qualifiers = "8020",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)"]
        };

        internal static GS1AIData Ai_416 { get; } = new()
        {
            Ai = "416",
            Description = GS1AppIdLang._416,     // Global Location Number of the production or service location
            Title = "PROD/SERV LOC",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_417 { get; } = new()
        {
            Ai = "417",
            Description = GS1AppIdLang._417,     // Party Global Location Number
            Title = "PARTY",
            Format = "N13",
            Pattern = @"(\d{13})",
            CheckDigit = true,
            PrimaryKey = true,
            Qualifiers = "7040",
            DataAttribute = true
        };

        internal static GS1AIData Ai_420 { get; } = new()
        {
            Ai = "420",
            Description = GS1AppIdLang._420,     // Ship to / Deliver to postal code within a single postal authority
            Title = "SHIP TO POST",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Invalid = "421",
            DataAttribute = true,
            ListInvalidAppId = ["(421)"]
        };

        internal static GS1AIData Ai_421 { get; } = new()
        {
            Ai = "421",
            Description = GS1AppIdLang._421,     // Ship to / Deliver to postal code with ISO country code
            Title = "SHIP TO POST",
            Format = "N3+X..9",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,9})",
            LengthMaximum = 12,
            Invalid = "4307",
            DataAttribute = true,
            ListInvalidAppId = ["(4307)"]
        };


        internal static GS1AIData Ai_422 { get; } = new()
        {
            Ai = "422",
            Description = GS1AppIdLang._422,     // Country of origin of a trade item
            Title = "BILL TO POST",
            Format = "N3",
            Pattern = @"(\d{3})",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_423 { get; } = new()
        {
            Ai = "423",
            Description = GS1AppIdLang._423,     // Country of initial processing
            Title = "COUNTRY - INITIAL PROCESS",
            Format = "N3+N..12",
            Pattern = @"((?:\d{3}){1,5})",
            LengthMaximum = 15,
            Mandatory = "oneOf(01, 02)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_424 { get; } = new()
        {
            Ai = "424",
            Description = GS1AppIdLang._424,     // Country of processing
            Title = "COUNTRY - PROCESS",
            Format = "N3",
            Pattern = @"(\d{3})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_425 { get; } = new()
        {
            Ai = "425",
            Description = GS1AppIdLang._425,     // Country of disassembly
            Title = "COUNTRY - DISASSEMBLY",
            Format = "N3+N..12",
            Pattern = @"((?:\d{3}){1,5})",
            LengthMaximum = 15,
            Mandatory = "oneOf(01, 02)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_426 { get; } = new()
        {
            Ai = "426",
            Description = GS1AppIdLang._426,     // Country covering full process chain
            Title = "COUNTRY - FULL PROCESS",
            Format = "N3",
            Pattern = @"(\d{3})",
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_427 { get; } = new()
        {
            Ai = "427",
            Description = GS1AppIdLang._427,     // Country subdivision of origin code for a trade item
            Title = "ORIGIN SUBDIVISION",
            Format = "X..3",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,3})",
            LengthMaximum = 3,
            Mandatory = "oneOf((422 AND 01), (422 AND 02))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(422)"],
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_710 { get; } = new()
        {
            Ai = "710",
            Description = GS1AppIdLang._710,     // National Healthcare Reimbursement Number - Germany PZN
            Title = "NHRN PZN",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_711 { get; } = new()
        {
            Ai = "711",
            Description = GS1AppIdLang._711,     // National Healthcare Reimbursement Number - France CIP
            Title = "NHRN CIP",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_712 { get; } = new()
        {
            Ai = "712",
            Description = GS1AppIdLang._712,     // National Healthcare Reimbursement Number - Spain CN
            Title = "NHRN CN",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_713 { get; } = new()
        {
            Ai = "713",
            Description = GS1AppIdLang._713,     // National Healthcare Reimbursement Number - Brasil DRN
            Title = "NHRN DRN",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_714 { get; } = new()
        {
            Ai = "714",
            Description = GS1AppIdLang._714,     // National Healthcare Reimbursement Number - Portugal AIM
            Title = "NHRN AIC",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_715 { get; } = new()
        {
            Ai = "715",
            Description = GS1AppIdLang._715,     // National Healthcare Reimbursement Number - United States of America NDC
            Title = "NHRN NDC",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_716 { get; } = new()
        {
            Ai = "716",
            Description = GS1AppIdLang._716,     // National Healthcare Reimbursement Number - Italy AIC
            Title = "NHRN AIC",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_717 { get; } = new()
        {
            Ai = "717",
            Description = GS1AppIdLang._717,     // National Healtcare Reimbursement Number – Costa Rica Sanitary Register Number
            Title = "NHRN SRN",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_3100 { get; } = new()
        {
            Ai = "3100",
            Description = GS1AppIdLang._3100,     // Net weight, kilograms (variable measure trade item)
            Title = "NET WEIGHT (kg)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3100 OR 3101 OR 3102 OR 3103 OR 3104 OR 3105",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3100)", "(3101)", "(3102)", "(3103)", "(3104)", "(3105)"]
        };

        internal static GS1AIData Ai_3110 { get; } = new()
        {
            Ai = "3110",
            Description = GS1AppIdLang._3110,     // Length or first dimension, metres (variable measure trade item)
            Title = "LENGTH (m)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3110 OR 3111 OR 3112 OR 3113 OR 3114 OR 3115",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)"]
        };

        internal static GS1AIData Ai_3120 { get; } = new()
        {
            Ai = "3120",
            Description = GS1AppIdLang._3120,     // Width, diameter, or second dimension, metres (variable measure trade item)
            Title = "WIDTH (m)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3120 OR 3121 OR 3122 OR 3123 OR 3124 OR 3125",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)"]
        };

        internal static GS1AIData Ai_3130 { get; } = new()
        {
            Ai = "3130",
            Description = GS1AppIdLang._3130,     // Depth, thickness, height, or third dimension, metres (variable measure trade item)
            Title = "HEIGHT (m)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3130 OR 3131 OR 3132 OR 3133 OR 3134 OR 3135",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)"]
        };

        internal static GS1AIData Ai_3140 { get; } = new()
        {
            Ai = "3140",
            Description = GS1AppIdLang._3140,     // Area, square metres (variable measure trade item)
            Title = "AREA (m²)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3140 OR 3141 OR 3142 OR 3143 OR 3144 OR 3145",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)"]
        };

        internal static GS1AIData Ai_3150 { get; } = new()
        {
            Ai = "3150",
            Description = GS1AppIdLang._3150,     // Net volume, litres (variable measure trade item)
            Title = "NET VOLUME (l)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3150 OR 3151 OR 3152 OR 3153 OR 3154 OR 3155",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)"]
        };

        internal static GS1AIData Ai_3160 { get; } = new()
        {
            Ai = "3160",
            Description = GS1AppIdLang._3160,     // Net volume, cubic metres (variable measure trade item)
            Title = "NET VOLUME (m³)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3160 OR 3161 OR 3162 OR 3163 OR 3164 OR 3165",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)"]
        };

        internal static GS1AIData Ai_3200 { get; } = new()
        {
            Ai = "3200",
            Description = GS1AppIdLang._3200,     // Net weight, pounds (variable measure trade item)
            Title = "NET WEIGHT (lb)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3200 OR 3201 OR 3202 OR 3203 OR 3204 OR 3205",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)"]
        };

        internal static GS1AIData Ai_3210 { get; } = new()
        {
            Ai = "3210",
            Description = GS1AppIdLang._3210,     // Length or first dimension, inches (variable measure trade item)
            Title = "LENGTH (in)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3210 OR 3211 OR 3212 OR 3213 OR 3214 OR 3215",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)"]
        };

        internal static GS1AIData Ai_3220 { get; } = new()
        {
            Ai = "3220",
            Description = GS1AppIdLang._3220,     // Length or first dimension, feet (variable measure trade item)
            Title = "LENGTH (ft)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3220 OR 3221 OR 3222 OR 3223 OR 3224 OR 3225",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)"]
        };

        internal static GS1AIData Ai_3230 { get; } = new()
        {
            Ai = "3230",
            Description = GS1AppIdLang._3230,     // Length or first dimension, yards (variable measure trade item)
            Title = "LENGTH (yd)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3230 OR 3231 OR 3232 OR 3233 OR 3234 OR 3235",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)"]
        };

        internal static GS1AIData Ai_3240 { get; } = new()
        {
            Ai = "3240",
            Description = GS1AppIdLang._3240,     // Width, diameter, or second dimension, inches (variable measure trade item)
            Title = "WIDTH (in)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3240 OR 3241 OR 3242 OR 3243 OR 3244 OR 3245",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)"]
        };

        internal static GS1AIData Ai_3250 { get; } = new()
        {
            Ai = "3250",
            Description = GS1AppIdLang._3250,     // Width, diameter, or second dimension, feet (variable measure trade item)
            Title = "WIDTH (ft)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3250 OR 3251 OR 3252 OR 3253 OR 3254 OR 3255",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)"]
        };

        internal static GS1AIData Ai_3260 { get; } = new()
        {
            Ai = "3260",
            Description = GS1AppIdLang._3260,     // Width, diameter, or second dimension, yards (variable measure trade item)
            Title = "WIDTH (yd)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3260 OR 3261 OR 3262 OR 3263 OR 3264 OR 3265",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)"]
        };

        internal static GS1AIData Ai_3270 { get; } = new()
        {
            Ai = "3270",
            Description = GS1AppIdLang._3270,     // Depth, thickness, height, or third dimension, inches (variable measure trade item)
            Title = "HEIGHT (in)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3270 OR 3271 OR 3272 OR 3273 OR 3274 OR 3275",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)"]
        };

        internal static GS1AIData Ai_3280 { get; } = new()
        {
            Ai = "3280",
            Description = GS1AppIdLang._3280,     // Depth, thickness, height, or third dimension, feet (variable measure trade item)
            Title = "HEIGHT (ft)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3280 OR 3281 OR 3282 OR 3283 OR 3284 OR 3285",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)"]
        };

        internal static GS1AIData Ai_3290 { get; } = new()
        {
            Ai = "3290",
            Description = GS1AppIdLang._3290,     // Depth, thickness, height, or third dimension, yards (variable measure trade item)
            Title = "HEIGHT (yd)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3290 OR 3291 OR 3292 OR 3293 OR 3294 OR 3295",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)"]
        };

        internal static GS1AIData Ai_3300 { get; } = new()
        {
            Ai = "3300",
            Description = GS1AppIdLang._3300,     // Logistic weight, kilograms
            Title = "GROSS WEIGHT (kg)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3300 OR 3301 OR 3302 OR 3303 OR 3304 OR 3305",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)"]
        };

        internal static GS1AIData Ai_3310 { get; } = new()
        {
            Ai = "3310",
            Description = GS1AppIdLang._3310,     // Length or first dimension, metres
            Title = "LENGTH (m), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3310 OR 3311 OR 3312 OR 3313 OR 3314 OR 3315",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)"]
        };

        internal static GS1AIData Ai_3320 { get; } = new()
        {
            Ai = "3320",
            Description = GS1AppIdLang._3320,     // Width, diameter, or second dimension, metres
            Title = "WIDTH (m), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3320 OR 3321 OR 3322 OR 3323 OR 3324 OR 3325",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)"]
        };

        internal static GS1AIData Ai_3330 { get; } = new()
        {
            Ai = "3330",
            Description = GS1AppIdLang._3330,     // Depth, thickness, height, or third dimension, metres
            Title = "HEIGHT (m), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3330 OR 3331 OR 3332 OR 3333 OR 3334 OR 3335",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)"]
        };

        internal static GS1AIData Ai_3340 { get; } = new()
        {
            Ai = "3340",
            Description = GS1AppIdLang._3340,     // Area, square metres
            Title = "AREA (m2), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3340 OR 3341 OR 3342 OR 3343 OR 3344 OR 3345",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)"]
        };

        internal static GS1AIData Ai_3350 { get; } = new()
        {
            Ai = "3350",
            Description = GS1AppIdLang._3350,     // Logistic volume, litres
            Title = "VOLUME (l), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3350 OR 3351 OR 3352 OR 3353 OR 3354 OR 3355",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)"]
        };

        internal static GS1AIData Ai_3360 { get; } = new()
        {
            Ai = "3360",
            Description = GS1AppIdLang._3360,     // Logistic volume, cubic metres
            Title = "VOLUME (m3), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3360 OR 3361 OR 3362 OR 3363 OR 3364 OR 3365",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)"]
        };

        internal static GS1AIData Ai_3370 { get; } = new()
        {
            Ai = "3370",
            Description = GS1AppIdLang._3370,     // Kilograms per square metre
            Title = "KG PER m²",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "01",
            Invalid = "3370 OR 3371 OR 3372 OR 3373 OR 3374 OR 3375",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListInvalidAppId = ["(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)"]
        };

        internal static GS1AIData Ai_3400 { get; } = new()
        {
            Ai = "3400",
            Description = GS1AppIdLang._3400,     // Logistic weight, pounds
            Title = "GROSS WEIGHT (lb)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3400 OR 3401 OR 3402 OR 3403 OR 3404 OR 3405",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)"]
        };

        internal static GS1AIData Ai_3410 { get; } = new()
        {
            Ai = "3410",
            Description = GS1AppIdLang._3410,     // Length or first dimension, inches
            Title = "LENGTH (in), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3410 OR 3411 OR 3412 OR 3413 OR 3414 OR 3415",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)"]
        };

        internal static GS1AIData Ai_3420 { get; } = new()
        {
            Ai = "3420",
            Description = GS1AppIdLang._3420,     // Length or first dimension, feet
            Title = "LENGTH (ft), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3420 OR 3421 OR 3422 OR 3423 OR 3424 OR 3425",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)"]
        };

        internal static GS1AIData Ai_3430 { get; } = new()
        {
            Ai = "3430",
            Description = GS1AppIdLang._3430,     // Length or first dimension, yards
            Title = "LENGTH (yd), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3430 OR 3431 OR 3432 OR 3433 OR 3434 OR 3435",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)"]
        };

        internal static GS1AIData Ai_3440 { get; } = new()
        {
            Ai = "3440",
            Description = GS1AppIdLang._3440,     // Width, diameter, or second dimension, inches
            Title = "WIDTH (in), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3440 OR 3441 OR 3442 OR 3443 OR 3444 OR 3445",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)"]
        };

        internal static GS1AIData Ai_3450 { get; } = new()
        {
            Ai = "3450",
            Description = GS1AppIdLang._3450,     // Width, diameter, or second dimension, feet
            Title = "WIDTH (ft), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3450 OR 3451 OR 3452 OR 3453 OR 3454 OR 3455",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)"]
        };

        internal static GS1AIData Ai_3460 { get; } = new()
        {
            Ai = "3460",
            Description = GS1AppIdLang._3460,     // Width, diameter, or second dimension, yard
            Title = "WIDTH (yd), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3460 OR 3461 OR 3462 OR 3463 OR 3464 OR 3465",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)"]
        };

        internal static GS1AIData Ai_3470 { get; } = new()
        {
            Ai = "3470",
            Description = GS1AppIdLang._3470,     // Depth, thickness, height, or third dimension, inches
            Title = "HEIGHT (in), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3470 OR 3471 OR 3472 OR 3473 OR 3474 OR 3475",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)"]
        };

        internal static GS1AIData Ai_3480 { get; } = new()
        {
            Ai = "3480",
            Description = GS1AppIdLang._3480,     // Depth, thickness, height, or third dimension, feet
            Title = "HEIGHT (ft), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3480 OR 3481 OR 3482 OR 3483 OR 3484 OR 3485",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)"]
        };

        internal static GS1AIData Ai_3490 { get; } = new()
        {
            Ai = "3490",
            Description = GS1AppIdLang._3490,     // Depth, thickness, height, or third dimension, yards
            Title = "HEIGHT (yd), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3490 OR 3491 OR 3492 OR 3493 OR 3494 OR 3495",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)"]
        };

        internal static GS1AIData Ai_3500 { get; } = new()
        {
            Ai = "3500",
            Description = GS1AppIdLang._3500,     // Area, square inches (variable measure trade item)
            Title = "AREA (in²)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3500 OR 3501 OR 3502 OR 3503 OR 3504 OR 3505",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)"]
        };

        internal static GS1AIData Ai_3510 { get; } = new()
        {
            Ai = "3510",
            Description = GS1AppIdLang._3510,     // Area, square feet (variable measure trade item)
            Title = "AREA (ft²)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3510 OR 3511 OR 3512 OR 3513 OR 3514 OR 3515",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)"]
        };

        internal static GS1AIData Ai_3520 { get; } = new()
        {
            Ai = "3520",
            Description = GS1AppIdLang._3520,     // Area, square yards (variable measure trade item)
            Title = "AREA (yd²)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3520 OR 3521 OR 3522 OR 3523 OR 3524 OR 3525",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)"]
        };

        internal static GS1AIData Ai_3530 { get; } = new()
        {
            Ai = "3530",
            Description = GS1AppIdLang._3530,     // Area, square inches (variable measure trade item)
            Title = "AREA (in²), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3530 OR 3531 OR 3532 OR 3533 OR 3534 OR 3535",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)"]
        };

        internal static GS1AIData Ai_3540 { get; } = new()
        {
            Ai = "3540",
            Description = GS1AppIdLang._3540,     // Area, square feet (variable measure trade item)
            Title = "AREA (ft²), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3540 OR 3541 OR 3542 OR 3543 OR 3544 OR 3545",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)"]
        };

        internal static GS1AIData Ai_3550 { get; } = new()
        {
            Ai = "3550",
            Description = GS1AppIdLang._3550,     // Area, square yards (variable measure trade item)
            Title = "AREA (yd²), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3550 OR 3551 OR 3552 OR 3553 OR 3554 OR 3555",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)"]
        };

        internal static GS1AIData Ai_3560 { get; } = new()
        {
            Ai = "3560",
            Description = GS1AppIdLang._3560,     // Net weight, troy ounces (variable measure trade item)
            Title = "NET WEIGHT (troy oz)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3560 OR 3561 OR 3562 OR 3563 OR 3564 OR 3565",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)"]
        };

        internal static GS1AIData Ai_3570 { get; } = new()
        {
            Ai = "3570",
            Description = GS1AppIdLang._3570,     // Net weight (or volume), ounces (variable measure trade item)
            Title = "NET VOLUME (oz)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3570 OR 3571 OR 3572 OR 3573 OR 3574 OR 3575",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)"]
        };

        internal static GS1AIData Ai_3600 { get; } = new()
        {
            Ai = "3600",
            Description = GS1AppIdLang._3600,     // Net volume, quarts (variable measure trade item)
            Title = "NET VOLUME (qt)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3600 OR 3601 OR 3602 OR 3603 OR 3604 OR 3605",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)"]
        };

        internal static GS1AIData Ai_3610 { get; } = new()
        {
            Ai = "3610",
            Description = GS1AppIdLang._3610,     // Net volume, gallons U.S. (variable measure trade item)
            Title = "NET VOLUME (gal.)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3610 OR 3611 OR 3612 OR 3613 OR 3614 OR 3615",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)"]
        };

        internal static GS1AIData Ai_3620 { get; } = new()
        {
            Ai = "3620",
            Description = GS1AppIdLang._3620,     // Logistic volume, quarts
            Title = "VOLUME (qt), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3620 OR 3621 OR 3622 OR 3623 OR 3624 OR 3625",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)"]
        };

        internal static GS1AIData Ai_3630 { get; } = new()
        {
            Ai = "3630",
            Description = GS1AppIdLang._3630,     // Logistic volume, gallons U.S.
            Title = "VOLUME (gal.), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3630 OR 3631 OR 3632 OR 3633 OR 3634 OR 3635",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)"]
        };

        internal static GS1AIData Ai_3640 { get; } = new()
        {
            Ai = "3640",
            Description = GS1AppIdLang._3640,     // Net volume, cubic inches (variable measure trade item)
            Title = "NET VOLUME (in³)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3640 OR 3641 OR 3642 OR 3643 OR 3644 OR 3645",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)"]
        };

        internal static GS1AIData Ai_3650 { get; } = new()
        {
            Ai = "3650",
            Description = GS1AppIdLang._3650,     // Net volume, cubic feet (variable measure trade item)
            Title = "NET VOLUME (ft³)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3650 OR 3651 OR 3652 OR 3653 OR 3654 OR 3655",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)"]
        };

        internal static GS1AIData Ai_3660 { get; } = new()
        {
            Ai = "3660",
            Description = GS1AppIdLang._3660,     // Net volume, cubic yards (variable measure trade item)
            Title = "NET VOLUME (yd³)",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3660 OR 3661 OR 3662 OR 3663 OR 3664 OR 3665",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)"]
        };

        internal static GS1AIData Ai_3670 { get; } = new()
        {
            Ai = "3670",
            Description = GS1AppIdLang._3670,     // Logistic volume, cubic inches
            Title = "VOLUME (in³), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3670 OR 3671 OR 3672 OR 3673 OR 3674 OR 3675",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)"]
        };

        internal static GS1AIData Ai_3680 { get; } = new()
        {
            Ai = "3680",
            Description = GS1AppIdLang._3680,     // Logistic volume, cubic feet
            Title = "VOLUME (ft³), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3680 OR 3681 OR 3682 OR 3683 OR 3684 OR 3685",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)"]
        };

        internal static GS1AIData Ai_3690 { get; } = new()
        {
            Ai = "3690",
            Description = GS1AppIdLang._3690,     // Logistic volume, cubic yards
            Title = "VOLUME (yd³), log",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3690 OR 3691 OR 3692 OR 3693 OR 3694 OR 3695",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)"]
        };

        internal static GS1AIData Ai_3900 { get; } = new()
        {
            Ai = "3900",
            Description = GS1AppIdLang._3900,     // Amount payable or coupon value - Single monetary area
            Title = "AMOUNT",
            Format = "N..15",
            Pattern = @"(\d{1,15})",
            LengthMaximum = 15,
            Mandatory = "oneOf(255, 8020)",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };
                
        internal static GS1AIData Ai_3910 { get; } = new()
        {
            Ai = "3910",
            Description = GS1AppIdLang._3910,     // Amount payable and ISO currency code
            Title = "AMOUNT",
            Format = "N3+N..15",
            Pattern = @"(\d{3})(\d{1,15})",
            LengthMaximum = 18,
            Mandatory = "8020",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3920 { get; } = new()
        {
            Ai = "3920",
            Description = GS1AppIdLang._3920,     // Amount payable for a variable measure trade item – Single monetary area
            Title = "PRICE",
            Format = "N..15",
            Pattern = @"(\d{1,15})",
            LengthMaximum = 15,
            Mandatory = "oneOf(01, 30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",     // 395n ?
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3930 { get; } = new()
        {
            Ai = "3930",
            Description = GS1AppIdLang._3930,     // Amount payable for a variable measure trade item and ISO currency code
            Title = "PRICE",
            Format = "N3+N..15",
            Pattern = @"(\d{3})(\d{1,15})",
            LengthMaximum = 18,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3940 { get; } = new()
        {
            Ai = "3940",
            Description = GS1AppIdLang._3940,     // Percentage discount of a coupon
            Title = "PRCNT OFF",
            Format = "N4",
            Pattern = @"(\d{4})",
            Mandatory = "255",
            Invalid = "(3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(255)"],
            ListInvalidAppId = ["(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3950 { get; } = new()
        {
            Ai = "3950",
            Description = GS1AppIdLang._3950,     // Amount Payable per unit of measure single monetary area (variable measure trade item)
            Title = "PRICE/UoM",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939) OR (3950-3955) OR 8005",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(8005)"]
        };

        internal static GS1AIData Ai_4300 { get; } = new()
        {
            Ai = "4300",
            Description = GS1AppIdLang._4300,     // Ship-to / Deliver-to Company name
            Title = "SHIP TO COMP",
            Format = "X..35",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            LengthMaximum = 35,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4301 { get; } = new()
        {
            Ai = "4301",
            Description = GS1AppIdLang._4301,     // Ship-to / Deliver-to contact name
            Title = "SHIP TO NAME",
            Format = "X..35",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            LengthMaximum = 35,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4302 { get; } = new()
        {
            Ai = "4302",
            Description = GS1AppIdLang._4302,     // Ship-to / Deliver-to address line 1
            Title = "SHIP TO ADD1",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4303 { get; } = new()
        {
            Ai = "4303",
            Description = GS1AppIdLang._4303,     // Ship-to / Deliver-to address line 2
            Title = "SHIP TO ADD2",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "4302",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(4302)"]
        };

        internal static GS1AIData Ai_4304 { get; } = new()
        {
            Ai = "4304",
            Description = GS1AppIdLang._4304,     // Ship-to / Deliver-to suburb
            Title = "SHIP TO SUB",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4305 { get; } = new()
        {
            Ai = "4305",
            Description = GS1AppIdLang._4305,     // Ship-to / Deliver-to locality
            Title = "SHIP TO LOC",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4306 { get; } = new()
        {
            Ai = "4306",
            Description = GS1AppIdLang._4306,     // Ship-to / Deliver-to region
            Title = "SHIP TO REG",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4307 { get; } = new()
        {
            Ai = "4307",
            Description = GS1AppIdLang._4307,     // Ship-to / Deliver-to country code
            Title = "SHIP TO COUNTRY",
            Format = "X2",
            Pattern = @"([A-Z0-9]{2})",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4308 { get; } = new()
        {
            Ai = "4308",
            Description = GS1AppIdLang._4308,     // Ship-to / Deliver-to telephone number
            Title = "SHIP TO PHONE",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4309 { get; } = new()
        {
            Ai = "4309",
            Description = GS1AppIdLang._4309,     // Ship-to / Deliver-to GEO location
            Title = "SHIP TO GEO",
            Format = "N20",
            Pattern = @"(\d{20})",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4310 { get; } = new()
        {
            Ai = "4310",
            Description = GS1AppIdLang._4310,     // Return-to company name
            Title = "RTN TO COMP",
            Format = "X..35",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            LengthMaximum = 35,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4311 { get; } = new()
        {
            Ai = "4311",
            Description = GS1AppIdLang._4311,     // Return-to contact
            Title = "RTN TO NAME",
            Format = "X..35",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            LengthMaximum = 35,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4312 { get; } = new()
        {
            Ai = "4312",
            Description = GS1AppIdLang._4312,     // Return-to address line 1
            Title = "RTN TO ADD1",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4313 { get; } = new()
        {
            Ai = "4313",
            Description = GS1AppIdLang._4313,     // Return-to address line 2
            Title = "RTN TO ADD2",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "4312",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(4312)"]
        };

        internal static GS1AIData Ai_4314 { get; } = new()
        {
            Ai = "4314",
            Description = GS1AppIdLang._4314,     // Return-to suburb
            Title = "RTN TO SUB",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4315 { get; } = new()
        {
            Ai = "4315",
            Description = GS1AppIdLang._4315,     // Return-to locality
            Title = "RTN TO LOC",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4316 { get; } = new()
        {
            Ai = "4316",
            Description = GS1AppIdLang._4316,     // Return-to region
            Title = "RTN TO REG",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4317 { get; } = new()
        {
            Ai = "4317",
            Description = GS1AppIdLang._4317,     // Return-to country code
            Title = "RTN TO COUNTRY",
            Format = "X2",
            Pattern = @"([A-Z0-9]{2})",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4318 { get; } = new()
        {
            Ai = "4318",
            Description = GS1AppIdLang._4318,     // Return-to postal code
            Title = "RTN TO POST",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4319 { get; } = new()
        {
            Ai = "4319",
            Description = GS1AppIdLang._4319,     // Return-to telephone number
            Title = "RTN TO PHONE",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4320 { get; } = new()
        {
            Ai = "4320",
            Description = GS1AppIdLang._4320,     // Service code description
            Title = "SRV DESCRIPTION",
            Format = "X..35",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            LengthMaximum = 35,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4321 { get; } = new()
        {
            Ai = "4321",
            Description = GS1AppIdLang._4321,     // Dangerous goods flag
            Title = "DANGEROUS GOODS",
            Format = "N1",
            Pattern = @"([01])",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4322 { get; } = new()
        {
            Ai = "4322",
            Description = GS1AppIdLang._4322,     // Authority to leave
            Title = "AUTH LEAVE",
            Format = "N1",
            Pattern = @"([01])",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4323 { get; } = new()
        {
            Ai = "4323",
            Description = GS1AppIdLang._4323,     // Signature required flag
            Title = "SIG REQUIRED",
            Format = "N1",
            Pattern = @"([01])",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4324 { get; } = new()
        {
            Ai = "4324",
            Description = GS1AppIdLang._4324,     // Not before delivery date time (YYMMDDhhmm)
            Title = "TEMP INDICATOR",
            Format = "N10",
            Pattern = @"(\d{10})",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4325 { get; } = new()
        {
            Ai = "4325",
            Description = GS1AppIdLang._4325,     // Not after delivery date time (YYMMDDhhmm)
            Title = "NAFT DEL DT",
            Format = "N10",
            Pattern = @"(\d{10})",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4326 { get; } = new()
        {
            Ai = "4326",
            Description = GS1AppIdLang._4326,     // Release date (YYMMDD)
            Title = "REL DATE",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4330 { get; } = new()
        {
            Ai = "4330",
            Description = GS1AppIdLang._4330,     // Maximum temperature in Fahrenheit
            Title = "MAX TEMP F",
            Format = "N6+[-]",
            Pattern = @"(\d{6}[-]?)",
            LengthMaximum = 7,
            Mandatory = "00",
            Invalid = "4331",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"],
            ListInvalidAppId = ["(4331)"]
        };

        internal static GS1AIData Ai_4331 { get; } = new()
        {
            Ai = "4331",
            Description = GS1AppIdLang._4331,     // Maximum temperature in Celsius
            Title = "MAX TEMP C",
            Format = "N6+[-]",
            Pattern = @"(\d{6}[-]?)",
            LengthMaximum = 7,
            Mandatory = "00",
            Invalid = "4330",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"],
            ListInvalidAppId = ["(4330)"]
        };

        internal static GS1AIData Ai_4332 { get; } = new()
        {
            Ai = "4332",
            Description = GS1AppIdLang._4332,     // Minimum temperature in Fahrenheit
            Title = "MIN TEMP F",
            Format = "N6+[-]",
            Pattern = @"(\d{6}[-]?)",
            LengthMaximum = 7,
            Mandatory = "00",
            Invalid = "4333",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"],
            ListInvalidAppId = ["(4333)"]
        };

        internal static GS1AIData Ai_4333 { get; } = new()
        {
            Ai = "4333",
            Description = GS1AppIdLang._4333,     // Minimum temperature in Celsius
            Title = "MIN TEMP C",
            Format = "N6+[-]",
            Pattern = @"(\d{6}[-]?)",
            LengthMaximum = 7,
            Mandatory = "00",
            Invalid = "4332",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"],
            ListInvalidAppId = ["(4332)"]
        };

        internal static GS1AIData Ai_7001 { get; } = new()
        {
            Ai = "7001",
            Description = GS1AppIdLang._7001,     // NATO Stock Number
            Title = "NSN",
            Format = "N13",
            Pattern = @"(\d{13})",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_7002 { get; } = new()
        {
            Ai = "7002",
            Description = GS1AppIdLang._7002,     // UNECE meat carcasses and cuts classification
            Title = "MEAT CUT",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7003 { get; } = new()
        {
            Ai = "7003",
            Description = GS1AppIdLang._7003,     // Expiration date and time (YYMMDDhhmm)
            Title = "EXPIRY TIME",
            Format = "N10",
            Pattern = @"(\d{10})",
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7004 { get; } = new()
        {
            Ai = "7004",
            Description = GS1AppIdLang._7004,     // Active potency
            Title = "ACTIVE POTENCY",
            Format = "N..4",
            Pattern = @"(\d{0,4})",
            LengthMaximum = 4,
            Mandatory = "01 AND 10",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(10)"]
        };

        internal static GS1AIData Ai_7005 { get; } = new()
        {
            Ai = "7005",
            Description = GS1AppIdLang._7005,     // Catch area
            Title = "CATCH AREA",
            Format = "X..12",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,12})",
            LengthMaximum = 12,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7006 { get; } = new()
        {
            Ai = "7006",
            Description = GS1AppIdLang._7006,     // First freeze date (YYMMDD)
            Title = "FIRST FREEZE DATE",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7007 { get; } = new()
        {
            Ai = "7007",
            Description = GS1AppIdLang._7007,     // Harvest date (YYMMDD[YYMMDD])
            Title = "CATCH DATE",
            Format = "N6[+N6]",
            Pattern = @"(\d{6})(\d{6})?",
            LengthMaximum = 12,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7008 { get; } = new()
        {
            Ai = "7008",
            Description = GS1AppIdLang._7008,     // Species for fishery purposes
            Title = "AQUATIC SPECIES",
            Format = "X..3",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,3})",
            LengthMaximum = 3,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7009 { get; } = new()
        {
            Ai = "7009",
            Description = GS1AppIdLang._7009,     // Fishing gear type
            Title = "FISHING GEAR TYPE",
            Format = "X..10",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,10})",
            LengthMaximum = 10,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7010 { get; } = new()
        {
            Ai = "7010",
            Description = GS1AppIdLang._7010,     // Production method
            Title = "PROD METHOD",
            Format = "X..2",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,2})",
            LengthMaximum = 2,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7011 { get; } = new()
        {
            Ai = "7011",
            Description = GS1AppIdLang._7011,     // Test by date (YYMMDD[hhmm])
            Title = "TEST BY DATE",
            Format = "N6[+N4]",
            Pattern = @"(\d{6})(\d{4})?",
            LengthMaximum = 10,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7020 { get; } = new()
        {
            Ai = "7020",
            Description = GS1AppIdLang._7020,     // Refurbishment lot ID
            Title = "REFURB LOT",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "oneOf((416 AND 01), (416 AND 8006))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(416)"],
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_7021 { get; } = new()
        {
            Ai = "7021",
            Description = GS1AppIdLang._7021,     // Functional status
            Title = "\tFUNC STAT",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_7022 { get; } = new()
        {
            Ai = "7022",
            Description = GS1AppIdLang._7022,     // Revision status
            Title = "REV STAT",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "7021",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(7021)"]
        };

        internal static GS1AIData Ai_7023 { get; } = new()
        {
            Ai = "7023",
            Description = GS1AppIdLang._7023,     // Global Individual Asset Identifier of an assembly
            Title = "GIAI - ASSEMBLY",
            Format = "X..30",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            DataAttribute = true
        };

        internal static GS1AIData Ai_7030 { get; } = new()
        {
            Ai = "7030",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 0",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7031 { get; } = new()
        {
            Ai = "7031",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 1",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7032 { get; } = new()
        {
            Ai = "7032",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 2",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7033 { get; } = new()
        {
            Ai = "7033",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 3",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7034 { get; } = new()
        {
            Ai = "7034",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 4",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7035 { get; } = new()
        {
            Ai = "7035",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 5",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7036 { get; } = new()
        {
            Ai = "7036",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 6",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7037 { get; } = new()
        {
            Ai = "7037",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 7",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7038 { get; } = new()
        {
            Ai = "7038",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 8",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7039 { get; } = new()
        {
            Ai = "7039",
            Description = GS1AppIdLang._7030,     // Number of processor with three-digit ISO country code
            Title = "PROCESSOR # 9",
            Format = "N3+X..27",
            Pattern = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7040 { get; } = new()
        {
            Ai = "7040",
            Description = GS1AppIdLang._7040,     // GS1 UIC with Extension 1 and Importer index
            Title = "UIC+EXT",
            Format = "N1+X3",
            Pattern = @"(\d)([!%-?A-Z_a-z\x22])([!%-?A-Z_a-z\x22])([!%-?A-Z_a-z\x22])",
            LengthMaximum = 4,
            DataAttribute = true
        };

        internal static GS1AIData Ai_7041 { get; } = new()
        {
            Ai = "7041",
            Description = GS1AppIdLang._7041,     // UN/CEFACT freight unit type
            Title = "UFRGT UNIT TYPE",
            Format = "X..4",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,4})",
            LengthMaximum = 4,
            Mandatory = "00",
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_7230 { get; } = new()
        {
            Ai = "7230",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 0",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7231 { get; } = new()
        {
            Ai = "7231",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 1",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7232 { get; } = new()
        {
            Ai = "7232",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 2",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7233 { get; } = new()
        {
            Ai = "7233",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 3",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7234 { get; } = new()
        {
            Ai = "7234",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 4",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7235 { get; } = new()
        {
            Ai = "7235",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 5",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7236 { get; } = new()
        {
            Ai = "7236",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 6",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7237 { get; } = new()
        {
            Ai = "7237",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 7",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7238 { get; } = new()
        {
            Ai = "7238",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 8",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7239 { get; } = new()
        {
            Ai = "7239",
            Description = GS1AppIdLang._7230,     // Certification reference
            Title = "CERT # 9",
            Format = "X2+X..28",
            Pattern = @"([!%-?A-Z_a-z\x22]{3,30})",
            LengthMaximum = 30,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7240 { get; } = new()
        {
            Ai = "7240",
            Description = GS1AppIdLang._7240,     // Protocol ID
            Title = "PROTOCOL",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_7241 { get; } = new()
        {
            Ai = "7241",
            Description = GS1AppIdLang._7241,     // AIDC media type
            Title = "AIDC MEDIA TYPE",
            Format = "N2",
            Pattern = @"(\d{2})",
            Mandatory = "oneOf(8017, 8018)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"]
        };

        internal static GS1AIData Ai_7242 { get; } = new()
        {
            Ai = "7242",
            Description = GS1AppIdLang._7242,     // Version Control Number
            Title = "VCN",
            Format = "X..25",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,25})",
            LengthMaximum = 25,
            Mandatory = "oneOf(8017, 8018)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"]
        };

        internal static GS1AIData Ai_7250 { get; } = new()
        {
            Ai = "7250",
            Description = GS1AppIdLang._7250,     // Date of birth (YYYYMMDD)
            Title = "DOB",
            Format = "N8",
            Pattern = @"(\d{4}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "8018",
            Invalid = "7251",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"],
            ListInvalidAppId = ["(7251)"]
        };

        internal static GS1AIData Ai_7251 { get; } = new()
        {
            Ai = "7251",
            Description = GS1AppIdLang._7251,     // Date and time of birth (YYYYMMDDhhmm)
            Title = "DOB TIME",
            Format = "N12",
            Pattern = @"(\d{4}(?:0\d|1[0-2])(?:[0-2]\d|3[01])(?:[01]\d|2[0-3])(?:[0-5]\d))",
            Mandatory = "8018",
            Invalid = "7250",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"],
            ListInvalidAppId = ["(7250)"]
        };

        internal static GS1AIData Ai_7252 { get; } = new()
        {
            Ai = "7252",
            Description = GS1AppIdLang._7252,     // Biological sex
            Title = "BIO SEX",
            Format = "N1",
            Pattern = @"(\d{1})",
            Mandatory = "8018",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"]
        };

        internal static GS1AIData Ai_7253 { get; } = new()
        {
            Ai = "7253",
            Description = GS1AppIdLang._7253,     // Family name of person
            Title = "FAMILY NAME",
            Format = "X..40",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,40})",
            LengthMaximum = 40,
            Mandatory = "oneOf(8017, 8018)",
            Invalid = "7256 OR 7259",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"],
            ListInvalidAppId = ["(7256)", "(7259)"]
        };

        internal static GS1AIData Ai_7254 { get; } = new()
        {
            Ai = "7254",
            Description = GS1AppIdLang._7254,     // Given name of person
            Title = "GIVEN NAME",
            Format = "X..40",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,40})",
            LengthMaximum = 40,
            Mandatory = "oneOf(8017, 8018)",
            Invalid = "7256 OR 7259",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"],
            ListInvalidAppId = ["(7256)", "(7259)"]
        };

        internal static GS1AIData Ai_7255 { get; } = new()
        {
            Ai = "7255",
            Description = GS1AppIdLang._7255,       // Name suffix of person
            Title = "SUFFIX",
            Format = "X..10",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,10})",
            LengthMaximum = 10,
            Mandatory = "oneOf(8017, 8018)",
            Invalid = "7256 OR 7259",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"],
            ListInvalidAppId = ["(7256)", "(7259)"]
        };

        internal static GS1AIData Ai_7256 { get; } = new()
        {
            Ai = "7256",
            Description = GS1AppIdLang._7256,     // Full name of person
            Title = "FULL NAME",
            Format = "X..90",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,90})",
            LengthMaximum = 90,
            Mandatory = "oneOf(8017, 8018)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"]
        };

        internal static GS1AIData Ai_7257 { get; } = new()
        {
            Ai = "7257",
            Description = GS1AppIdLang._7257,     // Address of person
            Title = "PERSON ADDR",
            Format = "X..70",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            LengthMaximum = 70,
            Mandatory = "8018",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"]
        };

        internal static GS1AIData Ai_7258 { get; } = new()
        {
            Ai = "7258",
            Description = GS1AppIdLang._7258,     // Baby birth sequence
            Title = "BIRTH SEQUENCE",
            Format = "N1+X1+N1",
            Pattern = @"(\d[/]\d)",
            LengthMaximum = 3,
            Mandatory = "8018 AND 7259",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)", "(7259)"]
        };

        internal static GS1AIData Ai_7259 { get; } = new()
        {
            Ai = "7259",
            Description = GS1AppIdLang._7259,     // Baby of family name
            Title = "BABY",
            Format = "X..40",
            Pattern = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,40})",
            LengthMaximum = 40,
            Mandatory = "8018",
            Invalid = "7256",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"],
            ListInvalidAppId = ["(7256)"]
        };

        internal static GS1AIData Ai_8001 { get; } = new()
        {
            Ai = "8001",
            Description = GS1AppIdLang._8001,     // Roll products (width, length, core diameter, direction, splices)
            Title = "DIMENSIONS",
            Format = "N14",
            Pattern = @"(\d{4})(\d{5})(\d{3})(\d{1})(\d{1})",
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_8002 { get; } = new()
        {
            Ai = "8002",
            Description = GS1AppIdLang._8002,     // Cellular mobile telephone identifier
            Title = "CMT No.",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8003 { get; } = new()
        {
            Ai = "8003",
            Description = GS1AppIdLang._8003,     // Global Returnable Asset Identifier
            Title = "GRAI",
            Format = "N14[+X..16]",
            Pattern = @"(0)(\d{13})([!%-?A-Z_a-z\x22]{0,16})",
            CheckDigit = true,
            LengthMaximum = 30,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8004 { get; } = new()
        {
            Ai = "8004",
            Description = GS1AppIdLang._8004,     // Global Individual Asset Identifier
            Title = "GIAI",
            Format = "X..30]",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,30})",
            LengthMaximum = 30,
            PrimaryKey = true,
            Qualifiers = "7040",
            DataAttribute = true
        };

        internal static GS1AIData Ai_8005 { get; } = new()
        {
            Ai = "8005",
            Description = GS1AppIdLang._8005,     // Price per unit of measure
            Title = "PRICE PER UNIT",
            Format = "N6",
            Pattern = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_8006 { get; } = new()
        {
            Ai = "8006",
            Description = GS1AppIdLang._8006,     // Identification of an individual trade item piece
            Title = "ITIP",
            Format = "N14+N2+N2",
            Pattern = @"(\d{14})(\d{4})",
            CheckDigit = true,
            LengthMaximum = 18,
            Invalid = "01 OR 37",
            PrimaryKey = true,
            Qualifiers = "22 AND 10 AND 21",
            DataAttribute = true,
            ListInvalidAppId = ["(01)", "(37)"]
        };

        internal static GS1AIData Ai_8007 { get; } = new()
        {
            Ai = "8007",
            Description = GS1AppIdLang._8007,     // International Bank Account Number
            Title = "IBAN",
            Format = "X..34",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,34})",
            LengthMaximum = 34,
            Mandatory = "8020 AND 415",        // ???
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"]
        };

        internal static GS1AIData Ai_8008 { get; } = new()
        {
            Ai = "8008",
            Description = GS1AppIdLang._8008,     // Date and time of production (YYMMDDhh[mm[ss]])
            Title = "PROD TIME",
            Format = "N8[+N..4]",
            Pattern = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01])(?:[01]\d|2[0-3]))((?:[0-5]\d)(?:[0-5]\d)?)?",
            LengthMaximum = 12,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_8009 { get; } = new()
        {
            Ai = "8009",
            Description = GS1AppIdLang._8009,     // Optically Readable Sensor Indicator
            Title = "OPTSEN",
            Format = "X..50",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,50})",
            LengthMaximum = 50,
            Mandatory = "(00 OR 01)",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(00)", "(01)"]
        };

        internal static GS1AIData Ai_8010 { get; } = new()
        {
            Ai = "8010",
            Description = GS1AppIdLang._8010,     // Component/Part Identifier
            Title = "CPID",
            Format = "Y..30",
            Pattern = @"([A-Z0-9/#-]{5,30})",
            LengthMaximum = 30,
            PrimaryKey = true,
            Qualifiers = "8011",
            DataAttribute = true
        };

        internal static GS1AIData Ai_8011 { get; } = new()
        {
            Ai = "8011",
            Description = GS1AppIdLang._8011,     // Component/Part Identifier serial number
            Title = "CPID SERIAL",
            Format = "N..12",
            Pattern = @"(\d{1,12})",
            LengthMaximum = 12,
            Mandatory = "8010",
            ListMandatoryAppIdAND = ["(8010)"]
        };

        internal static GS1AIData Ai_8012 { get; } = new()
        {
            Ai = "8012",
            Description = GS1AppIdLang._8012,     // Software version
            Title = "VERSION",
            Format = "X..20",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,20})",
            LengthMaximum = 20,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_8013 { get; } = new()
        {
            Ai = "8013",
            Description = GS1AppIdLang._8013,     // Global Model Number
            Title = "GMN",
            Format = "X..25",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,25})",
            CheckDigit = true,
            LengthMaximum = 25,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8017 { get; } = new()
        {
            Ai = "8017",
            Description = GS1AppIdLang._8017,     // Global Service Relation Number to identify the relationship between an organisation offering services and the provider of services
            Title = "GSRN - PROVIDER",
            Format = "N18",
            Pattern = @"(\d{18})",
            CheckDigit = true,
            Invalid = "8018",
            PrimaryKey = true,
            Qualifiers = "8019",
            DataAttribute = true,
            ListInvalidAppId = ["(8018)"]
        };

        internal static GS1AIData Ai_8018 { get; } = new()
        {
            Ai = "8018",
            Description = GS1AppIdLang._8018,     // Global Service Relation Number to identify the relationship between an organisation offering services and the recipient of services
            Title = "GSRN - RECIPIENT",
            Format = "N18",
            Pattern = @"(\d{18})",
            CheckDigit = true,
            Invalid = "8017",
            PrimaryKey = true,
            Qualifiers = "8019",
            DataAttribute = true,
            ListInvalidAppId = ["(8017)"]
        };

        internal static GS1AIData Ai_8019 { get; } = new()
        {
            Ai = "8019",
            Description = GS1AppIdLang._8019,     // Service Relation Instance Number
            Title = "SRIN",
            Format = "N..10",
            Pattern = @"(\d{1,10})",
            LengthMaximum = 10,
            Mandatory = "oneOf(8017, 8018)",
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"]
        };

        internal static GS1AIData Ai_8020 { get; } = new()
        {
            Ai = "8020",
            Description = GS1AppIdLang._8020,     // Payment slip reference number
            Title = "REF No.",
            Format = "X..25",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,25})",
            LengthMaximum = 25,
            Mandatory = "415",
            ListMandatoryAppIdAND = ["(415)"]
        };

        internal static GS1AIData Ai_8026 { get; } = new()
        {
            Ai = "8026",
            Description = GS1AppIdLang._8026,     // Identification of pieces of a trade item contained in a logistic unit
            Title = "ITIP CONTENT",
            Format = "N14+N2+N2",
            Pattern = @"(\d{14})(\d{4})",
            CheckDigit = true,
            LengthMaximum = 18,
            Mandatory = "37",
            Invalid = "02 OR 8006",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(37)"],
            ListInvalidAppId = ["(02)", "(8006)"]
        };

        internal static GS1AIData Ai_8030 { get; } = new()
        {
            Ai = "8030",
            Description = GS1AppIdLang._8030,     // Digital Signature
            Title = "DIGSIG",
            Format = "Z..90",
            Pattern = @"([0-9A-Za-z_-]{1,90})",
            LengthMaximum = 90,
            Mandatory = "oneOf((01 AND 21), (8006 AND 21), (8010 AND 8011), 8003, 8004, 8017, 8018, 00, 253, 255)",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(01)", "(21)", "(8006)", "(8010)", "(8011)", "(8003)", "(8004)", "(8017)", "(8018)", "(00)", "(253)", "(255)"]
        };

        internal static GS1AIData Ai_8040 { get; } = new()
        {
            Ai = "8040",
            Description = GS1AppIdLang._8040,     // International Mobile Equipment Identity
            Title = "IMEI",
            Format = "N15",
            Pattern = @"(\d{15})",
            Mandatory = "01 AND 21",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)"]
        };

        internal static GS1AIData Ai_8041 { get; } = new()
        {
            Ai = "8041",
            Description = GS1AppIdLang._8041,     // International Mobile Equipment Identity 2
            Title = "IMEI2",
            Format = "N15",
            Pattern = @"(\d{15})",
            Mandatory = "01 AND 21 AND 8040",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)", "(8040)"]
        };

        internal static GS1AIData Ai_8042 { get; } = new()
        {
            Ai = "8042",
            Description = GS1AppIdLang._8042,     // Embedded SIM
            Title = "ESIM",
            Format = "N32",
            Pattern = @"(\d{32})",
            Mandatory = "01 AND 21 AND 8040",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)", "(8040)"]
        };

        internal static GS1AIData Ai_8043 { get; } = new()
        {
            Ai = "8043",
            Description = GS1AppIdLang._8043,     // Physical SIM
            Title = "PSIM",
            Format = "N18+[N1..N2]",
            Pattern = @"(\d{18,20})",
            LengthMaximum = 20,
            Mandatory = "01 AND 21 AND 8040",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)", "(8040)"]
        };

        internal static GS1AIData Ai_8110 { get; } = new()
        {
            Ai = "8110",
            Description = GS1AppIdLang._8110,     // Coupon code identification for use in North America
            Title = "COUPON CODE",
            Format = "X..70",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,70})",
            LengthMaximum = 70,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8111 { get; } = new()
        {
            Ai = "8111",
            Description = GS1AppIdLang._8111,     // Loyalty points of a coupon
            Title = "POINTS",
            Format = "N4",
            Pattern = @"(\d{4})",
            Mandatory = "255",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(255)"]
        };

        internal static GS1AIData Ai_8112 { get; } = new()
        {
            Ai = "8112",
            Description = GS1AppIdLang._8112,     // Positive offer file coupon code identification for use in North America
            Title = "POS OFFER COUPON",
            Format = "X..70",
            Pattern = @"([!%-?A-Z_a-z\x22]{1,70})",
            LengthMaximum = 70,
            DataAttribute = true
        };

        internal static GS1AIData Ai_XXXX { get; } = new()
        {
            Ai = "XXXX",
            Description = "",                        // GS1 Application identifier not found
            Title = "",
            Format = "",
            Pattern = @"\d{0}"
        };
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

When multiple AIs are included, this is always done with an AND, OR or XOR logical operator between them: 
- AND means that all element strings SHALL appear on the physical entity.
- OR means that one or a combination of the element strings SHALL appear on the physical entity. 
- XOR means that one of the element strings SHALL appear on the physical entity and the other element string SHALL NOT. 

When deciding whether to use classes, structs, or records in C#, consider their intended usage, features,
equality comparison, immutability, and performance characteristics.
In a nutshell, classes are suitable when you need objects with behavior and complex logic,
structs are suitable for lightweight values and minimal behavior,
and records are ideal for immutable data structures with straightforward equality rules.

Why using a sealed class instead of a struct for GS1AIData?
Use a sealed class for GS1AIData. It has many fields and holds List<string> references,
so it isn’t a small value type; each struct assignment copies its fields, while a class assignment
copies only a reference. Your init properties still let you create the catalog entries once
and keep their properties init-only.
*/
