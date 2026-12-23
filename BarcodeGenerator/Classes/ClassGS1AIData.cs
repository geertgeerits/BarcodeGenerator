namespace BarcodeGenerator
{
    // Using a class or struct for GS1 AI data because the type contains nested GS1AIData values.
    // https://ref.gs1.org/ai/
    internal struct GS1AIData
    {
        internal string Ai { get; set; }
        internal string Description { get; set; }
        internal string Title { get; set; }
        internal string Format { get; set; }
        internal string Regex { get; set; }
        internal bool CheckDigit { get; set; }
        internal bool Fnc1Required { get; set; }
        internal string Mandatory { get; set; }
        internal string Invalid { get; set; }
        internal bool PrimaryKey { get; set; }
        internal string Qualifiers { get; set; }
        internal bool DataAttribute { get; set; }
        internal List<string> ListMandatoryAppIdAND { get; set; }
        internal List<string> ListMandatoryAppIdOR { get; set; }
        internal List<string> ListMandatoryAppIdXOR { get; set; }
        internal List<string> ListInvalidAppId { get; set; }

        // Add GS1 AI data here - Not all of the data must be added to the GS1AIData struct type
        internal static GS1AIData Ai_00 { get; } = new()
        {
            Ai = "00",
            Description = "Serial Shipping Container Code",
            Title = "SSCC",
            Format = "N18",
            Regex = @"\d{18}",
            CheckDigit = true,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_01 { get; } = new()
        {
            Ai = "01",
            Description = "Global Trade Item Number",
            Title = "GTIN",
            Format = "N14",
            Regex = @"\d{14}",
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
            Description = "Identification of trade items contained in a logistic unit",
            Title = "CONTENT",
            Format = "N14",
            Regex = @"\d{14}",
            CheckDigit = true,
            Mandatory = "00 AND 37",
            Invalid = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)", "(37)"],
            ListInvalidAppId = ["(01)"]
        };

        internal static GS1AIData Ai_10 { get; } = new()
        {
            Ai = "10",
            Description = "Batch or lot number",
            Title = "BATCH/LOT",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_11 { get; } = new()
        {
            Ai = "11",
            Description = "Production date (YYMMDD)",
            Title = "PROD DATE",
            Format = "N6",
            Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_12 = new()
        {
            Ai = "12",
            Description = "Due date for amount on payment slip (YYMMDD)",
            Title = "DUE DATE",
            Format = "N6",
            Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "8020 AND 415",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"]
        };

        internal static GS1AIData Ai_13 { get; } = new()
        {
            Ai = "13",
            Description = "Packaging date (YYMMDD)",
            Title = "PACK DATE",
            Format = "N6",
            Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_15 { get; } = new()
        {
            Ai = "15",
            Description = "Best before date (YYMMDD)",
            Title = "BEST BEFORE or BEST BY",
            Format = "N6",
            Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_16 { get; } = new()
        {
            Ai = "16",
            Description = "Sell by date (YYMMDD)",
            Title = "SELL BY",
            Format = "N6",
            Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_17 { get; } = new()
        {
            Ai = "17",
            Description = "Expiration date (YYMMDD)",
            Title = "USE BY or EXPIRY",
            Format = "N6",
            Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Mandatory = "oneOf(01, 02, 255, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(255)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_20 { get; } = new()
        {
            Ai = "20",
            Description = "Internal product variant",
            Title = "VARIANT",
            Format = "N2",
            Regex = @"(\d{2})",
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_21 { get; } = new()
        {
            Ai = "21",
            Description = "Serial number",
            Title = "SERIAL",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8006)",
            Invalid = "235",
            ListMandatoryAppIdXOR = ["(01)", "(8006)"],
        };

        internal static GS1AIData Ai_22 { get; } = new()
        {
            Ai = "22",
            Description = "Consumer product variant",
            Title = "CPV",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_30 { get; } = new()
        {
            Ai = "30",
            Description = "Variable count of items (variable measure trade item)",
            Title = "VAR. COUNT",
            Format = "N..8",
            Regex = @"(\d{0,8})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_37 { get; } = new()
        {
            Ai = "37",
            Description = "Count of trade items or trade item pieces contained in a logistic unit",
            Title = "COUNT",
            Format = "N..8",
            Regex = @"(\d{1,8})",
            Fnc1Required = true,
            Mandatory = "oneOf((00 AND 02), (00 AND 8026))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"],
            ListMandatoryAppIdXOR = ["(02)", "(8026)"]
        };

        internal static GS1AIData Ai_90 { get; } = new()
        {
            Ai = "90",
            Description = "Information mutually agreed between trading partners",
            Title = "INTERNAL",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_91 { get; } = new()
        {
            Ai = "91",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_92 { get; } = new()
        {
            Ai = "92",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_93 { get; } = new()
        {
            Ai = "93",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_94 { get; } = new()
        {
            Ai = "94",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_95 { get; } = new()
        {
            Ai = "95",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_96 { get; } = new()
        {
            Ai = "96",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_97 { get; } = new()
        {
            Ai = "97",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_98 { get; } = new()
        {
            Ai = "98",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_99 { get; } = new()
        {
            Ai = "99",
            Description = "Company internal information",
            Title = "INTERNAL",
            Format = "X..90",
            Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_235 { get; } = new()
        {
            Ai = "235",
            Description = "Third Party Controlled, Serialised Extension of Global Trade Item Number",
            Title = "TPX",
            Format = "X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{1,28})",
            Fnc1Required = true,
            Mandatory = "01"
        };

        internal static GS1AIData Ai_240 { get; } = new()
        {
            Ai = "240",
            Description = "Additional product identification assigned by the manufacturer",
            Title = "ADDITIONAL ID",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_241 { get; } = new()
        {
            Ai = "241",
            Description = "Customer part number",
            Title = "CUST. PART No.",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_242 { get; } = new()
        {
            Ai = "242",
            Description = "Made-to-Order variation number",
            Title = "MTO VARIANT",
            Format = "N..6",
            Regex = @"(\d{1,6})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_243 { get; } = new()
        {
            Ai = "243",
            Description = "Packaging component number",
            Title = "PCN",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_250 { get; } = new()
        {
            Ai = "250",
            Description = "Secondary serial number",
            Title = "SECONDARY SERIAL",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "oneOf((01 AND 21), (8006 AND 21))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(21)"],
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_251 { get; } = new()
        {
            Ai = "251",
            Description = "Reference to source entity",
            Title = "REF. TO SOURCE",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_253 { get; } = new()
        {
            Ai = "253",
            Description = "Global Document Type Identifier)",
            Title = "GDTI",
            Format = "N13[+X..17]",
            Regex = @"(\d{13})([!%-?A-Z_a-z\x22]{0,17})",
            CheckDigit = true,
            Fnc1Required = true,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_254 { get; } = new()
        {
            Ai = "254",
            Description = "Global Location Number extension component",
            Title = "GLN EXTENSION COMPONENT",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "414",
            ListMandatoryAppIdAND = ["(414)"]
        };

        internal static GS1AIData Ai_255 { get; } = new()
        {
            Ai = "255",
            Description = "Global Coupon Number",
            Title = "GCN",
            Format = "N13[+N..12]",
            Regex = @"(\d{13})(\d{0,12})",
            CheckDigit = true,
            Fnc1Required = true,
            Invalid = "01 OR 02 OR 415 OR 8006 OR 8020 OR 8026",
            PrimaryKey = true,
            DataAttribute = true,
            ListInvalidAppId = ["(01)", "(02)", "(415)", "(8006)", "(8020)", "(8026)"]
        };

        internal static GS1AIData Ai_400 { get; } = new()
        {
            Ai = "400",
            Description = "Customer purchase order number",
            Title = "ORDER NUMBER",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_401 { get; } = new()
        {
            Ai = "401",
            Description = "Global Identification Number for Consignment",
            Title = "GINC",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_402 { get; } = new()
        {
            Ai = "402",
            Description = "Global Shipment Identification Number",
            Title = "GSIN",
            Format = "N17",
            Regex = @"(\d{17})",
            CheckDigit = true,
            Fnc1Required = true,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_403 { get; } = new()
        {
            Ai = "403",
            Description = "Routing code",
            Title = "ROUTE",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_410 { get; } = new()
        {
            Ai = "410",
            Description = "Ship to / Deliver to Global Location Number",
            Title = "SHIP TO LOC",
            Format = "N13",
            Regex = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_411 { get; } = new()
        {
            Ai = "411",
            Description = "Bill to / Invoice to Global Location Number",
            Title = "BILL TO",
            Format = "N13",
            Regex = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_412 { get; } = new()
        {
            Ai = "412",
            Description = "Purchased from Global Location Number",
            Title = "PURCHASE FROM",
            Format = "N13",
            Regex = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_413 { get; } = new()
        {
            Ai = "413",
            Description = "Ship for / Deliver for Global Location Number",
            Title = "SHIP FOR LOC",
            Format = "N13",
            Regex = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_414 { get; } = new()
        {
            Ai = "414",
            Description = "Identification of a physical location - Global Location Number",
            Title = "LOC No.",
            Format = "N13",
            Regex = @"(\d{13})",
            CheckDigit = true,
            PrimaryKey = true,
            Qualifiers = "(254) OR (7040)",
            DataAttribute = true
        };

        internal static GS1AIData Ai_415 { get; } = new()
        {
            Ai = "415",
            Description = "Global Location Number of the invoicing party",
            Title = "PAY TO",
            Format = "N13",
            Regex = @"(\d{13})",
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
            Description = "Global Location Number of the production or service location",
            Title = "PROD/SERV LOC",
            Format = "N13",
            Regex = @"(\d{13})",
            CheckDigit = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_417 { get; } = new()
        {
            Ai = "417",
            Description = "Party Global Location Number",
            Title = "PARTY",
            Format = "N13",
            Regex = @"(\d{13})",
            CheckDigit = true,
            PrimaryKey = true,
            Qualifiers = "7040",
            DataAttribute = true
        };

        internal static GS1AIData Ai_420 { get; } = new()
        {
            Ai = "420",
            Description = "Ship to / Deliver to postal code within a single postal authority",
            Title = "SHIP TO POST",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_421 { get; } = new()
        {
            Ai = "421",
            Description = "Ship to / Deliver to postal code with ISO country code",
            Title = "SHIP TO POST",
            Format = "N3+X..9",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,9})",
            Fnc1Required = true,
            Invalid = "4307",
            DataAttribute = true
        };

        internal static GS1AIData Ai_422 { get; } = new()
        {
            Ai = "422",
            Description = "Country of origin of a trade item",
            Title = "BILL TO POST",
            Format = "N3",
            Regex = @"(\d{3})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_423 { get; } = new()
        {
            Ai = "423",
            Description = "Country of initial processing",
            Title = "COUNTRY - INITIAL PROCESS",
            Format = "N3+N..12",
            Regex = @"((?:\d{3}){1,5})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_424 { get; } = new()
        {
            Ai = "424",
            Description = "Country of processing",
            Title = "COUNTRY - PROCESS",
            Format = "N3",
            Regex = @"(\d{3})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_425 { get; } = new()
        {
            Ai = "425",
            Description = "Country of disassembly",
            Title = "COUNTRY - DISASSEMBLY",
            Format = "N3+N..12",
            Regex = @"((?:\d{3}){1,5})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            Invalid = "426",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(426)"]
        };

        internal static GS1AIData Ai_426 { get; } = new()
        {
            Ai = "426",
            Description = "Country covering full process chain",
            Title = "COUNTRY - FULL PROCESS",
            Format = "N3",
            Regex = @"(\d{3})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_427 { get; } = new()
        {
            Ai = "427",
            Description = "Country subdivision of origin code for a trade item",
            Title = "ORIGIN SUBDIVISION",
            Format = "X..3",
            Regex = @"([!%-?A-Z_a-z\x22]{1,3})",
            Fnc1Required = true,
            Mandatory = "oneOf((422 AND 01), (422 AND 02))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(422)"],
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_710 { get; } = new()
        {
            Ai = "710",
            Description = "National Healthcare Reimbursement Number - Germany PZN",
            Title = "NHRN PZN",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_711 { get; } = new()
        {
            Ai = "711",
            Description = "National Healthcare Reimbursement Number - France CIP",
            Title = "NHRN CIP",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_712 { get; } = new()
        {
            Ai = "712",
            Description = "National Healthcare Reimbursement Number - Spain CN",
            Title = "NHRN CN",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_713 { get; } = new()
        {
            Ai = "713",
            Description = "National Healthcare Reimbursement Number - Brasil DRN",
            Title = "NHRN DRN",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_714 { get; } = new()
        {
            Ai = "714",
            Description = "National Healthcare Reimbursement Number - Portugal AIM",
            Title = "NHRN AIC",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_715 { get; } = new()
        {
            Ai = "715",
            Description = "National Healthcare Reimbursement Number - United States of America NDC",
            Title = "NHRN NDC",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_716 { get; } = new()
        {
            Ai = "716",
            Description = "National Healthcare Reimbursement Number - Italy AIC",
            Title = "NHRN AIC",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_717 { get; } = new()
        {
            Ai = "717",
            Description = "National Healtcare Reimbursement Number – Costa Rica Sanitary Register Number",
            Title = "NHRN SRN",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_3100 { get; } = new()
        {
            Ai = "3100",
            Description = "Net weight, kilograms (variable measure trade item)",
            Title = "NET WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3100 OR 3101 OR 3102 OR 3103 OR 3104 OR 3105",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3101)", "(3102)", "(3103)", "(3104)", "(3105)"]
        };

        internal static GS1AIData Ai_3101 { get; } = new()
        {
            Ai = "3101",
            Description = "Net weight, kilograms (variable measure trade item)",
            Title = "NET WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3100 OR 3101 OR 3102 OR 3103 OR 3104 OR 3105",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3100)", "(3102)", "(3103)", "(3104)", "(3105)"]
        };

        internal static GS1AIData Ai_3102 { get; } = new()
        {
            Ai = "3102",
            Description = "Net weight, kilograms (variable measure trade item)",
            Title = "NET WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3100 OR 3101 OR 3102 OR 3103 OR 3104 OR 3105",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3100)", "(3101)", "(3103)", "(3104)", "(3105)"]
        };

        internal static GS1AIData Ai_3103 { get; } = new()
        {
            Ai = "3103",
            Description = "Net weight, kilograms (variable measure trade item)",
            Title = "NET WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3100 OR 3101 OR 3102 OR 3103 OR 3104 OR 3105",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3100)", "(3101)", "(3102)", "(3104)", "(3105)"]
        };

        internal static GS1AIData Ai_3104 { get; } = new()
        {
            Ai = "3104",
            Description = "Net weight, kilograms (variable measure trade item)",
            Title = "NET WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3100 OR 3101 OR 3102 OR 3103 OR 3104 OR 3105",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3100)", "(3101)", "(3102)", "(3103)", "(3105)"]
        };

        internal static GS1AIData Ai_3105 { get; } = new()
        {
            Ai = "3105",
            Description = "Net weight, kilograms (variable measure trade item)",
            Title = "NET WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3100 OR 3101 OR 3102 OR 3103 OR 3104 OR 3105",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3100)", "(3101)", "(3102)", "(3103)", "(3104)"]
        };

        internal static GS1AIData Ai_3110 { get; } = new()
        {
            Ai = "3110",
            Description = "Length or first dimension, metres (variable measure trade item)",
            Title = "LENGTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3110 OR 3111 OR 3112 OR 3113 OR 3114 OR 3115",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)"]
        };

        internal static GS1AIData Ai_3111 { get; } = new()
        {
            Ai = "3111",
            Description = "Length or first dimension, metres (variable measure trade item)",
            Title = "LENGTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3110 OR 3111 OR 3112 OR 3113 OR 3114 OR 3115",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)"]
        };

        internal static GS1AIData Ai_3112 { get; } = new()
        {
            Ai = "3112",
            Description = "Length or first dimension, metres (variable measure trade item)",
            Title = "LENGTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3110 OR 3111 OR 3112 OR 3113 OR 3114 OR 3115",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)"]
        };

        internal static GS1AIData Ai_3113 { get; } = new()
        {
            Ai = "3113",
            Description = "Length or first dimension, metres (variable measure trade item)",
            Title = "LENGTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3110 OR 3111 OR 3112 OR 3113 OR 3114 OR 3115",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)"]
        };

        internal static GS1AIData Ai_3114 { get; } = new()
        {
            Ai = "3114",
            Description = "Length or first dimension, metres (variable measure trade item)",
            Title = "LENGTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3110 OR 3111 OR 3112 OR 3113 OR 3114 OR 3115",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3111)", "(3112)", "(3113)", "(3114)", "(3115)"]
        };

        internal static GS1AIData Ai_3115 { get; } = new()
        {
            Ai = "3115",
            Description = "Length or first dimension, metres (variable measure trade item)",
            Title = "LENGTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3110 OR 3111 OR 3112 OR 3113 OR 3114 OR 3115",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3110)", "(3111)", "(3112)", "(3113)", "(3114)", "(3115)"]
        };

        internal static GS1AIData Ai_3120 { get; } = new()
        {
            Ai = "3120",
            Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
            Title = "WIDTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3120 OR 3121 OR 3122 OR 3123 OR 3124 OR 3125",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)"]
        };

        internal static GS1AIData Ai_3121 { get; } = new()
        {
            Ai = "3121",
            Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
            Title = "WIDTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3120 OR 3121 OR 3122 OR 3123 OR 3124 OR 3125",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)"]
        };

        internal static GS1AIData Ai_3122 { get; } = new()
        {
            Ai = "3122",
            Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
            Title = "WIDTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3120 OR 3121 OR 3122 OR 3123 OR 3124 OR 3125",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)"]
        };

        internal static GS1AIData Ai_3123 { get; } = new()
        {
            Ai = "3123",
            Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
            Title = "WIDTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3120 OR 3121 OR 3122 OR 3123 OR 3124 OR 3125",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)"]
        };

        internal static GS1AIData Ai_3124 { get; } = new()
        {
            Ai = "3124",
            Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
            Title = "WIDTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3120 OR 3121 OR 3122 OR 3123 OR 3124 OR 3125",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)"]
        };

        internal static GS1AIData Ai_3125 { get; } = new()
        {
            Ai = "3125",
            Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
            Title = "WIDTH (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3120 OR 3121 OR 3122 OR 3123 OR 3124 OR 3125",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3120)", "(3121)", "(3122)", "(3123)", "(3124)", "(3125)"]
        };

        internal static GS1AIData Ai_3130 { get; } = new()
        {
            Ai = "3130",
            Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
            Title = "HEIGHT (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3130 OR 3131 OR 3132 OR 3133 OR 3134 OR 3135",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)"]
        };

        internal static GS1AIData Ai_3131 { get; } = new()
        {
            Ai = "3131",
            Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
            Title = "HEIGHT (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3130 OR 3131 OR 3132 OR 3133 OR 3134 OR 3135",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)"]
        };

        internal static GS1AIData Ai_3132 { get; } = new()
        {
            Ai = "3132",
            Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
            Title = "HEIGHT (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3130 OR 3131 OR 3132 OR 3133 OR 3134 OR 3135",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)"]
        };

        internal static GS1AIData Ai_3133 { get; } = new()
        {
            Ai = "3133",
            Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
            Title = "HEIGHT (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3130 OR 3131 OR 3132 OR 3133 OR 3134 OR 3135",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)"]
        };

        internal static GS1AIData Ai_3134 { get; } = new()
        {
            Ai = "3134",
            Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
            Title = "HEIGHT (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3130 OR 3131 OR 3132 OR 3133 OR 3134 OR 3135",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)"]
        };

        internal static GS1AIData Ai_3135 { get; } = new()
        {
            Ai = "3135",
            Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
            Title = "HEIGHT (m)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3130 OR 3131 OR 3132 OR 3133 OR 3134 OR 3135",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3130)", "(3131)", "(3132)", "(3133)", "(3134)", "(3135)"]
        };

        internal static GS1AIData Ai_3140 { get; } = new()
        {
            Ai = "3140",
            Description = "Area, square metres (variable measure trade item)",
            Title = "AREA (m²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3140 OR 3141 OR 3142 OR 3143 OR 3144 OR 3145",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)"]
        };

        internal static GS1AIData Ai_3141 { get; } = new()
        {
            Ai = "3141",
            Description = "Area, square metres (variable measure trade item)",
            Title = "AREA (m²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3140 OR 3141 OR 3142 OR 3143 OR 3144 OR 3145",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)"]
        };

        internal static GS1AIData Ai_3142 { get; } = new()
        {
            Ai = "3142",
            Description = "Area, square metres (variable measure trade item)",
            Title = "AREA (m²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3140 OR 3141 OR 3142 OR 3143 OR 3144 OR 3145",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)"]
        };

        internal static GS1AIData Ai_3143 { get; } = new()
        {
            Ai = "3143",
            Description = "Area, square metres (variable measure trade item)",
            Title = "AREA (m²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3140 OR 3141 OR 3142 OR 3143 OR 3144 OR 3145",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)"]
        };

        internal static GS1AIData Ai_3144 { get; } = new()
        {
            Ai = "3144",
            Description = "Area, square metres (variable measure trade item)",
            Title = "AREA (m²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3140 OR 3141 OR 3142 OR 3143 OR 3144 OR 3145",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)"]
        };

        internal static GS1AIData Ai_3145 { get; } = new()
        {
            Ai = "3145",
            Description = "Area, square metres (variable measure trade item)",
            Title = "AREA (m²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3140 OR 3141 OR 3142 OR 3143 OR 3144 OR 3145",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3140)", "(3141)", "(3142)", "(3143)", "(3144)", "(3145)"]
        };

        internal static GS1AIData Ai_3150 { get; } = new()
        {
            Ai = "3150",
            Description = "Net volume, litres (variable measure trade item)",
            Title = "NET VOLUME (l)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3150 OR 3151 OR 3152 OR 3153 OR 3154 OR 3155",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)"]
        };

        internal static GS1AIData Ai_3151 { get; } = new()
        {
            Ai = "3151",
            Description = "Net volume, litres (variable measure trade item)",
            Title = "NET VOLUME (l)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3150 OR 3151 OR 3152 OR 3153 OR 3154 OR 3155",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)"]
        };

        internal static GS1AIData Ai_3152 { get; } = new()
        {
            Ai = "3152",
            Description = "Net volume, litres (variable measure trade item)",
            Title = "NET VOLUME (l)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3150 OR 3151 OR 3152 OR 3153 OR 3154 OR 3155",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)"]
        };

        internal static GS1AIData Ai_3153 { get; } = new()
        {
            Ai = "3153",
            Description = "Net volume, litres (variable measure trade item)",
            Title = "NET VOLUME (l)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3150 OR 3151 OR 3152 OR 3153 OR 3154 OR 3155",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)"]
        };

        internal static GS1AIData Ai_3154 { get; } = new()
        {
            Ai = "3154",
            Description = "Net volume, litres (variable measure trade item)",
            Title = "NET VOLUME (l)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3150 OR 3151 OR 3152 OR 3153 OR 3154 OR 3155",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)"]
        };

        internal static GS1AIData Ai_3155 { get; } = new()
        {
            Ai = "3155",
            Description = "Net volume, litres (variable measure trade item)",
            Title = "NET VOLUME (l)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3150 OR 3151 OR 3152 OR 3153 OR 3154 OR 3155",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3150)", "(3151)", "(3152)", "(3153)", "(3154)", "(3155)"]
        };

        internal static GS1AIData Ai_3160 { get; } = new()
        {
            Ai = "3160",
            Description = "Net volume, cubic metres (variable measure trade item)",
            Title = "NET VOLUME (m³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3160 OR 3161 OR 3162 OR 3163 OR 3164 OR 3165",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)"]
        };

        internal static GS1AIData Ai_3161 { get; } = new()
        {
            Ai = "3161",
            Description = "Net volume, cubic metres (variable measure trade item)",
            Title = "NET VOLUME (m³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3160 OR 3161 OR 3162 OR 3163 OR 3164 OR 3165",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)"]
        };

        internal static GS1AIData Ai_3162 { get; } = new()
        {
            Ai = "3162",
            Description = "Net volume, cubic metres (variable measure trade item)",
            Title = "NET VOLUME (m³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3160 OR 3161 OR 3162 OR 3163 OR 3164 OR 3165",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)"]
        };

        internal static GS1AIData Ai_3163 { get; } = new()
        {
            Ai = "3163",
            Description = "Net volume, cubic metres (variable measure trade item)",
            Title = "NET VOLUME (m³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3160 OR 3161 OR 3162 OR 3163 OR 3164 OR 3165",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)"]
        };

        internal static GS1AIData Ai_3164 { get; } = new()
        {
            Ai = "3164",
            Description = "Net volume, cubic metres (variable measure trade item)",
            Title = "NET VOLUME (m³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3160 OR 3161 OR 3162 OR 3163 OR 3164 OR 3165",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)"]
        };

        internal static GS1AIData Ai_3165 { get; } = new()
        {
            Ai = "3165",
            Description = "Net volume, cubic metres (variable measure trade item)",
            Title = "NET VOLUME (m³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3160 OR 3161 OR 3162 OR 3163 OR 3164 OR 3165",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3160)", "(3161)", "(3162)", "(3163)", "(3164)", "(3165)"]
        };

        internal static GS1AIData Ai_3200 { get; } = new()
        {
            Ai = "3200",
            Description = "Net weight, pounds (variable measure trade item)",
            Title = "NET WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3200 OR 3201 OR 3202 OR 3203 OR 3204 OR 3205",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)"]
        };

        internal static GS1AIData Ai_3201 { get; } = new()
        {
            Ai = "3201",
            Description = "Net weight, pounds (variable measure trade item)",
            Title = "NET WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3200 OR 3201 OR 3202 OR 3203 OR 3204 OR 3205",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)"]
        };

        internal static GS1AIData Ai_3202 { get; } = new()
        {
            Ai = "3202",
            Description = "Net weight, pounds (variable measure trade item)",
            Title = "NET WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3200 OR 3201 OR 3202 OR 3203 OR 3204 OR 3205",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)"]
        };

        internal static GS1AIData Ai_3203 { get; } = new()
        {
            Ai = "3203",
            Description = "Net weight, pounds (variable measure trade item)",
            Title = "NET WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3200 OR 3201 OR 3202 OR 3203 OR 3204 OR 3205",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)"]
        };

        internal static GS1AIData Ai_3204 { get; } = new()
        {
            Ai = "3204",
            Description = "Net weight, pounds (variable measure trade item)",
            Title = "NET WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3200 OR 3201 OR 3202 OR 3203 OR 3204 OR 3205",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)"]
        };

        internal static GS1AIData Ai_3205 { get; } = new()
        {
            Ai = "3205",
            Description = "Net weight, pounds (variable measure trade item)",
            Title = "NET WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3200 OR 3201 OR 3202 OR 3203 OR 3204 OR 3205",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3200)", "(3201)", "(3202)", "(3203)", "(3204)", "(3205)"]
        };

        internal static GS1AIData Ai_3210 { get; } = new()
        {
            Ai = "3210",
            Description = "Length or first dimension, inches (variable measure trade item)",
            Title = "LENGTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3210 OR 3211 OR 3212 OR 3213 OR 3214 OR 3215",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)"]
        };

        internal static GS1AIData Ai_3211 { get; } = new()
        {
            Ai = "3211",
            Description = "Length or first dimension, inches (variable measure trade item)",
            Title = "LENGTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3210 OR 3211 OR 3212 OR 3213 OR 3214 OR 3215",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)"]
        };

        internal static GS1AIData Ai_3212 { get; } = new()
        {
            Ai = "3212",
            Description = "Length or first dimension, inches (variable measure trade item)",
            Title = "LENGTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3210 OR 3211 OR 3212 OR 3213 OR 3214 OR 3215",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)"]
        };

        internal static GS1AIData Ai_3213 { get; } = new()
        {
            Ai = "3213",
            Description = "Length or first dimension, inches (variable measure trade item)",
            Title = "LENGTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3210 OR 3211 OR 3212 OR 3213 OR 3214 OR 3215",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)"]
        };

        internal static GS1AIData Ai_3214 { get; } = new()
        {
            Ai = "3214",
            Description = "Length or first dimension, inches (variable measure trade item)",
            Title = "LENGTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3210 OR 3211 OR 3212 OR 3213 OR 3214 OR 3215",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)"]
        };

        internal static GS1AIData Ai_3215 { get; } = new()
        {
            Ai = "3215",
            Description = "Length or first dimension, inches (variable measure trade item)",
            Title = "LENGTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3210 OR 3211 OR 3212 OR 3213 OR 3214 OR 3215",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3210)", "(3211)", "(3212)", "(3213)", "(3214)", "(3215)"]
        };

        internal static GS1AIData Ai_3220 { get; } = new()
        {
            Ai = "3220",
            Description = "Length or first dimension, feet (variable measure trade item)",
            Title = "LENGTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3220 OR 3221 OR 3222 OR 3223 OR 3224 OR 3225",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)"]
        };

        internal static GS1AIData Ai_3221 { get; } = new()
        {
            Ai = "3221",
            Description = "Length or first dimension, feet (variable measure trade item)",
            Title = "LENGTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3220 OR 3221 OR 3222 OR 3223 OR 3224 OR 3225",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)"]
        };

        internal static GS1AIData Ai_3222 { get; } = new()
        {
            Ai = "3222",
            Description = "Length or first dimension, feet (variable measure trade item)",
            Title = "LENGTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3220 OR 3221 OR 3222 OR 3223 OR 3224 OR 3225",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)"]
        };

        internal static GS1AIData Ai_3223 { get; } = new()
        {
            Ai = "3223",
            Description = "Length or first dimension, feet (variable measure trade item)",
            Title = "LENGTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3220 OR 3221 OR 3222 OR 3223 OR 3224 OR 3225",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)"]
        };

        internal static GS1AIData Ai_3224 { get; } = new()
        {
            Ai = "3224",
            Description = "Length or first dimension, feet (variable measure trade item)",
            Title = "LENGTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3220 OR 3221 OR 3222 OR 3223 OR 3224 OR 3225",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)"]
        };

        internal static GS1AIData Ai_3225 { get; } = new()
        {
            Ai = "3225",
            Description = "Length or first dimension, feet (variable measure trade item)",
            Title = "LENGTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3220 OR 3221 OR 3222 OR 3223 OR 3224 OR 3225",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3220)", "(3221)", "(3222)", "(3223)", "(3224)", "(3225)"]
        };

        internal static GS1AIData Ai_3230 { get; } = new()
        {
            Ai = "3230",
            Description = "Length or first dimension, yards (variable measure trade item)",
            Title = "LENGTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3230 OR 3231 OR 3232 OR 3233 OR 3234 OR 3235",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)"]
        };

        internal static GS1AIData Ai_3231 { get; } = new()
        {
            Ai = "3231",
            Description = "Length or first dimension, yards (variable measure trade item)",
            Title = "LENGTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3230 OR 3231 OR 3232 OR 3233 OR 3234 OR 3235",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)"]
        };

        internal static GS1AIData Ai_3232 { get; } = new()
        {
            Ai = "3232",
            Description = "Length or first dimension, yards (variable measure trade item)",
            Title = "LENGTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3230 OR 3231 OR 3232 OR 3233 OR 3234 OR 3235",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)"]
        };

        internal static GS1AIData Ai_3233 { get; } = new()
        {
            Ai = "3233",
            Description = "Length or first dimension, yards (variable measure trade item)",
            Title = "LENGTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3230 OR 3231 OR 3232 OR 3233 OR 3234 OR 3235",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)"]
        };

        internal static GS1AIData Ai_3234 { get; } = new()
        {
            Ai = "3234",
            Description = "Length or first dimension, yards (variable measure trade item)",
            Title = "LENGTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3230 OR 3231 OR 3232 OR 3233 OR 3234 OR 3235",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)"]
        };

        internal static GS1AIData Ai_3235 { get; } = new()
        {
            Ai = "3235",
            Description = "Length or first dimension, yards (variable measure trade item)",
            Title = "LENGTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3230 OR 3231 OR 3232 OR 3233 OR 3234 OR 3235",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3230)", "(3231)", "(3232)", "(3233)", "(3234)", "(3235)"]
        };

        internal static GS1AIData Ai_3240 { get; } = new()
        {
            Ai = "3240",
            Description = "Width, diameter, or second dimension, inches (variable measure trade item)",
            Title = "WIDTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3240 OR 3241 OR 3242 OR 3243 OR 3244 OR 3245",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)"]
        };

        internal static GS1AIData Ai_3241 { get; } = new()
        {
            Ai = "3241",
            Description = "Width, diameter, or second dimension, inches (variable measure trade item)",
            Title = "WIDTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3240 OR 3241 OR 3242 OR 3243 OR 3244 OR 3245",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)"]
        };

        internal static GS1AIData Ai_3242 { get; } = new()
        {
            Ai = "3242",
            Description = "Width, diameter, or second dimension, inches (variable measure trade item)",
            Title = "WIDTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3240 OR 3241 OR 3242 OR 3243 OR 3244 OR 3245",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)"]
        };

        internal static GS1AIData Ai_3243 { get; } = new()
        {
            Ai = "3243",
            Description = "Width, diameter, or second dimension, inches (variable measure trade item)",
            Title = "WIDTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3240 OR 3241 OR 3242 OR 3243 OR 3244 OR 3245",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)"]
        };

        internal static GS1AIData Ai_3244 { get; } = new()
        {
            Ai = "3244",
            Description = "Width, diameter, or second dimension, inches (variable measure trade item)",
            Title = "WIDTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3240 OR 3241 OR 3242 OR 3243 OR 3244 OR 3245",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)"]
        };

        internal static GS1AIData Ai_3245 { get; } = new()
        {
            Ai = "3245",
            Description = "Width, diameter, or second dimension, inches (variable measure trade item)",
            Title = "WIDTH (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3240 OR 3241 OR 3242 OR 3243 OR 3244 OR 3245",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3240)", "(3241)", "(3242)", "(3243)", "(3244)", "(3245)"]
        };

        internal static GS1AIData Ai_3250 { get; } = new()
        {
            Ai = "3250",
            Description = "Width, diameter, or second dimension, feet (variable measure trade item)",
            Title = "WIDTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3250 OR 3251 OR 3252 OR 3253 OR 3254 OR 3255",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)"]
        };

        internal static GS1AIData Ai_3251 { get; } = new()
        {
            Ai = "3251",
            Description = "Width, diameter, or second dimension, feet (variable measure trade item)",
            Title = "WIDTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3250 OR 3251 OR 3252 OR 3253 OR 3254 OR 3255",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)"]
        };

        internal static GS1AIData Ai_3252 { get; } = new()
        {
            Ai = "3252",
            Description = "Width, diameter, or second dimension, feet (variable measure trade item)",
            Title = "WIDTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3250 OR 3251 OR 3252 OR 3253 OR 3254 OR 3255",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)"]
        };

        internal static GS1AIData Ai_3253 { get; } = new()
        {
            Ai = "3253",
            Description = "Width, diameter, or second dimension, feet (variable measure trade item)",
            Title = "WIDTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3250 OR 3251 OR 3252 OR 3253 OR 3254 OR 3255",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)"]
        };

        internal static GS1AIData Ai_3254 { get; } = new()
        {
            Ai = "3254",
            Description = "Width, diameter, or second dimension, feet (variable measure trade item)",
            Title = "WIDTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3250 OR 3251 OR 3252 OR 3253 OR 3254 OR 3255",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)"]
        };

        internal static GS1AIData Ai_3255 { get; } = new()
        {
            Ai = "3255",
            Description = "Width, diameter, or second dimension, feet (variable measure trade item)",
            Title = "WIDTH (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3250 OR 3251 OR 3252 OR 3253 OR 3254 OR 3255",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3250)", "(3251)", "(3252)", "(3253)", "(3254)", "(3255)"]
        };

        internal static GS1AIData Ai_3260 { get; } = new()
        {
            Ai = "3260",
            Description = "Width, diameter, or second dimension, yards (variable measure trade item)",
            Title = "WIDTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3260 OR 3261 OR 3262 OR 3263 OR 3264 OR 3265",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)"]
        };

        internal static GS1AIData Ai_3261 { get; } = new()
        {
            Ai = "3261",
            Description = "Width, diameter, or second dimension, yards (variable measure trade item)",
            Title = "WIDTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3260 OR 3261 OR 3262 OR 3263 OR 3264 OR 3265",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)"]
        };

        internal static GS1AIData Ai_3262 { get; } = new()
        {
            Ai = "3262",
            Description = "Width, diameter, or second dimension, yards (variable measure trade item)",
            Title = "WIDTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3260 OR 3261 OR 3262 OR 3263 OR 3264 OR 3265",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)"]
        };

        internal static GS1AIData Ai_3263 { get; } = new()
        {
            Ai = "3263",
            Description = "Width, diameter, or second dimension, yards (variable measure trade item)",
            Title = "WIDTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3260 OR 3261 OR 3262 OR 3263 OR 3264 OR 3265",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)"]
        };

        internal static GS1AIData Ai_3264 { get; } = new()
        {
            Ai = "3264",
            Description = "Width, diameter, or second dimension, yards (variable measure trade item)",
            Title = "WIDTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3260 OR 3261 OR 3262 OR 3263 OR 3264 OR 3265",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)"]
        };

        internal static GS1AIData Ai_3265 { get; } = new()
        {
            Ai = "3265",
            Description = "Width, diameter, or second dimension, yards (variable measure trade item)",
            Title = "WIDTH (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3260 OR 3261 OR 3262 OR 3263 OR 3264 OR 3265",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3260)", "(3261)", "(3262)", "(3263)", "(3264)", "(3265)"]
        };

        internal static GS1AIData Ai_3270 { get; } = new()
        {
            Ai = "3270",
            Description = "Depth, thickness, height, or third dimension, inches (variable measure trade item)",
            Title = "HEIGHT (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3270 OR 3271 OR 3272 OR 3273 OR 3274 OR 3275",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)"]
        };

        internal static GS1AIData Ai_3271 { get; } = new()
        {
            Ai = "3271",
            Description = "Depth, thickness, height, or third dimension, inches (variable measure trade item)",
            Title = "HEIGHT (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3270 OR 3271 OR 3272 OR 3273 OR 3274 OR 3275",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)"]
        };

        internal static GS1AIData Ai_3272 { get; } = new()
        {
            Ai = "3272",
            Description = "Depth, thickness, height, or third dimension, inches (variable measure trade item)",
            Title = "HEIGHT (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3270 OR 3271 OR 3272 OR 3273 OR 3274 OR 3275",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)"]
        };

        internal static GS1AIData Ai_3273 { get; } = new()
        {
            Ai = "3273",
            Description = "Depth, thickness, height, or third dimension, inches (variable measure trade item)",
            Title = "HEIGHT (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3270 OR 3271 OR 3272 OR 3273 OR 3274 OR 3275",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)"]
        };

        internal static GS1AIData Ai_3274 { get; } = new()
        {
            Ai = "3274",
            Description = "Depth, thickness, height, or third dimension, inches (variable measure trade item)",
            Title = "HEIGHT (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3270 OR 3271 OR 3272 OR 3273 OR 3274 OR 3275",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)"]
        };

        internal static GS1AIData Ai_3275 { get; } = new()
        {
            Ai = "3275",
            Description = "Depth, thickness, height, or third dimension, inches (variable measure trade item)",
            Title = "HEIGHT (in)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3270 OR 3271 OR 3272 OR 3273 OR 3274 OR 3275",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3270)", "(3271)", "(3272)", "(3273)", "(3274)", "(3275)"]
        };

        internal static GS1AIData Ai_3280 { get; } = new()
        {
            Ai = "3280",
            Description = "Depth, thickness, height, or third dimension, feet (variable measure trade item)",
            Title = "HEIGHT (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3280 OR 3281 OR 3282 OR 3283 OR 3284 OR 3285",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)"]
        };

        internal static GS1AIData Ai_3281 { get; } = new()
        {
            Ai = "3281",
            Description = "Depth, thickness, height, or third dimension, feet (variable measure trade item)",
            Title = "HEIGHT (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3280 OR 3281 OR 3282 OR 3283 OR 3284 OR 3285",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)"]
        };

        internal static GS1AIData Ai_3282 { get; } = new()
        {
            Ai = "3282",
            Description = "Depth, thickness, height, or third dimension, feet (variable measure trade item)",
            Title = "HEIGHT (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3280 OR 3281 OR 3282 OR 3283 OR 3284 OR 3285",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)"]
        };

        internal static GS1AIData Ai_3283 { get; } = new()
        {
            Ai = "3283",
            Description = "Depth, thickness, height, or third dimension, feet (variable measure trade item)",
            Title = "HEIGHT (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3280 OR 3281 OR 3282 OR 3283 OR 3284 OR 3285",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)"]
        };

        internal static GS1AIData Ai_3284 { get; } = new()
        {
            Ai = "3284",
            Description = "Depth, thickness, height, or third dimension, feet (variable measure trade item)",
            Title = "HEIGHT (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3280 OR 3281 OR 3282 OR 3283 OR 3284 OR 3285",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)"]
        };

        internal static GS1AIData Ai_3285 { get; } = new()
        {
            Ai = "3285",
            Description = "Depth, thickness, height, or third dimension, feet (variable measure trade item)",
            Title = "HEIGHT (ft)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3280 OR 3281 OR 3282 OR 3283 OR 3284 OR 3285",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3280)", "(3281)", "(3282)", "(3283)", "(3284)", "(3285)"]
        };

        internal static GS1AIData Ai_3290 { get; } = new()
        {
            Ai = "3290",
            Description = "Depth, thickness, height, or third dimension, yards (variable measure trade item)",
            Title = "HEIGHT (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3290 OR 3291 OR 3292 OR 3293 OR 3294 OR 3295",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)"]
        };

        internal static GS1AIData Ai_3291 { get; } = new()
        {
            Ai = "3291",
            Description = "Depth, thickness, height, or third dimension, yards (variable measure trade item)",
            Title = "HEIGHT (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3290 OR 3291 OR 3292 OR 3293 OR 3294 OR 3295",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)"]
        };

        internal static GS1AIData Ai_3292 { get; } = new()
        {
            Ai = "3292",
            Description = "Depth, thickness, height, or third dimension, yards (variable measure trade item)",
            Title = "HEIGHT (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3290 OR 3291 OR 3292 OR 3293 OR 3294 OR 3295",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)"]
        };
        internal static GS1AIData Ai_3293 { get; } = new()
        {
            Ai = "3293",
            Description = "Depth, thickness, height, or third dimension, yards (variable measure trade item)",
            Title = "HEIGHT (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3290 OR 3291 OR 3292 OR 3293 OR 3294 OR 3295",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)"]
        };

        internal static GS1AIData Ai_3294 { get; } = new()
        {
            Ai = "3294",
            Description = "Depth, thickness, height, or third dimension, yards (variable measure trade item)",
            Title = "HEIGHT (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3290 OR 3291 OR 3292 OR 3293 OR 3294 OR 3295",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)"]
        };

        internal static GS1AIData Ai_3295 { get; } = new()
        {
            Ai = "3295",
            Description = "Depth, thickness, height, or third dimension, yards (variable measure trade item)",
            Title = "HEIGHT (yd)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3290 OR 3291 OR 3292 OR 3293 OR 3294 OR 3295",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3290)", "(3291)", "(3292)", "(3293)", "(3294)", "(3295)"]
        };

        internal static GS1AIData Ai_3300 { get; } = new()
        {
            Ai = "3300",
            Description = "Logistic weight, kilograms",
            Title = "GROSS WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3300 OR 3301 OR 3302 OR 3303 OR 3304 OR 3305",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)"]
        };

        internal static GS1AIData Ai_3301 { get; } = new()
        {
            Ai = "3301",
            Description = "Logistic weight, kilograms",
            Title = "GROSS WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3300 OR 3301 OR 3302 OR 3303 OR 3304 OR 3305",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)"]
        };

        internal static GS1AIData Ai_3302 { get; } = new()
        {
            Ai = "3302",
            Description = "Logistic weight, kilograms",
            Title = "GROSS WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3300 OR 3301 OR 3302 OR 3303 OR 3304 OR 3305",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)"]
        };

        internal static GS1AIData Ai_3303 { get; } = new()
        {
            Ai = "3303",
            Description = "Logistic weight, kilograms",
            Title = "GROSS WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3300 OR 3301 OR 3302 OR 3303 OR 3304 OR 3305",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)"]
        };

        internal static GS1AIData Ai_3304 { get; } = new()
        {
            Ai = "3304",
            Description = "Logistic weight, kilograms",
            Title = "GROSS WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3300 OR 3301 OR 3302 OR 3303 OR 3304 OR 3305",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)"]
        };

        internal static GS1AIData Ai_3305 { get; } = new()
        {
            Ai = "3305",
            Description = "Logistic weight, kilograms",
            Title = "GROSS WEIGHT (kg)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3300 OR 3301 OR 3302 OR 3303 OR 3304 OR 3305",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3300)", "(3301)", "(3302)", "(3303)", "(3304)", "(3305)"]
        };

        internal static GS1AIData Ai_3310 { get; } = new()
        {
            Ai = "3310",
            Description = "Length or first dimension, metres",
            Title = "LENGTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3310 OR 3311 OR 3312 OR 3313 OR 3314 OR 3315",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)"]
        };

        internal static GS1AIData Ai_3311 { get; } = new()
        {
            Ai = "3311",
            Description = "Length or first dimension, metres",
            Title = "LENGTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3310 OR 3311 OR 3312 OR 3313 OR 3314 OR 3315",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)"]
        };

        internal static GS1AIData Ai_3312 { get; } = new()
        {
            Ai = "3312",
            Description = "Length or first dimension, metres",
            Title = "LENGTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3310 OR 3311 OR 3312 OR 3313 OR 3314 OR 3315",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)"]
        };

        internal static GS1AIData Ai_3313 { get; } = new()
        {
            Ai = "3313",
            Description = "Length or first dimension, metres",
            Title = "LENGTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3310 OR 3311 OR 3312 OR 3313 OR 3314 OR 3315",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)"]
        };

        internal static GS1AIData Ai_3314 { get; } = new()
        {
            Ai = "3314",
            Description = "Length or first dimension, metres",
            Title = "LENGTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3310 OR 3311 OR 3312 OR 3313 OR 3314 OR 3315",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)"]
        };

        internal static GS1AIData Ai_3315 { get; } = new()
        {
            Ai = "3315",
            Description = "Length or first dimension, metres",
            Title = "LENGTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3310 OR 3311 OR 3312 OR 3313 OR 3314 OR 3315",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3310)", "(3311)", "(3312)", "(3313)", "(3314)", "(3315)"]
        };

        internal static GS1AIData Ai_3320 { get; } = new()
        {
            Ai = "3320",
            Description = "Width, diameter, or second dimension, metres",
            Title = "WIDTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3320 OR 3321 OR 3322 OR 3323 OR 3324 OR 3325",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)"]
        };

        internal static GS1AIData Ai_3321 { get; } = new()
        {
            Ai = "3321",
            Description = "Width, diameter, or second dimension, metres",
            Title = "WIDTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3320 OR 3321 OR 3322 OR 3323 OR 3324 OR 3325",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)"]
        };

        internal static GS1AIData Ai_3322 { get; } = new()
        {
            Ai = "3322",
            Description = "Width, diameter, or second dimension, metres",
            Title = "WIDTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3320 OR 3321 OR 3322 OR 3323 OR 3324 OR 3325",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)"]
        };

        internal static GS1AIData Ai_3323 { get; } = new()
        {
            Ai = "3323",
            Description = "Width, diameter, or second dimension, metres",
            Title = "WIDTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3320 OR 3321 OR 3322 OR 3323 OR 3324 OR 3325",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)"]
        };

        internal static GS1AIData Ai_3324 { get; } = new()
        {
            Ai = "3324",
            Description = "Width, diameter, or second dimension, metres",
            Title = "WIDTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3320 OR 3321 OR 3322 OR 3323 OR 3324 OR 3325",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)"]
        };

        internal static GS1AIData Ai_3325 { get; } = new()
        {
            Ai = "3325",
            Description = "Width, diameter, or second dimension, metres",
            Title = "WIDTH (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3320 OR 3321 OR 3322 OR 3323 OR 3324 OR 3325",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3320)", "(3321)", "(3322)", "(3323)", "(3324)", "(3325)"]
        };

        internal static GS1AIData Ai_3330 { get; } = new()
        {
            Ai = "3330",
            Description = "Depth, thickness, height, or third dimension, metres",
            Title = "HEIGHT (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3330 OR 3331 OR 3332 OR 3333 OR 3334 OR 3335",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)"]
        };

        internal static GS1AIData Ai_3331 { get; } = new()
        {
            Ai = "3331",
            Description = "Depth, thickness, height, or third dimension, metres",
            Title = "HEIGHT (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3330 OR 3331 OR 3332 OR 3333 OR 3334 OR 3335",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)"]
        };

        internal static GS1AIData Ai_3332 { get; } = new()
        {
            Ai = "3332",
            Description = "Depth, thickness, height, or third dimension, metres",
            Title = "HEIGHT (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3330 OR 3331 OR 3332 OR 3333 OR 3334 OR 3335",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)"]
        };

        internal static GS1AIData Ai_3333 { get; } = new()
        {
            Ai = "3333",
            Description = "Depth, thickness, height, or third dimension, metres",
            Title = "HEIGHT (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3330 OR 3331 OR 3332 OR 3333 OR 3334 OR 3335",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)"]
        };

        internal static GS1AIData Ai_3334 { get; } = new()
        {
            Ai = "3334",
            Description = "Depth, thickness, height, or third dimension, metres",
            Title = "HEIGHT (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3330 OR 3331 OR 3332 OR 3333 OR 3334 OR 3335",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)"]
        };

        internal static GS1AIData Ai_3335 { get; } = new()
        {
            Ai = "3335",
            Description = "Depth, thickness, height, or third dimension, metres",
            Title = "HEIGHT (m), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3330 OR 3331 OR 3332 OR 3333 OR 3334 OR 3335",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3330)", "(3331)", "(3332)", "(3333)", "(3334)", "(3335)"]
        };

        internal static GS1AIData Ai_3340 { get; } = new()
        {
            Ai = "3340",
            Description = "Area, square metres",
            Title = "AREA (m2), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3340 OR 3341 OR 3342 OR 3343 OR 3344 OR 3345",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)"]
        };

        internal static GS1AIData Ai_3341 { get; } = new()
        {
            Ai = "3341",
            Description = "Area, square metres",
            Title = "AREA (m2), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3340 OR 3341 OR 3342 OR 3343 OR 3344 OR 3345",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)"]
        };

        internal static GS1AIData Ai_3342 { get; } = new()
        {
            Ai = "3342",
            Description = "Area, square metres",
            Title = "AREA (m2), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3340 OR 3341 OR 3342 OR 3343 OR 3344 OR 3345",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)"]
        };

        internal static GS1AIData Ai_3343 { get; } = new()
        {
            Ai = "3343",
            Description = "Area, square metres",
            Title = "AREA (m2), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3340 OR 3341 OR 3342 OR 3343 OR 3344 OR 3345",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)"]
        };

        internal static GS1AIData Ai_3344 { get; } = new()
        {
            Ai = "3344",
            Description = "Area, square metres",
            Title = "AREA (m2), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3340 OR 3341 OR 3342 OR 3343 OR 3344 OR 3345",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)"]
        };

        internal static GS1AIData Ai_3345 { get; } = new()
        {
            Ai = "3345",
            Description = "Area, square metres",
            Title = "AREA (m2), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3340 OR 3341 OR 3342 OR 3343 OR 3344 OR 3345",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3340)", "(3341)", "(3342)", "(3343)", "(3344)", "(3345)"]
        };

        internal static GS1AIData Ai_3350 { get; } = new()
        {
            Ai = "3350",
            Description = "Logistic volume, litres",
            Title = "VOLUME (l), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3350 OR 3351 OR 3352 OR 3353 OR 3354 OR 3355",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)"]
        };

        internal static GS1AIData Ai_3351 { get; } = new()
        {
            Ai = "3351",
            Description = "Logistic volume, litres",
            Title = "VOLUME (l), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3350 OR 3351 OR 3352 OR 3353 OR 3354 OR 3355",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)"]
        };

        internal static GS1AIData Ai_3352 { get; } = new()
        {
            Ai = "3352",
            Description = "Logistic volume, litres",
            Title = "VOLUME (l), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3350 OR 3351 OR 3352 OR 3353 OR 3354 OR 3355",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)"]
        };

        internal static GS1AIData Ai_3353 { get; } = new()
        {
            Ai = "3353",
            Description = "Logistic volume, litres",
            Title = "VOLUME (l), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3350 OR 3351 OR 3352 OR 3353 OR 3354 OR 3355",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)"]
        };

        internal static GS1AIData Ai_3354 { get; } = new()
        {
            Ai = "3354",
            Description = "Logistic volume, litres",
            Title = "VOLUME (l), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3350 OR 3351 OR 3352 OR 3353 OR 3354 OR 3355",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)"]
        };

        internal static GS1AIData Ai_3355 { get; } = new()
        {
            Ai = "3355",
            Description = "Logistic volume, litres",
            Title = "VOLUME (l), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3350 OR 3351 OR 3352 OR 3353 OR 3354 OR 3355",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3350)", "(3351)", "(3352)", "(3353)", "(3354)", "(3355)"]
        };

        internal static GS1AIData Ai_3360 { get; } = new()
        {
            Ai = "3360",
            Description = "Logistic volume, cubic metres",
            Title = "VOLUME (m3), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3360 OR 3361 OR 3362 OR 3363 OR 3364 OR 3365",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)"]
        };

        internal static GS1AIData Ai_3361 { get; } = new()
        {
            Ai = "3361",
            Description = "Logistic volume, cubic metres",
            Title = "VOLUME (m3), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3360 OR 3361 OR 3362 OR 3363 OR 3364 OR 3365",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)"]
        };

        internal static GS1AIData Ai_3362 { get; } = new()
        {
            Ai = "3362",
            Description = "Logistic volume, cubic metres",
            Title = "VOLUME (m3), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3360 OR 3361 OR 3362 OR 3363 OR 3364 OR 3365",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)"]
        };

        internal static GS1AIData Ai_3363 { get; } = new()
        {
            Ai = "3363",
            Description = "Logistic volume, cubic metres",
            Title = "VOLUME (m3), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3360 OR 3361 OR 3362 OR 3363 OR 3364 OR 3365",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)"]
        };

        internal static GS1AIData Ai_3364 { get; } = new()
        {
            Ai = "3364",
            Description = "Logistic volume, cubic metres",
            Title = "VOLUME (m3), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3360 OR 3361 OR 3362 OR 3363 OR 3364 OR 3365",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)"]
        };

        internal static GS1AIData Ai_3365 { get; } = new()
        {
            Ai = "3365",
            Description = "Logistic volume, cubic metres",
            Title = "VOLUME (m3), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3360 OR 3361 OR 3362 OR 3363 OR 3364 OR 3365",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3360)", "(3361)", "(3362)", "(3363)", "(3364)", "(3365)"]
        };

        internal static GS1AIData Ai_3370 { get; } = new()
        {
            Ai = "3370",
            Description = "Kilograms per square metre",
            Title = "KG PER m²",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "01",
            Invalid = "3370 OR 3371 OR 3372 OR 3373 OR 3374 OR 3375",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListInvalidAppId = ["(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)"]
        };

        internal static GS1AIData Ai_3371 { get; } = new()
        {
            Ai = "3371",
            Description = "Kilograms per square metre",
            Title = "KG PER m²",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "01",
            Invalid = "3370 OR 3371 OR 3372 OR 3373 OR 3374 OR 3375",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListInvalidAppId = ["(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)"]
        };

        internal static GS1AIData Ai_3372 { get; } = new()
        {
            Ai = "3372",
            Description = "Kilograms per square metre",
            Title = "KG PER m²",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "01",
            Invalid = "3370 OR 3371 OR 3372 OR 3373 OR 3374 OR 3375",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListInvalidAppId = ["(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)"]
        };

        internal static GS1AIData Ai_3373 { get; } = new()
        {
            Ai = "3373",
            Description = "Kilograms per square metre",
            Title = "KG PER m²",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "01",
            Invalid = "3370 OR 3371 OR 3372 OR 3373 OR 3374 OR 3375",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListInvalidAppId = ["(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)"]
        };

        internal static GS1AIData Ai_3374 { get; } = new()
        {
            Ai = "3374",
            Description = "Kilograms per square metre",
            Title = "KG PER m²",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "01",
            Invalid = "3370 OR 3371 OR 3372 OR 3373 OR 3374 OR 3375",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListInvalidAppId = ["(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)"]
        };

        internal static GS1AIData Ai_3375 { get; } = new()
        {
            Ai = "3375",
            Description = "Kilograms per square metre",
            Title = "KG PER m²",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "01",
            Invalid = "3370 OR 3371 OR 3372 OR 3373 OR 3374 OR 3375",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"],
            ListInvalidAppId = ["(3370)", "(3371)", "(3372)", "(3373)", "(3374)", "(3375)"]
        };

        internal static GS1AIData Ai_3400 { get; } = new()
        {
            Ai = "3400",
            Description = "Logistic weight, pounds",
            Title = "GROSS WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3400 OR 3401 OR 3402 OR 3403 OR 3404 OR 3405",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)"]
        };

        internal static GS1AIData Ai_3401 { get; } = new()
        {
            Ai = "3401",
            Description = "Logistic weight, pounds",
            Title = "GROSS WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3400 OR 3401 OR 3402 OR 3403 OR 3404 OR 3405",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)"]
        };

        internal static GS1AIData Ai_3402 { get; } = new()
        {
            Ai = "3402",
            Description = "Logistic weight, pounds",
            Title = "GROSS WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3400 OR 3401 OR 3402 OR 3403 OR 3404 OR 3405",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)"]
        };

        internal static GS1AIData Ai_3403 { get; } = new()
        {
            Ai = "3403",
            Description = "Logistic weight, pounds",
            Title = "GROSS WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3400 OR 3401 OR 3402 OR 3403 OR 3404 OR 3405",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)"]
        };

        internal static GS1AIData Ai_3404 { get; } = new()
        {
            Ai = "3404",
            Description = "Logistic weight, pounds",
            Title = "GROSS WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3400 OR 3401 OR 3402 OR 3403 OR 3404 OR 3405",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)"]
        };

        internal static GS1AIData Ai_3405 { get; } = new()
        {
            Ai = "3405",
            Description = "Logistic weight, pounds",
            Title = "GROSS WEIGHT (lb)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3400 OR 3401 OR 3402 OR 3403 OR 3404 OR 3405",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3400)", "(3401)", "(3402)", "(3403)", "(3404)", "(3405)"]
        };

        internal static GS1AIData Ai_3410 { get; } = new()
        {
            Ai = "3410",
            Description = "Length or first dimension, inches",
            Title = "LENGTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3410 OR 3411 OR 3412 OR 3413 OR 3414 OR 3415",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)"]
        };

        internal static GS1AIData Ai_3411 { get; } = new()
        {
            Ai = "3411",
            Description = "Length or first dimension, inches",
            Title = "LENGTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3410 OR 3411 OR 3412 OR 3413 OR 3414 OR 3415",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)"]
        };

        internal static GS1AIData Ai_3412 { get; } = new()
        {
            Ai = "3412",
            Description = "Length or first dimension, inches",
            Title = "LENGTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3410 OR 3411 OR 3412 OR 3413 OR 3414 OR 3415",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)"]
        };

        internal static GS1AIData Ai_3413 { get; } = new()
        {
            Ai = "3413",
            Description = "Length or first dimension, inches",
            Title = "LENGTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3410 OR 3411 OR 3412 OR 3413 OR 3414 OR 3415",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)"]
        };

        internal static GS1AIData Ai_3414 { get; } = new()
        {
            Ai = "3414",
            Description = "Length or first dimension, inches",
            Title = "LENGTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3410 OR 3411 OR 3412 OR 3413 OR 3414 OR 3415",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)"]
        };

        internal static GS1AIData Ai_3415 { get; } = new()
        {
            Ai = "3415",
            Description = "Length or first dimension, inches",
            Title = "LENGTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3410 OR 3411 OR 3412 OR 3413 OR 3414 OR 3415",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3410)", "(3411)", "(3412)", "(3413)", "(3414)", "(3415)"]
        };

        internal static GS1AIData Ai_3420 { get; } = new()
        {
            Ai = "3420",
            Description = "Length or first dimension, feet",
            Title = "LENGTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3420 OR 3421 OR 3422 OR 3423 OR 3424 OR 3425",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)"]
        };

        internal static GS1AIData Ai_3421 { get; } = new()
        {
            Ai = "3421",
            Description = "Length or first dimension, feet",
            Title = "LENGTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3420 OR 3421 OR 3422 OR 3423 OR 3424 OR 3425",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)"]
        };

        internal static GS1AIData Ai_3422 { get; } = new()
        {
            Ai = "3422",
            Description = "Length or first dimension, feet",
            Title = "LENGTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3420 OR 3421 OR 3422 OR 3423 OR 3424 OR 3425",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)"]
        };

        internal static GS1AIData Ai_3423 { get; } = new()
        {
            Ai = "3423",
            Description = "Length or first dimension, feet",
            Title = "LENGTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3420 OR 3421 OR 3422 OR 3423 OR 3424 OR 3425",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)"]
        };

        internal static GS1AIData Ai_3424 { get; } = new()
        {
            Ai = "3424",
            Description = "Length or first dimension, feet",
            Title = "LENGTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3420 OR 3421 OR 3422 OR 3423 OR 3424 OR 3425",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)"]
        };

        internal static GS1AIData Ai_3425 { get; } = new()
        {
            Ai = "3425",
            Description = "Length or first dimension, feet",
            Title = "LENGTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3420 OR 3421 OR 3422 OR 3423 OR 3424 OR 3425",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3420)", "(3421)", "(3422)", "(3423)", "(3424)", "(3425)"]
        };

        internal static GS1AIData Ai_3430 { get; } = new()
        {
            Ai = "3430",
            Description = "Length or first dimension, yards",
            Title = "LENGTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3430 OR 3431 OR 3432 OR 3433 OR 3434 OR 3435",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)"]
        };

        internal static GS1AIData Ai_3431 { get; } = new()
        {
            Ai = "3431",
            Description = "Length or first dimension, yards",
            Title = "LENGTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3430 OR 3431 OR 3432 OR 3433 OR 3434 OR 3435",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)"]
        };

        internal static GS1AIData Ai_3432 { get; } = new()
        {
            Ai = "3432",
            Description = "Length or first dimension, yards",
            Title = "LENGTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3430 OR 3431 OR 3432 OR 3433 OR 3434 OR 3435",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)"]
        };

        internal static GS1AIData Ai_3433 { get; } = new()
        {
            Ai = "3433",
            Description = "Length or first dimension, yards",
            Title = "LENGTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3430 OR 3431 OR 3432 OR 3433 OR 3434 OR 3435",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)"]
        };

        internal static GS1AIData Ai_3434 { get; } = new()
        {
            Ai = "3434",
            Description = "Length or first dimension, yards",
            Title = "LENGTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3430 OR 3431 OR 3432 OR 3433 OR 3434 OR 3435",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)"]
        };

        internal static GS1AIData Ai_3435 { get; } = new()
        {
            Ai = "3435",
            Description = "Length or first dimension, yards",
            Title = "LENGTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3430 OR 3431 OR 3432 OR 3433 OR 3434 OR 3435",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3430)", "(3431)", "(3432)", "(3433)", "(3434)", "(3435)"]
        };

        internal static GS1AIData Ai_3440 { get; } = new()
        {
            Ai = "3440",
            Description = "Width, diameter, or second dimension, inches",
            Title = "WIDTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3440 OR 3441 OR 3442 OR 3443 OR 3444 OR 3445",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)"]
        };

        internal static GS1AIData Ai_3441 { get; } = new()
        {
            Ai = "3441",
            Description = "Width, diameter, or second dimension, inches",
            Title = "WIDTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3440 OR 3441 OR 3442 OR 3443 OR 3444 OR 3445",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)"]
        };

        internal static GS1AIData Ai_3442 { get; } = new()
        {
            Ai = "3442",
            Description = "Width, diameter, or second dimension, inches",
            Title = "WIDTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3440 OR 3441 OR 3442 OR 3443 OR 3444 OR 3445",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)"]
        };

        internal static GS1AIData Ai_3443 { get; } = new()
        {
            Ai = "3443",
            Description = "Width, diameter, or second dimension, inches",
            Title = "WIDTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3440 OR 3441 OR 3442 OR 3443 OR 3444 OR 3445",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)"]
        };

        internal static GS1AIData Ai_3444 { get; } = new()
        {
            Ai = "3444",
            Description = "Width, diameter, or second dimension, inches",
            Title = "WIDTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3440 OR 3441 OR 3442 OR 3443 OR 3444 OR 3445",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)"]
        };

        internal static GS1AIData Ai_3445 { get; } = new()
        {
            Ai = "3445",
            Description = "Width, diameter, or second dimension, inches",
            Title = "WIDTH (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3440 OR 3441 OR 3442 OR 3443 OR 3444 OR 3445",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3440)", "(3441)", "(3442)", "(3443)", "(3444)", "(3445)"]
        };

        internal static GS1AIData Ai_3450 { get; } = new()
        {
            Ai = "3450",
            Description = "Width, diameter, or second dimension, feet",
            Title = "WIDTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3450 OR 3451 OR 3452 OR 3453 OR 3454 OR 3455",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)"]
        };

        internal static GS1AIData Ai_3451 { get; } = new()
        {
            Ai = "3451",
            Description = "Width, diameter, or second dimension, feet",
            Title = "WIDTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3450 OR 3451 OR 3452 OR 3453 OR 3454 OR 3455",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)"]
        };

        internal static GS1AIData Ai_3452 { get; } = new()
        {
            Ai = "3452",
            Description = "Width, diameter, or second dimension, feet",
            Title = "WIDTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3450 OR 3451 OR 3452 OR 3453 OR 3454 OR 3455",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)"]
        };

        internal static GS1AIData Ai_3453 { get; } = new()
        {
            Ai = "3453",
            Description = "Width, diameter, or second dimension, feet",
            Title = "WIDTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3450 OR 3451 OR 3452 OR 3453 OR 3454 OR 3455",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)"]
        };

        internal static GS1AIData Ai_3454 { get; } = new()
        {
            Ai = "3454",
            Description = "Width, diameter, or second dimension, feet",
            Title = "WIDTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3450 OR 3451 OR 3452 OR 3453 OR 3454 OR 3455",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)"]
        };

        internal static GS1AIData Ai_3455 { get; } = new()
        {
            Ai = "3455",
            Description = "Width, diameter, or second dimension, feet",
            Title = "WIDTH (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3450 OR 3451 OR 3452 OR 3453 OR 3454 OR 3455",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3450)", "(3451)", "(3452)", "(3453)", "(3454)", "(3455)"]
        };

        internal static GS1AIData Ai_3460 { get; } = new()
        {
            Ai = "3460",
            Description = "Width, diameter, or second dimension, yard",
            Title = "WIDTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3460 OR 3461 OR 3462 OR 3463 OR 3464 OR 3465",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)"]
        };

        internal static GS1AIData Ai_3461 { get; } = new()
        {
            Ai = "3461",
            Description = "Width, diameter, or second dimension, yard",
            Title = "WIDTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3460 OR 3461 OR 3462 OR 3463 OR 3464 OR 3465",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)"]
        };

        internal static GS1AIData Ai_3462 { get; } = new()
        {
            Ai = "3462",
            Description = "Width, diameter, or second dimension, yard",
            Title = "WIDTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3460 OR 3461 OR 3462 OR 3463 OR 3464 OR 3465",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)"]
        };

        internal static GS1AIData Ai_3463 { get; } = new()
        {
            Ai = "3463",
            Description = "Width, diameter, or second dimension, yard",
            Title = "WIDTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3460 OR 3461 OR 3462 OR 3463 OR 3464 OR 3465",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)"]
        };

        internal static GS1AIData Ai_3464 { get; } = new()
        {
            Ai = "3464",
            Description = "Width, diameter, or second dimension, yard",
            Title = "WIDTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3460 OR 3461 OR 3462 OR 3463 OR 3464 OR 3465",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)"]
        };

        internal static GS1AIData Ai_3465 { get; } = new()
        {
            Ai = "3465",
            Description = "Width, diameter, or second dimension, yard",
            Title = "WIDTH (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3460 OR 3461 OR 3462 OR 3463 OR 3464 OR 3465",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3460)", "(3461)", "(3462)", "(3463)", "(3464)", "(3465)"]
        };

        internal static GS1AIData Ai_3470 { get; } = new()
        {
            Ai = "3470",
            Description = "Depth, thickness, height, or third dimension, inches",
            Title = "HEIGHT (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3470 OR 3471 OR 3472 OR 3473 OR 3474 OR 3475",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)"]
        };

        internal static GS1AIData Ai_3471 { get; } = new()
        {
            Ai = "3471",
            Description = "Depth, thickness, height, or third dimension, inches",
            Title = "HEIGHT (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3470 OR 3471 OR 3472 OR 3473 OR 3474 OR 3475",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)"]
        };

        internal static GS1AIData Ai_3472 { get; } = new()
        {
            Ai = "3472",
            Description = "Depth, thickness, height, or third dimension, inches",
            Title = "HEIGHT (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3470 OR 3471 OR 3472 OR 3473 OR 3474 OR 3475",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)"]
        };

        internal static GS1AIData Ai_3473 { get; } = new()
        {
            Ai = "3473",
            Description = "Depth, thickness, height, or third dimension, inches",
            Title = "HEIGHT (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3470 OR 3471 OR 3472 OR 3473 OR 3474 OR 3475",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)"]
        };

        internal static GS1AIData Ai_3474 { get; } = new()
        {
            Ai = "3474",
            Description = "Depth, thickness, height, or third dimension, inches",
            Title = "HEIGHT (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3470 OR 3471 OR 3472 OR 3473 OR 3474 OR 3475",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)"]
        };

        internal static GS1AIData Ai_3475 { get; } = new()
        {
            Ai = "3475",
            Description = "Depth, thickness, height, or third dimension, inches",
            Title = "HEIGHT (in), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3470 OR 3471 OR 3472 OR 3473 OR 3474 OR 3475",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3470)", "(3471)", "(3472)", "(3473)", "(3474)", "(3475)"]
        };

        internal static GS1AIData Ai_3480 { get; } = new()
        {
            Ai = "3480",
            Description = "Depth, thickness, height, or third dimension, feet",
            Title = "HEIGHT (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3480 OR 3481 OR 3482 OR 3483 OR 3484 OR 3485",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)"]
        };

        internal static GS1AIData Ai_3481 { get; } = new()
        {
            Ai = "3481",
            Description = "Depth, thickness, height, or third dimension, feet",
            Title = "HEIGHT (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3480 OR 3481 OR 3482 OR 3483 OR 3484 OR 3485",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)"]
        };

        internal static GS1AIData Ai_3482 { get; } = new()
        {
            Ai = "3482",
            Description = "Depth, thickness, height, or third dimension, feet",
            Title = "HEIGHT (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3480 OR 3481 OR 3482 OR 3483 OR 3484 OR 3485",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)"]
        };

        internal static GS1AIData Ai_3483 { get; } = new()
        {
            Ai = "3483",
            Description = "Depth, thickness, height, or third dimension, feet",
            Title = "HEIGHT (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3480 OR 3481 OR 3482 OR 3483 OR 3484 OR 3485",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)"]
        };

        internal static GS1AIData Ai_3484 { get; } = new()
        {
            Ai = "3484",
            Description = "Depth, thickness, height, or third dimension, feet",
            Title = "HEIGHT (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3480 OR 3481 OR 3482 OR 3483 OR 3484 OR 3485",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)"]
        };

        internal static GS1AIData Ai_3485 { get; } = new()
        {
            Ai = "3485",
            Description = "Depth, thickness, height, or third dimension, feet",
            Title = "HEIGHT (ft), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3480 OR 3481 OR 3482 OR 3483 OR 3484 OR 3485",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3480)", "(3481)", "(3482)", "(3483)", "(3484)", "(3485)"]
        };

        internal static GS1AIData Ai_3490 { get; } = new()
        {
            Ai = "3490",
            Description = "Depth, thickness, height, or third dimension, yards",
            Title = "HEIGHT (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3490 OR 3491 OR 3492 OR 3493 OR 3494 OR 3495",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)"]
        };

        internal static GS1AIData Ai_3491 { get; } = new()
        {
            Ai = "3491",
            Description = "Depth, thickness, height, or third dimension, yards",
            Title = "HEIGHT (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3490 OR 3491 OR 3492 OR 3493 OR 3494 OR 3495",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)"]
        };

        internal static GS1AIData Ai_3492 { get; } = new()
        {
            Ai = "3492",
            Description = "Depth, thickness, height, or third dimension, yards",
            Title = "HEIGHT (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3490 OR 3491 OR 3492 OR 3493 OR 3494 OR 3495",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)"]
        };

        internal static GS1AIData Ai_3493 { get; } = new()
        {
            Ai = "3493",
            Description = "Depth, thickness, height, or third dimension, yards",
            Title = "HEIGHT (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3490 OR 3491 OR 3492 OR 3493 OR 3494 OR 3495",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)"]
        };

        internal static GS1AIData Ai_3494 { get; } = new()
        {
            Ai = "3494",
            Description = "Depth, thickness, height, or third dimension, yards",
            Title = "HEIGHT (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3490 OR 3491 OR 3492 OR 3493 OR 3494 OR 3495",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)"]
        };

        internal static GS1AIData Ai_3495 { get; } = new()
        {
            Ai = "3495",
            Description = "Depth, thickness, height, or third dimension, yards",
            Title = "HEIGHT (yd), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3490 OR 3491 OR 3492 OR 3493 OR 3494 OR 3495",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3490)", "(3491)", "(3492)", "(3493)", "(3494)", "(3495)"]
        };

        internal static GS1AIData Ai_3500 { get; } = new()
        {
            Ai = "3500",
            Description = "Area, square inches (variable measure trade item)",
            Title = "AREA (in²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3500 OR 3501 OR 3502 OR 3503 OR 3504 OR 3505",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)"]
        };

        internal static GS1AIData Ai_3501 { get; } = new()
        {
            Ai = "3501",
            Description = "Area, square inches (variable measure trade item)",
            Title = "AREA (in²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3500 OR 3501 OR 3502 OR 3503 OR 3504 OR 3505",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)"]
        };

        internal static GS1AIData Ai_3502 { get; } = new()
        {
            Ai = "3502",
            Description = "Area, square inches (variable measure trade item)",
            Title = "AREA (in²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3500 OR 3501 OR 3502 OR 3503 OR 3504 OR 3505",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)"]
        };

        internal static GS1AIData Ai_3503 { get; } = new()
        {
            Ai = "3503",
            Description = "Area, square inches (variable measure trade item)",
            Title = "AREA (in²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3500 OR 3501 OR 3502 OR 3503 OR 3504 OR 3505",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)"]
        };

        internal static GS1AIData Ai_3504 { get; } = new()
        {
            Ai = "3504",
            Description = "Area, square inches (variable measure trade item)",
            Title = "AREA (in²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3500 OR 3501 OR 3502 OR 3503 OR 3504 OR 3505",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)"]
        };

        internal static GS1AIData Ai_3505 { get; } = new()
        {
            Ai = "3505",
            Description = "Area, square inches (variable measure trade item)",
            Title = "AREA (in²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3500 OR 3501 OR 3502 OR 3503 OR 3504 OR 3505",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3500)", "(3501)", "(3502)", "(3503)", "(3504)", "(3505)"]
        };

        internal static GS1AIData Ai_3510 { get; } = new()
        {
            Ai = "3510",
            Description = "Area, square feet (variable measure trade item)",
            Title = "AREA (ft²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3510 OR 3511 OR 3512 OR 3513 OR 3514 OR 3515",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)"]
        };

        internal static GS1AIData Ai_3511 { get; } = new()
        {
            Ai = "3511",
            Description = "Area, square feet (variable measure trade item)",
            Title = "AREA (ft²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3510 OR 3511 OR 3512 OR 3513 OR 3514 OR 3515",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)"]
        };

        internal static GS1AIData Ai_3512 { get; } = new()
        {
            Ai = "3512",
            Description = "Area, square feet (variable measure trade item)",
            Title = "AREA (ft²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3510 OR 3511 OR 3512 OR 3513 OR 3514 OR 3515",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)"]
        };

        internal static GS1AIData Ai_3513 { get; } = new()
        {
            Ai = "3513",
            Description = "Area, square feet (variable measure trade item)",
            Title = "AREA (ft²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3510 OR 3511 OR 3512 OR 3513 OR 3514 OR 3515",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)"]
        };

        internal static GS1AIData Ai_3514 { get; } = new()
        {
            Ai = "3514",
            Description = "Area, square feet (variable measure trade item)",
            Title = "AREA (ft²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3510 OR 3511 OR 3512 OR 3513 OR 3514 OR 3515",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)"]
        };

        internal static GS1AIData Ai_3515 { get; } = new()
        {
            Ai = "3515",
            Description = "Area, square feet (variable measure trade item)",
            Title = "AREA (ft²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3510 OR 3511 OR 3512 OR 3513 OR 3514 OR 3515",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3510)", "(3511)", "(3512)", "(3513)", "(3514)", "(3515)"]
        };

        internal static GS1AIData Ai_3520 { get; } = new()
        {
            Ai = "3520",
            Description = "Area, square yards (variable measure trade item)",
            Title = "AREA (yd²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3520 OR 3521 OR 3522 OR 3523 OR 3524 OR 3525",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)"]
        };

        internal static GS1AIData Ai_3521 { get; } = new()
        {
            Ai = "3521",
            Description = "Area, square yards (variable measure trade item)",
            Title = "AREA (yd²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3520 OR 3521 OR 3522 OR 3523 OR 3524 OR 3525",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)"]
        };

        internal static GS1AIData Ai_3522 { get; } = new()
        {
            Ai = "3522",
            Description = "Area, square yards (variable measure trade item)",
            Title = "AREA (yd²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3520 OR 3521 OR 3522 OR 3523 OR 3524 OR 3525",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)"]
        };

        internal static GS1AIData Ai_3523 { get; } = new()
        {
            Ai = "3523",
            Description = "Area, square yards (variable measure trade item)",
            Title = "AREA (yd²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3520 OR 3521 OR 3522 OR 3523 OR 3524 OR 3525",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)"]
        };

        internal static GS1AIData Ai_3524 { get; } = new()
        {
            Ai = "3524",
            Description = "Area, square yards (variable measure trade item)",
            Title = "AREA (yd²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3520 OR 3521 OR 3522 OR 3523 OR 3524 OR 3525",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)"]
        };

        internal static GS1AIData Ai_3525 { get; } = new()
        {
            Ai = "3525",
            Description = "Area, square yards (variable measure trade item)",
            Title = "AREA (yd²)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3520 OR 3521 OR 3522 OR 3523 OR 3524 OR 3525",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3520)", "(3521)", "(3522)", "(3523)", "(3524)", "(3525)"]
        };

        internal static GS1AIData Ai_3530 { get; } = new()
        {
            Ai = "3530",
            Description = "Area, square inches",
            Title = "AREA (in²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3530 OR 3531 OR 3532 OR 3533 OR 3534 OR 3535",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)"]
        };

        internal static GS1AIData Ai_3531 { get; } = new()
        {
            Ai = "3531",
            Description = "Area, square inches",
            Title = "AREA (in²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3530 OR 3531 OR 3532 OR 3533 OR 3534 OR 3535",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)"]
        };

        internal static GS1AIData Ai_3532 { get; } = new()
        {
            Ai = "3532",
            Description = "Area, square inches",
            Title = "AREA (in²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3530 OR 3531 OR 3532 OR 3533 OR 3534 OR 3535",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)"]
        };

        internal static GS1AIData Ai_3533 { get; } = new()
        {
            Ai = "3533",
            Description = "Area, square inches",
            Title = "AREA (in²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3530 OR 3531 OR 3532 OR 3533 OR 3534 OR 3535",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)"]
        };

        internal static GS1AIData Ai_3534 { get; } = new()
        {
            Ai = "3534",
            Description = "Area, square inches",
            Title = "AREA (in²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3530 OR 3531 OR 3532 OR 3533 OR 3534 OR 3535",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)"]
        };

        internal static GS1AIData Ai_3535 { get; } = new()
        {
            Ai = "3535",
            Description = "Area, square inches",
            Title = "AREA (in²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3530 OR 3531 OR 3532 OR 3533 OR 3534 OR 3535",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3530)", "(3531)", "(3532)", "(3533)", "(3534)", "(3535)"]
        };

        internal static GS1AIData Ai_3540 { get; } = new()
        {
            Ai = "3540",
            Description = "Area, square feet",
            Title = "AREA (ft²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3540 OR 3541 OR 3542 OR 3543 OR 3544 OR 3545",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)"]
        };

        internal static GS1AIData Ai_3541 { get; } = new()
        {
            Ai = "3541",
            Description = "Area, square feet",
            Title = "AREA (ft²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3540 OR 3541 OR 3542 OR 3543 OR 3544 OR 3545",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)"]
        };

        internal static GS1AIData Ai_3542 { get; } = new()
        {
            Ai = "3542",
            Description = "Area, square feet",
            Title = "AREA (ft²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3540 OR 3541 OR 3542 OR 3543 OR 3544 OR 3545",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)"]
        };

        internal static GS1AIData Ai_3543 { get; } = new()
        {
            Ai = "3543",
            Description = "Area, square feet",
            Title = "AREA (ft²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3540 OR 3541 OR 3542 OR 3543 OR 3544 OR 3545",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)"]
        };

        internal static GS1AIData Ai_3544 { get; } = new()
        {
            Ai = "3544",
            Description = "Area, square feet",
            Title = "AREA (ft²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3540 OR 3541 OR 3542 OR 3543 OR 3544 OR 3545",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)"]
        };

        internal static GS1AIData Ai_3545 { get; } = new()
        {
            Ai = "3545",
            Description = "Area, square feet",
            Title = "AREA (ft²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3540 OR 3541 OR 3542 OR 3543 OR 3544 OR 3545",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3540)", "(3541)", "(3542)", "(3543)", "(3544)", "(3545)"]
        };

        internal static GS1AIData Ai_3550 { get; } = new()
        {
            Ai = "3550",
            Description = "Area, square yards",
            Title = "AREA (yd²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3550 OR 3551 OR 3552 OR 3553 OR 3554 OR 3555",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)"]
        };

        internal static GS1AIData Ai_3551 { get; } = new()
        {
            Ai = "3551",
            Description = "Area, square yards",
            Title = "AREA (yd²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3550 OR 3551 OR 3552 OR 3553 OR 3554 OR 3555",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)"]
        };

        internal static GS1AIData Ai_3552 { get; } = new()
        {
            Ai = "3552",
            Description = "Area, square yards",
            Title = "AREA (yd²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3550 OR 3551 OR 3552 OR 3553 OR 3554 OR 3555",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)"]
        };

        internal static GS1AIData Ai_3553 { get; } = new()
        {
            Ai = "3553",
            Description = "Area, square yards",
            Title = "AREA (yd²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3550 OR 3551 OR 3552 OR 3553 OR 3554 OR 3555",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)"]
        };

        internal static GS1AIData Ai_3554 { get; } = new()
        {
            Ai = "3554",
            Description = "Area, square yards",
            Title = "AREA (yd²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3550 OR 3551 OR 3552 OR 3553 OR 3554 OR 3555",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)"]
        };

        internal static GS1AIData Ai_3555 { get; } = new()
        {
            Ai = "3555",
            Description = "Area, square yards",
            Title = "AREA (yd²), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3550 OR 3551 OR 3552 OR 3553 OR 3554 OR 3555",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3550)", "(3551)", "(3552)", "(3553)", "(3554)", "(3555)"]
        };

        internal static GS1AIData Ai_3560 { get; } = new()
        {
            Ai = "3560",
            Description = "Net weight, troy ounces (variable measure trade item)",
            Title = "NET WEIGHT (troy oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3560 OR 3561 OR 3562 OR 3563 OR 3564 OR 3565",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)"]
        };

        internal static GS1AIData Ai_3561 { get; } = new()
        {
            Ai = "3561",
            Description = "Net weight, troy ounces (variable measure trade item)",
            Title = "NET WEIGHT (troy oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3560 OR 3561 OR 3562 OR 3563 OR 3564 OR 3565",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)"]
        };

        internal static GS1AIData Ai_3562 { get; } = new()
        {
            Ai = "3562",
            Description = "Net weight, troy ounces (variable measure trade item)",
            Title = "NET WEIGHT (troy oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3560 OR 3561 OR 3562 OR 3563 OR 3564 OR 3565",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)"]
        };

        internal static GS1AIData Ai_3563 { get; } = new()
        {
            Ai = "3563",
            Description = "Net weight, troy ounces (variable measure trade item)",
            Title = "NET WEIGHT (troy oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3560 OR 3561 OR 3562 OR 3563 OR 3564 OR 3565",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)"]
        };

        internal static GS1AIData Ai_3564 { get; } = new()
        {
            Ai = "3564",
            Description = "Net weight, troy ounces (variable measure trade item)",
            Title = "NET WEIGHT (troy oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3560 OR 3561 OR 3562 OR 3563 OR 3564 OR 3565",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)"]
        };

        internal static GS1AIData Ai_3565 { get; } = new()
        {
            Ai = "3565",
            Description = "Net weight, troy ounces (variable measure trade item)",
            Title = "NET WEIGHT (troy oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3560 OR 3561 OR 3562 OR 3563 OR 3564 OR 3565",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3560)", "(3561)", "(3562)", "(3563)", "(3564)", "(3565)"]
        };

        internal static GS1AIData Ai_3570 { get; } = new()
        {
            Ai = "3570",
            Description = "Net weight (or volume), ounces (variable measure trade item)",
            Title = "NET VOLUME (oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3570 OR 3571 OR 3572 OR 3573 OR 3574 OR 3575",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)"]
        };

        internal static GS1AIData Ai_3571 { get; } = new()
        {
            Ai = "3571",
            Description = "Net weight (or volume), ounces (variable measure trade item)",
            Title = "NET VOLUME (oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3570 OR 3571 OR 3572 OR 3573 OR 3574 OR 3575",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)"]
        };

        internal static GS1AIData Ai_3572 { get; } = new()
        {
            Ai = "3572",
            Description = "Net weight (or volume), ounces (variable measure trade item)",
            Title = "NET VOLUME (oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3570 OR 3571 OR 3572 OR 3573 OR 3574 OR 3575",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)"]
        };

        internal static GS1AIData Ai_3573 { get; } = new()
        {
            Ai = "3573",
            Description = "Net weight (or volume), ounces (variable measure trade item)",
            Title = "NET VOLUME (oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3570 OR 3571 OR 3572 OR 3573 OR 3574 OR 3575",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)"]
        };

        internal static GS1AIData Ai_3574 { get; } = new()
        {
            Ai = "3574",
            Description = "Net weight (or volume), ounces (variable measure trade item)",
            Title = "NET VOLUME (oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3570 OR 3571 OR 3572 OR 3573 OR 3574 OR 3575",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)"]
        };

        internal static GS1AIData Ai_3575 { get; } = new()
        {
            Ai = "3575",
            Description = "Net weight (or volume), ounces (variable measure trade item)",
            Title = "NET VOLUME (oz)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3570 OR 3571 OR 3572 OR 3573 OR 3574 OR 3575",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3570)", "(3571)", "(3572)", "(3573)", "(3574)", "(3575)"]
        };

        internal static GS1AIData Ai_3600 { get; } = new()
        {
            Ai = "3600",
            Description = "Net volume, quarts (variable measure trade item)",
            Title = "NET VOLUME (qt)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3600 OR 3601 OR 3602 OR 3603 OR 3604 OR 3605",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)"]
        };

        internal static GS1AIData Ai_3601 { get; } = new()
        {
            Ai = "3601",
            Description = "Net volume, quarts (variable measure trade item)",
            Title = "NET VOLUME (qt)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3600 OR 3601 OR 3602 OR 3603 OR 3604 OR 3605",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)"]
        };

        internal static GS1AIData Ai_3602 { get; } = new()
        {
            Ai = "3602",
            Description = "Net volume, quarts (variable measure trade item)",
            Title = "NET VOLUME (qt)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3600 OR 3601 OR 3602 OR 3603 OR 3604 OR 3605",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)"]
        };

        internal static GS1AIData Ai_3603 { get; } = new()
        {
            Ai = "3603",
            Description = "Net volume, quarts (variable measure trade item)",
            Title = "NET VOLUME (qt)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3600 OR 3601 OR 3602 OR 3603 OR 3604 OR 3605",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)"]
        };

        internal static GS1AIData Ai_3604 { get; } = new()
        {
            Ai = "3604",
            Description = "Net volume, quarts (variable measure trade item)",
            Title = "NET VOLUME (qt)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3600 OR 3601 OR 3602 OR 3603 OR 3604 OR 3605",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)"]
        };

        internal static GS1AIData Ai_3605 { get; } = new()
        {
            Ai = "3605",
            Description = "Net volume, quarts (variable measure trade item)",
            Title = "NET VOLUME (qt)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3600 OR 3601 OR 3602 OR 3603 OR 3604 OR 3605",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3600)", "(3601)", "(3602)", "(3603)", "(3604)", "(3605)"]
        };

        internal static GS1AIData Ai_3610 { get; } = new()
        {
            Ai = "3610",
            Description = "Net volume, gallons U.S. (variable measure trade item)",
            Title = "NET VOLUME (gal.)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3610 OR 3611 OR 3612 OR 3613 OR 3614 OR 3615",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)"]
        };

        internal static GS1AIData Ai_3611 { get; } = new()
        {
            Ai = "3611",
            Description = "Net volume, gallons U.S. (variable measure trade item)",
            Title = "NET VOLUME (gal.)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3610 OR 3611 OR 3612 OR 3613 OR 3614 OR 3615",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)"]
        };

        internal static GS1AIData Ai_3612 { get; } = new()
        {
            Ai = "3612",
            Description = "Net volume, gallons U.S. (variable measure trade item)",
            Title = "NET VOLUME (gal.)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3610 OR 3611 OR 3612 OR 3613 OR 3614 OR 3615",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)"]
        };

        internal static GS1AIData Ai_3613 { get; } = new()
        {
            Ai = "3613",
            Description = "Net volume, gallons U.S. (variable measure trade item)",
            Title = "NET VOLUME (gal.)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3610 OR 3611 OR 3612 OR 3613 OR 3614 OR 3615",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)"]
        };

        internal static GS1AIData Ai_3614 { get; } = new()
        {
            Ai = "3614",
            Description = "Net volume, gallons U.S. (variable measure trade item)",
            Title = "NET VOLUME (gal.)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3610 OR 3611 OR 3612 OR 3613 OR 3614 OR 3615",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)"]
        };

        internal static GS1AIData Ai_3615 { get; } = new()
        {
            Ai = "3615",
            Description = "Net volume, gallons U.S. (variable measure trade item)",
            Title = "NET VOLUME (gal.)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3610 OR 3611 OR 3612 OR 3613 OR 3614 OR 3615",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3610)", "(3611)", "(3612)", "(3613)", "(3614)", "(3615)"]
        };

        internal static GS1AIData Ai_3620 { get; } = new()
        {
            Ai = "3620",
            Description = "Logistic volume, quarts",
            Title = "VOLUME (qt), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3620 OR 3621 OR 3622 OR 3623 OR 3624 OR 3625",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)"]
        };

        internal static GS1AIData Ai_3621 { get; } = new()
        {
            Ai = "3621",
            Description = "Logistic volume, quarts",
            Title = "VOLUME (qt), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3620 OR 3621 OR 3622 OR 3623 OR 3624 OR 3625",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)"]
        };

        internal static GS1AIData Ai_3622 { get; } = new()
        {
            Ai = "3622",
            Description = "Logistic volume, quarts",
            Title = "VOLUME (qt), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3620 OR 3621 OR 3622 OR 3623 OR 3624 OR 3625",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)"]
        };

        internal static GS1AIData Ai_3623 { get; } = new()
        {
            Ai = "3623",
            Description = "Logistic volume, quarts",
            Title = "VOLUME (qt), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3620 OR 3621 OR 3622 OR 3623 OR 3624 OR 3625",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)"]
        };

        internal static GS1AIData Ai_3624 { get; } = new()
        {
            Ai = "3624",
            Description = "Logistic volume, quarts",
            Title = "VOLUME (qt), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3620 OR 3621 OR 3622 OR 3623 OR 3624 OR 3625",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)"]
        };

        internal static GS1AIData Ai_3625 { get; } = new()
        {
            Ai = "3625",
            Description = "Logistic volume, quarts",
            Title = "VOLUME (qt), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3620 OR 3621 OR 3622 OR 3623 OR 3624 OR 3625",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3620)", "(3621)", "(3622)", "(3623)", "(3624)", "(3625)"]
        };

        internal static GS1AIData Ai_3630 { get; } = new()
        {
            Ai = "3630",
            Description = "Logistic volume, gallons U.S.",
            Title = "VOLUME (gal.), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3630 OR 3631 OR 3632 OR 3633 OR 3634 OR 3635",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)"]
        };

        internal static GS1AIData Ai_3631 { get; } = new()
        {
            Ai = "3631",
            Description = "Logistic volume, gallons U.S.",
            Title = "VOLUME (gal.), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3630 OR 3631 OR 3632 OR 3633 OR 3634 OR 3635",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)"]
        };

        internal static GS1AIData Ai_3632 { get; } = new()
        {
            Ai = "3632",
            Description = "Logistic volume, gallons U.S.",
            Title = "VOLUME (gal.), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3630 OR 3631 OR 3632 OR 3633 OR 3634 OR 3635",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)"]
        };

        internal static GS1AIData Ai_3633 { get; } = new()
        {
            Ai = "3633",
            Description = "Logistic volume, gallons U.S.",
            Title = "VOLUME (gal.), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3630 OR 3631 OR 3632 OR 3633 OR 3634 OR 3635",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)"]
        };

        internal static GS1AIData Ai_3634 { get; } = new()
        {
            Ai = "3634",
            Description = "Logistic volume, gallons U.S.",
            Title = "VOLUME (gal.), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3630 OR 3631 OR 3632 OR 3633 OR 3634 OR 3635",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)"]
        };

        internal static GS1AIData Ai_3635 { get; } = new()
        {
            Ai = "3635",
            Description = "Logistic volume, gallons U.S.",
            Title = "VOLUME (gal.), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3630 OR 3631 OR 3632 OR 3633 OR 3634 OR 3635",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3630)", "(3631)", "(3632)", "(3633)", "(3634)", "(3635)"]
        };

        internal static GS1AIData Ai_3640 { get; } = new()
        {
            Ai = "3640",
            Description = "Net volume, cubic inches (variable measure trade item)",
            Title = "NET VOLUME (in³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3640 OR 3641 OR 3642 OR 3643 OR 3644 OR 3645",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)"]
        };

        internal static GS1AIData Ai_3641 { get; } = new()
        {
            Ai = "3641",
            Description = "Net volume, cubic inches (variable measure trade item)",
            Title = "NET VOLUME (in³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3640 OR 3641 OR 3642 OR 3643 OR 3644 OR 3645",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)"]
        };

        internal static GS1AIData Ai_3642 { get; } = new()
        {
            Ai = "3642",
            Description = "Net volume, cubic inches (variable measure trade item)",
            Title = "NET VOLUME (in³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3640 OR 3641 OR 3642 OR 3643 OR 3644 OR 3645",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)"]
        };

        internal static GS1AIData Ai_3643 { get; } = new()
        {
            Ai = "3643",
            Description = "Net volume, cubic inches (variable measure trade item)",
            Title = "NET VOLUME (in³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3640 OR 3641 OR 3642 OR 3643 OR 3644 OR 3645",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)"]
        };

        internal static GS1AIData Ai_3644 { get; } = new()
        {
            Ai = "3644",
            Description = "Net volume, cubic inches (variable measure trade item)",
            Title = "NET VOLUME (in³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3640 OR 3641 OR 3642 OR 3643 OR 3644 OR 3645",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)"]
        };

        internal static GS1AIData Ai_3645 { get; } = new()
        {
            Ai = "3645",
            Description = "Net volume, cubic inches (variable measure trade item)",
            Title = "NET VOLUME (in³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3640 OR 3641 OR 3642 OR 3643 OR 3644 OR 3645",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3640)", "(3641)", "(3642)", "(3643)", "(3644)", "(3645)"]
        };

        internal static GS1AIData Ai_3650 { get; } = new()
        {
            Ai = "3650",
            Description = "Net volume, cubic feet (variable measure trade item)",
            Title = "NET VOLUME (ft³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3650 OR 3651 OR 3652 OR 3653 OR 3654 OR 3655",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)"]
        };

        internal static GS1AIData Ai_3651 { get; } = new()
        {
            Ai = "3651",
            Description = "Net volume, cubic feet (variable measure trade item)",
            Title = "NET VOLUME (ft³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3650 OR 3651 OR 3652 OR 3653 OR 3654 OR 3655",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)"]
        };

        internal static GS1AIData Ai_3652 { get; } = new()
        {
            Ai = "3652",
            Description = "Net volume, cubic feet (variable measure trade item)",
            Title = "NET VOLUME (ft³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3650 OR 3651 OR 3652 OR 3653 OR 3654 OR 3655",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)"]
        };

        internal static GS1AIData Ai_3653 { get; } = new()
        {
            Ai = "3653",
            Description = "Net volume, cubic feet (variable measure trade item)",
            Title = "NET VOLUME (ft³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3650 OR 3651 OR 3652 OR 3653 OR 3654 OR 3655",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)"]
        };

        internal static GS1AIData Ai_3654 { get; } = new()
        {
            Ai = "3654",
            Description = "Net volume, cubic feet (variable measure trade item)",
            Title = "NET VOLUME (ft³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3650 OR 3651 OR 3652 OR 3653 OR 3654 OR 3655",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)"]
        };

        internal static GS1AIData Ai_3655 { get; } = new()
        {
            Ai = "3655",
            Description = "Net volume, cubic feet (variable measure trade item)",
            Title = "NET VOLUME (ft³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3650 OR 3651 OR 3652 OR 3653 OR 3654 OR 3655",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3650)", "(3651)", "(3652)", "(3653)", "(3654)", "(3655)"]
        };

        internal static GS1AIData Ai_3660 { get; } = new()
        {
            Ai = "3660",
            Description = "Net volume, cubic yards (variable measure trade item)",
            Title = "NET VOLUME (yd³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3660 OR 3661 OR 3662 OR 3663 OR 3664 OR 3665",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)"]
        };

        internal static GS1AIData Ai_3661 { get; } = new()
        {
            Ai = "3661",
            Description = "Net volume, cubic yards (variable measure trade item)",
            Title = "NET VOLUME (yd³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3660 OR 3661 OR 3662 OR 3663 OR 3664 OR 3665",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)"]
        };

        internal static GS1AIData Ai_3662 { get; } = new()
        {
            Ai = "3662",
            Description = "Net volume, cubic yards (variable measure trade item)",
            Title = "NET VOLUME (yd³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3660 OR 3661 OR 3662 OR 3663 OR 3664 OR 3665",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)"]
        };

        internal static GS1AIData Ai_3663 { get; } = new()
        {
            Ai = "3663",
            Description = "Net volume, cubic yards (variable measure trade item)",
            Title = "NET VOLUME (yd³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3660 OR 3661 OR 3662 OR 3663 OR 3664 OR 3665",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)"]
        };

        internal static GS1AIData Ai_3664 { get; } = new()
        {
            Ai = "3664",
            Description = "Net volume, cubic yards (variable measure trade item)",
            Title = "NET VOLUME (yd³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3660 OR 3661 OR 3662 OR 3663 OR 3664 OR 3665",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)"]
        };

        internal static GS1AIData Ai_3665 { get; } = new()
        {
            Ai = "3665",
            Description = "Net volume, cubic yards (variable measure trade item)",
            Title = "NET VOLUME (yd³)",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(01, 02)",
            Invalid = "3660 OR 3661 OR 3662 OR 3663 OR 3664 OR 3665",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"],
            ListInvalidAppId = ["(3660)", "(3661)", "(3662)", "(3663)", "(3664)", "(3665)"]
        };

        internal static GS1AIData Ai_3670 { get; } = new()
        {
            Ai = "3670",
            Description = "Logistic volume, cubic inches",
            Title = "VOLUME (in³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3670 OR 3671 OR 3672 OR 3673 OR 3674 OR 3675",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)"]
        };

        internal static GS1AIData Ai_3671 { get; } = new()
        {
            Ai = "3671",
            Description = "Logistic volume, cubic inches",
            Title = "VOLUME (in³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3670 OR 3671 OR 3672 OR 3673 OR 3674 OR 3675",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)"]
        };

        internal static GS1AIData Ai_3672 { get; } = new()
        {
            Ai = "3672",
            Description = "Logistic volume, cubic inches",
            Title = "VOLUME (in³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3670 OR 3671 OR 3672 OR 3673 OR 3674 OR 3675",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)"]
        };

        internal static GS1AIData Ai_3673 { get; } = new()
        {
            Ai = "3673",
            Description = "Logistic volume, cubic inches",
            Title = "VOLUME (in³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3670 OR 3671 OR 3672 OR 3673 OR 3674 OR 3675",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)"]
        };

        internal static GS1AIData Ai_3674 { get; } = new()
        {
            Ai = "3674",
            Description = "Logistic volume, cubic inches",
            Title = "VOLUME (in³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3670 OR 3671 OR 3672 OR 3673 OR 3674 OR 3675",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)"]
        };

        internal static GS1AIData Ai_3675 { get; } = new()
        {
            Ai = "3675",
            Description = "Logistic volume, cubic inches",
            Title = "VOLUME (in³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3670 OR 3671 OR 3672 OR 3673 OR 3674 OR 3675",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3670)", "(3671)", "(3672)", "(3673)", "(3674)", "(3675)"]
        };

        internal static GS1AIData Ai_3680 { get; } = new()
        {
            Ai = "3680",
            Description = "Logistic volume, cubic feet",
            Title = "VOLUME (ft³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3680 OR 3681 OR 3682 OR 3683 OR 3684 OR 3685",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)"]
        };

        internal static GS1AIData Ai_3681 { get; } = new()
        {
            Ai = "3681",
            Description = "Logistic volume, cubic feet",
            Title = "VOLUME (ft³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3680 OR 3681 OR 3682 OR 3683 OR 3684 OR 3685",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)"]
        };

        internal static GS1AIData Ai_3682 { get; } = new()
        {
            Ai = "3682",
            Description = "Logistic volume, cubic feet",
            Title = "VOLUME (ft³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3680 OR 3681 OR 3682 OR 3683 OR 3684 OR 3685",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)"]
        };

        internal static GS1AIData Ai_3683 { get; } = new()
        {
            Ai = "3683",
            Description = "Logistic volume, cubic feet",
            Title = "VOLUME (ft³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3680 OR 3681 OR 3682 OR 3683 OR 3684 OR 3685",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)"]
        };

        internal static GS1AIData Ai_3684 { get; } = new()
        {
            Ai = "3684",
            Description = "Logistic volume, cubic feet",
            Title = "VOLUME (ft³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3680 OR 3681 OR 3682 OR 3683 OR 3684 OR 3685",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)"]
        };

        internal static GS1AIData Ai_3685 { get; } = new()
        {
            Ai = "3685",
            Description = "Logistic volume, cubic feet",
            Title = "VOLUME (ft³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3680 OR 3681 OR 3682 OR 3683 OR 3684 OR 3685",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3680)", "(3681)", "(3682)", "(3683)", "(3684)", "(3685)"]
        };

        internal static GS1AIData Ai_3690 { get; } = new()
        {
            Ai = "3690",
            Description = "Logistic volume, cubic yards",
            Title = "VOLUME (yd³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3690 OR 3691 OR 3692 OR 3693 OR 3694 OR 3695",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)"]
        };

        internal static GS1AIData Ai_3691 { get; } = new()
        {
            Ai = "3691",
            Description = "Logistic volume, cubic yards",
            Title = "VOLUME (yd³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3690 OR 3691 OR 3692 OR 3693 OR 3694 OR 3695",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)"]
        };

        internal static GS1AIData Ai_3692 { get; } = new()
        {
            Ai = "3692",
            Description = "Logistic volume, cubic yards",
            Title = "VOLUME (yd³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3690 OR 3691 OR 3692 OR 3693 OR 3694 OR 3695",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)"]
        };

        internal static GS1AIData Ai_3693 { get; } = new()
        {
            Ai = "3693",
            Description = "Logistic volume, cubic yards",
            Title = "VOLUME (yd³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3690 OR 3691 OR 3692 OR 3693 OR 3694 OR 3695",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)"]
        };

        internal static GS1AIData Ai_3694 { get; } = new()
        {
            Ai = "3694",
            Description = "Logistic volume, cubic yards",
            Title = "VOLUME (yd³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3690 OR 3691 OR 3692 OR 3693 OR 3694 OR 3695",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)"]
        };

        internal static GS1AIData Ai_3695 { get; } = new()
        {
            Ai = "3695",
            Description = "Logistic volume, cubic yards",
            Title = "VOLUME (yd³), log",
            Format = "N6",
            Regex = @"(\d{6})",
            Mandatory = "oneOf(00, 01)",
            Invalid = "3690 OR 3691 OR 3692 OR 3693 OR 3694 OR 3695",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(00)", "(01)"],
            ListInvalidAppId = ["(3690)", "(3691)", "(3692)", "(3693)", "(3694)", "(3695)"]
        };

        internal static GS1AIData Ai_3900 { get; } = new()
        {
            Ai = "3900",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3901 { get; } = new()
        {
            Ai = "3901",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3902 { get; } = new()
        {
            Ai = "3902",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3903 { get; } = new()
        {
            Ai = "3903",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3904 { get; } = new()
        {
            Ai = "3904",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3905 { get; } = new()
        {
            Ai = "3905",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3906 { get; } = new()
        {
            Ai = "3906",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3907 { get; } = new()
        {
            Ai = "3907",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3908 { get; } = new()
        {
            Ai = "3908",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3909 { get; } = new()
        {
            Ai = "3909",
            Description = "Amount payable or coupon value - Single monetary area",
            Title = "AMOUNT",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(255, (8020 AND 415))",
            Invalid = "(3900-3909) OR (3910-3919) OR (3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdOR = ["(255)", "(8020)", "(415)"],
            ListInvalidAppId = ["(3900)", "(3901)", "(3902)", "(3903)", "(3904)", "(3905)", "(3906)", "(3907)", "(3908)", "(3909)", "(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)", "(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3910 { get; } = new()
        {
            Ai = "3910",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3911 { get; } = new()
        {
            Ai = "3911",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3912 { get; } = new()
        {
            Ai = "3912",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3913 { get; } = new()
        {
            Ai = "3913",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3914 { get; } = new()
        {
            Ai = "3914",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3915 { get; } = new()
        {
            Ai = "3915",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3916 { get; } = new()
        {
            Ai = "3916",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3917 { get; } = new()
        {
            Ai = "3917",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3918 { get; } = new()
        {
            Ai = "3918",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3919 { get; } = new()
        {
            Ai = "3919",
            Description = "Amount payable and ISO currency code",
            Title = "AMOUNT",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            Invalid = "(3910-3919)",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"],
            ListInvalidAppId = ["(3910)", "(3911)", "(3912)", "(3913)", "(3914)", "(3915)", "(3916)", "(3917)", "(3918)", "(3919)"]
        };

        internal static GS1AIData Ai_3920 { get; } = new()
        {
            Ai = "3920",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3921 { get; } = new()
        {
            Ai = "3921",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3922 { get; } = new()
        {
            Ai = "3922",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3923 { get; } = new()
        {
            Ai = "3923",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3924 { get; } = new()
        {
            Ai = "3924",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3925 { get; } = new()
        {
            Ai = "3925",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3926 { get; } = new()
        {
            Ai = "3926",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3927 { get; } = new()
        {
            Ai = "3927",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3928 { get; } = new()
        {
            Ai = "3928",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3929 { get; } = new()
        {
            Ai = "3929",
            Description = "Amount payable for a variable measure trade item – Single monetary area",
            Title = "PRICE",
            Format = "N..15",
            Regex = @"(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3930 { get; } = new()
        {
            Ai = "3930",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3931 { get; } = new()
        {
            Ai = "3931",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3932 { get; } = new()
        {
            Ai = "3932",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3933 { get; } = new()
        {
            Ai = "3933",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3934 { get; } = new()
        {
            Ai = "3934",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3935 { get; } = new()
        {
            Ai = "3935",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3936 { get; } = new()
        {
            Ai = "3936",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3937 { get; } = new()
        {
            Ai = "3937",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3938 { get; } = new()
        {
            Ai = "3938",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3939 { get; } = new()
        {
            Ai = "3939",
            Description = "Amount payable for a variable measure trade item and ISO currency code",
            Title = "PRICE",
            Format = "N3+N..15",
            Regex = @"(\d{3})(\d{1,15})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3930-3939)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)"]
        };

        internal static GS1AIData Ai_3940 { get; } = new()
        {
            Ai = "3940",
            Description = "Percentage discount of a coupon",
            Title = "PRCNT OFF",
            Format = "N4",
            Regex = @"(\d{4})",
            Fnc1Required = true,
            Mandatory = "255",
            Invalid = "(3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(255)"],
            ListInvalidAppId = ["(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3941 { get; } = new()
        {
            Ai = "3941",
            Description = "Percentage discount of a coupon",
            Title = "PRCNT OFF",
            Format = "N4",
            Regex = @"(\d{4})",
            Fnc1Required = true,
            Mandatory = "255",
            Invalid = "(3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(255)"],
            ListInvalidAppId = ["(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3942 { get; } = new()
        {
            Ai = "3942",
            Description = "Percentage discount of a coupon",
            Title = "PRCNT OFF",
            Format = "N4",
            Regex = @"(\d{4})",
            Fnc1Required = true,
            Mandatory = "255",
            Invalid = "(3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(255)"],
            ListInvalidAppId = ["(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3943 { get; } = new()
        {
            Ai = "3943",
            Description = "Percentage discount of a coupon",
            Title = "PRCNT OFF",
            Format = "N4",
            Regex = @"(\d{4})",
            Fnc1Required = true,
            Mandatory = "255",
            Invalid = "(3940-3943) OR 8111",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(255)"],
            ListInvalidAppId = ["(3940)", "(3941)", "(3942)", "(3943)", "(8111)"]
        };

        internal static GS1AIData Ai_3950 { get; } = new()
        {
            Ai = "3950",
            Description = "Amount Payable per unit of measure single monetary area (variable measure trade item)",
            Title = "PRICE/UoM",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939) OR (3950-3955) OR 8005",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(8005)"]
        };

        internal static GS1AIData Ai_3951 { get; } = new()
        {
            Ai = "3951",
            Description = "Amount Payable per unit of measure single monetary area (variable measure trade item)",
            Title = "PRICE/UoM",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939) OR (3950-3955) OR 8005",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(8005)"]
        };

        internal static GS1AIData Ai_3952 { get; } = new()
        {
            Ai = "3952",
            Description = "Amount Payable per unit of measure single monetary area (variable measure trade item)",
            Title = "PRICE/UoM",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939) OR (3950-3955) OR 8005",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(8005)"]
        };

        internal static GS1AIData Ai_3953 { get; } = new()
        {
            Ai = "3953",
            Description = "Amount Payable per unit of measure single monetary area (variable measure trade item)",
            Title = "PRICE/UoM",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939) OR (3950-3955) OR 8005",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(8005)"]
        };

        internal static GS1AIData Ai_3954 { get; } = new()
        {
            Ai = "3954",
            Description = "Amount Payable per unit of measure single monetary area (variable measure trade item)",
            Title = "PRICE/UoM",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939) OR (3950-3955) OR 8005",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(8005)"]
        };

        internal static GS1AIData Ai_3955 { get; } = new()
        {
            Ai = "3955",
            Description = "Amount Payable per unit of measure single monetary area (variable measure trade item)",
            Title = "PRICE/UoM",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(30, (3100-3195), (3200-3295), (3500-3595), (3600-3695))",
            Invalid = "(3920-3929) OR (3930-3939) OR (3950-3955) OR 8005",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(30)", "(31nn)", "(32nn)", "(35nn)", "(36nn)"],
            ListInvalidAppId = ["(3920)", "(3921)", "(3922)", "(3923)", "(3924)", "(3925)", "(3926)", "(3927)", "(3928)", "(3929)", "(3930)", "(3931)", "(3932)", "(3933)", "(3934)", "(3935)", "(3936)", "(3937)", "(3938)", "(3939)", "(3950)", "(3951)", "(3952)", "(3953)", "(3954)", "(3955)", "(8005)"]
        };

        internal static GS1AIData Ai_4300 { get; } = new()
        {
            Ai = "4300",
            Description = "Ship-to / Deliver-to Company name",
            Title = "SHIP TO COMP",
            Format = "X..35",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4301 { get; } = new()
        {
            Ai = "4301",
            Description = "Ship-to / Deliver-to contact name",
            Title = "SHIP TO NAME",
            Format = "X..35",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4302 { get; } = new()
        {
            Ai = "4302",
            Description = "Ship-to / Deliver-to address line 1",
            Title = "SHIP TO ADD1",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4303 { get; } = new()
        {
            Ai = "4303",
            Description = "Ship-to / Deliver-to address line 2",
            Title = "SHIP TO ADD2",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "4302 AND 00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(4302)", "(00)"]
        };

        internal static GS1AIData Ai_4304 { get; } = new()
        {
            Ai = "4304",
            Description = "Ship-to / Deliver-to suburb",
            Title = "SHIP TO SUB",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4305 { get; } = new()
        {
            Ai = "4305",
            Description = "Ship-to / Deliver-to locality",
            Title = "SHIP TO LOC",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4306 { get; } = new()
        {
            Ai = "4306",
            Description = "Ship-to / Deliver-to region",
            Title = "SHIP TO REG",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4307 { get; } = new()
        {
            Ai = "4307",
            Description = "Ship-to / Deliver-to country code",
            Title = "SHIP TO COUNTRY",
            Format = "X2",
            Regex = @"([A-Z0-9]{2})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4308 { get; } = new()
        {
            Ai = "4308",
            Description = "Ship-to / Deliver-to telephone number",
            Title = "SHIP TO PHONE",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4309 { get; } = new()
        {
            Ai = "4309",
            Description = "Ship-to / Deliver-to GEO location",
            Title = "SHIP TO GEO",
            Format = "N20",
            Regex = @"(\d{20})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4310 { get; } = new()
        {
            Ai = "4310",
            Description = "Return-to company name",
            Title = "RTN TO COMP",
            Format = "X..35",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4311 { get; } = new()
        {
            Ai = "4311",
            Description = "Return-to contact",
            Title = "RTN TO NAME",
            Format = "X..35",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4312 { get; } = new()
        {
            Ai = "4312",
            Description = "Return-to address line 1",
            Title = "RTN TO ADD1",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4313 { get; } = new()
        {
            Ai = "4313",
            Description = "Return-to address line 2",
            Title = "RTN TO ADD2",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "4312 AND 00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(4312)", "(00)"]
        };

        internal static GS1AIData Ai_4314 { get; } = new()
        {
            Ai = "4314",
            Description = "Return-to suburb",
            Title = "RTN TO SUB",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4315 { get; } = new()
        {
            Ai = "4315",
            Description = "Return-to locality",
            Title = "RTN TO LOC",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4316 { get; } = new()
        {
            Ai = "4316",
            Description = "Return-to region",
            Title = "RTN TO REG",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4317 { get; } = new()
        {
            Ai = "4317",
            Description = "Return-to country code",
            Title = "RTN TO COUNTRY",
            Format = "X2",
            Regex = @"([A-Z0-9]{2})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4318 { get; } = new()
        {
            Ai = "4318",
            Description = "Return-to postal code",
            Title = "RTN TO POST",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4319 { get; } = new()
        {
            Ai = "4319",
            Description = "Return-to telephone number",
            Title = "RTN TO PHONE",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4320 { get; } = new()
        {
            Ai = "4320",
            Description = "Service code description",
            Title = "SRV DESCRIPTION",
            Format = "X..35",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,35})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4321 { get; } = new()
        {
            Ai = "4321",
            Description = "Dangerous goods flag",
            Title = "DANGEROUS GOODS",
            Format = "N1",
            Regex = @"([01])",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4322 { get; } = new()
        {
            Ai = "4322",
            Description = "Authority to leave",
            Title = "AUTH LEAVE",
            Format = "N1",
            Regex = @"([01])",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4323 { get; } = new()
        {
            Ai = "4323",
            Description = "Signature required flag",
            Title = "SIG REQUIRED",
            Format = "N1",
            Regex = @"([01])",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4324 { get; } = new()
        {
            Ai = "4324",
            Description = "Not before delivery date time (YYMMDDhhmm)",
            Title = "TEMP INDICATOR",
            Format = "N10",
            Regex = @"(\d{10})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4325 { get; } = new()
        {
            Ai = "4325",
            Description = "Not after delivery date time (YYMMDDhhmm)",
            Title = "NAFT DEL DT",
            Format = "N10",
            Regex = @"(\d{10})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4326 { get; } = new()
        {
            Ai = "4326",
            Description = "Release date (YYMMDD)",
            Title = "REL DATE",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "00",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4330 { get; } = new()
        {
            Ai = "4330",
            Description = "Maximum temperature in Fahrenheit",
            Title = "MAX TEMP F",
            Format = "N6+[-]",
            Regex = @"(\d{6}[-]?)",
            Fnc1Required = true,
            Mandatory = "00",
            Invalid = "4331",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4331 { get; } = new()
        {
            Ai = "4331",
            Description = "Maximum temperature in Celsius",
            Title = "MAX TEMP C",
            Format = "N6+[-]",
            Regex = @"(\d{6}[-]?)",
            Fnc1Required = true,
            Mandatory = "00",
            Invalid = "4330",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4332 { get; } = new()
        {
            Ai = "4332",
            Description = "Minimum temperature in Fahrenheit",
            Title = "MIN TEMP F",
            Format = "N6+[-]",
            Regex = @"(\d{6}[-]?)",
            Fnc1Required = true,
            Mandatory = "00",
            Invalid = "4333",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_4333 { get; } = new()
        {
            Ai = "4333",
            Description = "Minimum temperature in Celsius",
            Title = "MIN TEMP C",
            Format = "N6+[-]",
            Regex = @"(\d{6}[-]?)",
            Fnc1Required = true,
            Mandatory = "00",
            Invalid = "4332",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_7001 { get; } = new()
        {
            Ai = "7001",
            Description = "NATO Stock Number",
            Title = "NSN",
            Format = "N13",
            Regex = @"(\d{13})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02, 8006, 8026)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)", "(8006)", "(8026)"]
        };

        internal static GS1AIData Ai_7002 { get; } = new()
        {
            Ai = "7002",
            Description = "UNECE meat carcasses and cuts classification",
            Title = "MEAT CUT",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7003 { get; } = new()
        {
            Ai = "7003",
            Description = "Expiration date and time (YYMMDDhhmm)",
            Title = "EXPIRY TIME",
            Format = "N10",
            Regex = @"(\d{10})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7004 { get; } = new()
        {
            Ai = "7004",
            Description = "Active potency",
            Title = "ACTIVE POTENCY",
            Format = "N..4",
            Regex = @"(\d{0,4})",
            Fnc1Required = true,
            Mandatory = "01 AND 10",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(10)"]
        };

        internal static GS1AIData Ai_7005 { get; } = new()
        {
            Ai = "7005",
            Description = "Catch area",
            Title = "CATCH AREA",
            Format = "X..12",
            Regex = @"([!%-?A-Z_a-z\x22]{1,12})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7006 { get; } = new()
        {
            Ai = "7006",
            Description = "First freeze date (YYMMDD)",
            Title = "FIRST FREEZE DATE",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7007 { get; } = new()
        {
            Ai = "7007",
            Description = "Harvest date (YYMMDD[YYMMDD])",
            Title = "CATCH DATE",
            Format = "N6[+N6]",
            Regex = @"(\d{6})(\d{6})?",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7008 { get; } = new()
        {
            Ai = "7008",
            Description = "Species for fishery purposes",
            Title = "AQUATIC SPECIES",
            Format = "X..3",
            Regex = @"([!%-?A-Z_a-z\x22]{1,3})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7009 { get; } = new()
        {
            Ai = "7009",
            Description = "Fishing gear type",
            Title = "FISHING GEAR TYPE",
            Format = "X..10",
            Regex = @"([!%-?A-Z_a-z\x22]{1,10})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7010 { get; } = new()
        {
            Ai = "7010",
            Description = "Production method",
            Title = "PROD METHOD",
            Format = "X..2",
            Regex = @"([!%-?A-Z_a-z\x22]{1,2})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7011 { get; } = new()
        {
            Ai = "7011",
            Description = "Test by date (YYMMDD[hhmm])",
            Title = "TEST BY DATE",
            Format = "N6[+N4]",
            Regex = @"(\d{6})(\d{4})?",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7020 { get; } = new()
        {
            Ai = "7020",
            Description = "Refurbishment lot ID",
            Title = "REFURB LOT",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "oneOf((416 AND 01), (416 AND 8006))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(416)"],
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_7021 { get; } = new()
        {
            Ai = "7021",
            Description = "Functional status",
            Title = "\tFUNC STAT",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_7022 { get; } = new()
        {
            Ai = "7022",
            Description = "Revision status",
            Title = "REV STAT",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "oneOf((7021 AND 01), (7021 AND 8006))",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(7021)"],
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_7023 { get; } = new()
        {
            Ai = "7023",
            Description = "Global Individual Asset Identifier of an assembly",
            Title = "GIAI - ASSEMBLY",
            Format = "X..30",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_7030 { get; } = new()
        {
            Ai = "7030",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 0",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7031 { get; } = new()
        {
            Ai = "7031",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 1",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7032 { get; } = new()
        {
            Ai = "7032",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 2",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7033 { get; } = new()
        {
            Ai = "7033",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 3",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7034 { get; } = new()
        {
            Ai = "7034",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 4",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7035 { get; } = new()
        {
            Ai = "7035",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 5",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7036 { get; } = new()
        {
            Ai = "7036",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 6",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7037 { get; } = new()
        {
            Ai = "7037",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 7",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7038 { get; } = new()
        {
            Ai = "7038",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 8",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7039 { get; } = new()
        {
            Ai = "7039",
            Description = "Number of processor with three-digit ISO country code",
            Title = "PROCESSOR # 9",
            Format = "N3+X..27",
            Regex = @"(\d{3})([!%-?A-Z_a-z\x22]{1,27})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_7040 { get; } = new()
        {
            Ai = "7040",
            Description = "GS1 UIC with Extension 1 and Importer index",
            Title = "UIC+EXT",
            Format = "N1+X3",
            Regex = @"(\d)([!%-?A-Z_a-z\x22])([!%-?A-Z_a-z\x22])([!%-?A-Z_a-z\x22])",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_7041 { get; } = new()
        {
            Ai = "7041",
            Description = "UN/CEFACT freight unit type",
            Title = "UFRGT UNIT TYPE",
            Format = "X..4",
            Regex = @"([!%-?A-Z_a-z\x22]{1,4})",
            Fnc1Required = true,
            Mandatory = "00",
            ListMandatoryAppIdAND = ["(00)"]
        };

        internal static GS1AIData Ai_7230 { get; } = new()
        {
            Ai = "7230",
            Description = "Certification reference",
            Title = "CERT # 0",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7231 { get; } = new()
        {
            Ai = "7231",
            Description = "Certification reference",
            Title = "CERT # 1",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7232 { get; } = new()
        {
            Ai = "7232",
            Description = "Certification reference",
            Title = "CERT # 2",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7233 { get; } = new()
        {
            Ai = "7233",
            Description = "Certification reference",
            Title = "CERT # 3",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7234 { get; } = new()
        {
            Ai = "7234",
            Description = "Certification reference",
            Title = "CERT # 4",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7235 { get; } = new()
        {
            Ai = "7235",
            Description = "Certification reference",
            Title = "CERT # 5",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7236 { get; } = new()
        {
            Ai = "7236",
            Description = "Certification reference",
            Title = "CERT # 6",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7237 { get; } = new()
        {
            Ai = "7237",
            Description = "Certification reference",
            Title = "CERT # 7",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7238 { get; } = new()
        {
            Ai = "7238",
            Description = "Certification reference",
            Title = "CERT # 8",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7239 { get; } = new()
        {
            Ai = "7239",
            Description = "Certification reference",
            Title = "CERT # 9",
            Format = "X2+X..28",
            Regex = @"([!%-?A-Z_a-z\x22]{3,30})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8004)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8004)"]
        };

        internal static GS1AIData Ai_7240 { get; } = new()
        {
            Ai = "7240",
            Description = "Protocol ID",
            Title = "PROTOCOL",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_7241 { get; } = new()
        {
            Ai = "7241",
            Description = "AIDC media type",
            Title = "AIDC MEDIA TYPE",
            Format = "N2",
            Regex = @"(\d{2})",
            Fnc1Required = true,
            Mandatory = "oneOf(8017, 8018)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"]
        };

        internal static GS1AIData Ai_7242 { get; } = new()
        {
            Ai = "7242",
            Description = "Version Control Number",
            Title = "VCN",
            Format = "X..25",
            Regex = @"([!%-?A-Z_a-z\x22]{1,25})",
            Fnc1Required = true,
            Mandatory = "oneOf(8017, 8018)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"]
        };

        internal static GS1AIData Ai_7250 { get; } = new()
        {
            Ai = "7250",
            Description = "Date of birth (YYYYMMDD)",
            Title = "DOB",
            Format = "N8",
            Regex = @"(\d{4}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
            Fnc1Required = true,
            Mandatory = "8018",
            Invalid = "7251",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"],
            ListInvalidAppId = ["(7251)"]
        };

        internal static GS1AIData Ai_7251 { get; } = new()
        {
            Ai = "7251",
            Description = "Date and time of birth (YYYYMMDDhhmm)",
            Title = "DOB TIME",
            Format = "N12",
            Regex = @"(\d{4}(?:0\d|1[0-2])(?:[0-2]\d|3[01])(?:[01]\d|2[0-3])(?:[0-5]\d))",
            Fnc1Required = true,
            Mandatory = "8018",
            Invalid = "7250",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"],
            ListInvalidAppId = ["(7250)"]
        };

        internal static GS1AIData Ai_7252 { get; } = new()
        {
            Ai = "7252",
            Description = "Biological sex",
            Title = "BIO SEX",
            Format = "N1",
            Regex = @"(\d{1})",
            Fnc1Required = true,
            Mandatory = "8018",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"]
        };

        internal static GS1AIData Ai_7253 { get; } = new()
        {
            Ai = "7253",
            Description = "Family name of person",
            Title = "FAMILY NAME",
            Format = "X..40",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,40})",
            Fnc1Required = true,
            Mandatory = "oneOf(8017, 8018)",
            Invalid = "7256 OR 7259",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"],
            ListInvalidAppId = ["(7256)", "(7259)"]
        };

        internal static GS1AIData Ai_7254 { get; } = new()
        {
            Ai = "7254",
            Description = "Given name of person",
            Title = "GIVEN NAME",
            Format = "X..40",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,40})",
            Fnc1Required = true,
            Mandatory = "oneOf(8017, 8018)",
            Invalid = "7256 OR 7259",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"],
            ListInvalidAppId = ["(7256)", "(7259)"]
        };

        internal static GS1AIData Ai_7255 { get; } = new()
        {
            Ai = "7255",
            Description = "Name suffix of person",
            Title = "SUFFIX",
            Format = "X..10",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,10})",
            Fnc1Required = true,
            Mandatory = "oneOf(8017, 8018)",
            Invalid = "7256 OR 7259",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"],
            ListInvalidAppId = ["(7256)", "(7259)"]
        };

        internal static GS1AIData Ai_7256 { get; } = new()
        {
            Ai = "7256",
            Description = "Full name of person",
            Title = "FULL NAME",
            Format = "X..90",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,90})",
            Fnc1Required = true,
            Mandatory = "oneOf(8017, 8018)",
            Invalid = "7253 OR 7254 OR 7255 OR 7259",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"],
            ListInvalidAppId = ["(7253)", "(7254)", "(7255)", "(7259)"]
        };

        internal static GS1AIData Ai_7257 { get; } = new()
        {
            Ai = "7257",
            Description = "Address of person",
            Title = "PERSON ADDR",
            Format = "X..70",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,70})",
            Fnc1Required = true,
            Mandatory = "8018",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"]
        };

        internal static GS1AIData Ai_7258 { get; } = new()
        {
            Ai = "7258",
            Description = "Baby birth sequence",
            Title = "BIRTH SEQUENCE",
            Format = "N1+X1+N1",
            Regex = @"(\d[/]\d)",
            Fnc1Required = true,
            Mandatory = "8018 AND 7259",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)", "(7259)"]
        };

        internal static GS1AIData Ai_7259 { get; } = new()
        {
            Ai = "7259",
            Description = "Baby of family name",
            Title = "BABY",
            Format = "X..40",
            Regex = @"((?:[!%-?A-Z_a-z\x22]|%[0-9A-Fa-f][0-9A-Fa-f]%[0-9A-Fa-f][0-9A-Fa-f]){1,40})",
            Fnc1Required = true,
            Mandatory = "8018",
            Invalid = "7253 OR 7254 OR 7255 OR 7256",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8018)"],
            ListInvalidAppId = ["(7253)", "(7254)", "(7255)", "(7256)"]
        };

        internal static GS1AIData Ai_8001 { get; } = new()
        {
            Ai = "8001",
            Description = "Roll products (width, length, core diameter, direction, splices)",
            Title = "DIMENSIONS",
            Format = "N14",
            Regex = @"(\d{4})(\d{5})(\d{3})(\d{1})(\d{1})",
            Fnc1Required = true,
            Mandatory = "01",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)"]
        };

        internal static GS1AIData Ai_8002 { get; } = new()
        {
            Ai = "8002",
            Description = "Cellular mobile telephone identifier",
            Title = "CMT No.",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8003 { get; } = new()
        {
            Ai = "8003",
            Description = "Global Returnable Asset Identifier",
            Title = "GRAI",
            Format = "N14[+X..16]",
            Regex = @"(0)(\d{13})([!%-?A-Z_a-z\x22]{0,16})",
            CheckDigit = true,
            Fnc1Required = true,
            PrimaryKey = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8004 { get; } = new()
        {
            Ai = "8004",
            Description = "Global Individual Asset Identifier",
            Title = "GIAI",
            Format = "X..30]",
            Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
            Fnc1Required = true,
            PrimaryKey = true,
            Qualifiers = "7040",
            DataAttribute = true
        };

        internal static GS1AIData Ai_8005 { get; } = new()
        {
            Ai = "8005",
            Description = "Price per unit of measure",
            Title = "PRICE PER UNIT",
            Format = "N6",
            Regex = @"(\d{6})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_8006 { get; } = new()
        {
            Ai = "8006",
            Description = "Identification of an individual trade item piece",
            Title = "ITIP",
            Format = "N14+N2+N2",
            Regex = @"(\d{14})(\d{4})",
            CheckDigit = true,
            Fnc1Required = true,
            Invalid = "01 OR 37",
            PrimaryKey = true,
            Qualifiers = "22 AND 10 AND 21",
            DataAttribute = true,
            ListInvalidAppId = ["(01)", "(37)"]
        };

        internal static GS1AIData Ai_8007 { get; } = new()
        {
            Ai = "8007",
            Description = "International Bank Account Number",
            Title = "IBAN",
            Format = "X..34",
            Regex = @"([!%-?A-Z_a-z\x22]{1,34})",
            Fnc1Required = true,
            Mandatory = "8020 AND 415",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(8020)", "(415)"]
        };

        internal static GS1AIData Ai_8008 { get; } = new()
        {
            Ai = "8008",
            Description = "Date and time of production (YYMMDDhh[mm[ss]])",
            Title = "PROD TIME",
            Format = "N8[+N..4]",
            Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01])(?:[01]\d|2[0-3]))((?:[0-5]\d)(?:[0-5]\d)?)?",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 02)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(02)"]
        };

        internal static GS1AIData Ai_8009 { get; } = new()
        {
            Ai = "8009",
            Description = "Optically Readable Sensor Indicator",
            Title = "OPTSEN",
            Format = "X..50",
            Regex = @"([!%-?A-Z_a-z\x22]{1,50})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8010 { get; } = new()
        {
            Ai = "8010",
            Description = "Component/Part Identifier",
            Title = "CPID",
            Format = "Y..30",
            Regex = @"([A-Z0-9/#-]{5,30})",
            Fnc1Required = true,
            PrimaryKey = true,
            Qualifiers = "8011",
            DataAttribute = true
        };

        internal static GS1AIData Ai_8011 { get; } = new()
        {
            Ai = "8011",
            Description = "Component/Part Identifier serial number",
            Title = "CPID SERIAL",
            Format = "N..12",
            Regex = @"(\d{1,12})",
            Fnc1Required = true,
            Mandatory = "8010",
            ListMandatoryAppIdAND = ["(8010)"]
        };

        internal static GS1AIData Ai_8012 { get; } = new()
        {
            Ai = "8012",
            Description = "Software version",
            Title = "VERSION",
            Format = "X..20",
            Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
            Fnc1Required = true,
            Mandatory = "oneOf(01, 8006)",
            DataAttribute = true,
            ListMandatoryAppIdXOR = ["(01)", "(8006)"]
        };

        internal static GS1AIData Ai_8013 { get; } = new()
        {
            Ai = "8013",
            Description = "Global Model Number",
            Title = "GMN",
            Format = "X..25",
            Regex = @"([!%-?A-Z_a-z\x22]{1,25})",
            CheckDigit = true,
            Fnc1Required = true,
            PrimaryKey = true,
            DataAttribute = true
        };

    internal static GS1AIData Ai_8017 { get; } = new()
        {
            Ai = "8017",
            Description = "Global Service Relation Number to identify the relationship between an organisation offering services and the provider of services",
            Title = "GSRN - PROVIDER",
            Format = "N18",
            Regex = @"(\d{18})",
            CheckDigit = true,
            Fnc1Required = true,
            Invalid = "8018",
            PrimaryKey = true,
            Qualifiers = "8019",
            DataAttribute = true,
            ListInvalidAppId = ["(8018)"]
        };

        internal static GS1AIData Ai_8018 { get; } = new()
        {
            Ai = "8018",
            Description = "Global Service Relation Number to identify the relationship between an organisation offering services and the recipient of services",
            Title = "GSRN - RECIPIENT",
            Format = "N18",
            Regex = @"(\d{18})",
            CheckDigit = true,
            Fnc1Required = true,
            Invalid = "8017",
            PrimaryKey = true,
            Qualifiers = "8019",
            DataAttribute = true,
            ListInvalidAppId = ["(8017)"]
        };

        internal static GS1AIData Ai_8019 { get; } = new()
        {
            Ai = "8019",
            Description = "Service Relation Instance Number",
            Title = "SRIN",
            Format = "N..10",
            Regex = @"(\d{1,10})",
            Fnc1Required = true,
            Mandatory = "oneOf(8017, 8018)",
            ListMandatoryAppIdXOR = ["(8017)", "(8018)"]
        };

        internal static GS1AIData Ai_8020 { get; } = new()
        {
            Ai = "8020",
            Description = "Payment slip reference number",
            Title = "REF No.",
            Format = "X..25",
            Regex = @"([!%-?A-Z_a-z\x22]{1,25})",
            Fnc1Required = true,
            Mandatory = "415 AND 8007",
            ListMandatoryAppIdAND = ["(415)", "(8007)"]
        };

        internal static GS1AIData Ai_8026 { get; } = new()
        {
            Ai = "8026",
            Description = "Identification of pieces of a trade item contained in a logistic unit",
            Title = "ITIP CONTENT",
            Format = "N14+N2+N2",
            Regex = @"(\d{14})(\d{4})",
            Fnc1Required = true,
            Mandatory = "00 AND 37",
            Invalid = "02 OR 8006",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(00)", "(37)"],
            ListInvalidAppId = ["(02)", "(8006)"]
        };

        internal static GS1AIData Ai_8030 { get; } = new()
        {
            Ai = "8030",
            Description = "Digital Signature",
            Title = "DIGSIG",
            Format = "Z..90",
            Regex = @"([0-9A-Za-z_-]{1,90})",
            Fnc1Required = true,
            Mandatory = "oneOf((01 AND 21), (8006 AND 21), (8010 AND 8011), 8003, 8004, 8017, 8018, 00, 253, 255)",
            DataAttribute = true
            //ListMandatoryAppIdXOR = ["(01)", "(8006)", "(8010)", "(8003)", "(8004)", "(8017)", "(8018)", "(00)", "(253)", "(255)"]
        };

        internal static GS1AIData Ai_8040 { get; } = new()
        {
            Ai = "8040",
            Description = "International Mobile Equipment Identity",
            Title = "IMEI",
            Format = "N15",
            Regex = @"(\d{15})",
            Fnc1Required = true,
            Mandatory = "01 AND 21",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)"]
        };

        internal static GS1AIData Ai_8041 { get; } = new()
        {
            Ai = "8041",
            Description = "International Mobile Equipment Identity 2",
            Title = "IMEI2",
            Format = "N15",
            Regex = @"(\d{15})",
            Fnc1Required = true,
            Mandatory = "01 AND 21 AND 8040",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)", "(8040)"]
        };

        internal static GS1AIData Ai_8042 { get; } = new()
        {
            Ai = "8042",
            Description = "Embedded SIM",
            Title = "ESIM",
            Format = "N32",
            Regex = @"(\d{32})",
            Fnc1Required = true,
            Mandatory = "01 AND 21 AND 8040",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)", "(8040)"]
        };

        internal static GS1AIData Ai_8043 { get; } = new()
        {
            Ai = "8043",
            Description = "Physical SIM",
            Title = "PSIM",
            Format = "N18+[N1..N2]",
            Regex = @"(\d{18,20})",
            Fnc1Required = true,
            Mandatory = "01 AND 21 AND 8040",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(01)", "(21)", "(8040)"]
        };

        internal static GS1AIData Ai_8110 { get; } = new()
        {
            Ai = "8110",
            Description = "Coupon code identification for use in North America",
            Format = "X..70",
            Regex = @"([!%-?A-Z_a-z\x22]{1,70})",
            Fnc1Required = true,
            DataAttribute = true
        };

        internal static GS1AIData Ai_8111 { get; } = new()
        {
            Ai = "8111",
            Description = "Loyalty points of a coupon",
            Title = "POINTS",
            Format = "N4",
            Regex = @"(\d{4})",
            Fnc1Required = true,
            Mandatory = "255",
            DataAttribute = true,
            ListMandatoryAppIdAND = ["(255)"]
        };

        internal static GS1AIData Ai_8112 { get; } = new()
        {
            Ai = "8112",
            Description = "Positive offer file coupon code identification for use in North America",
            Format = "X..70",
            Regex = @"([!%-?A-Z_a-z\x22]{1,70})",
            Fnc1Required = true,
            DataAttribute = true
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

When deciding whether to use classes, structs, or records in C#, consider their intended usage, features,
equality comparison, immutability, and performance characteristics.
In a nutshell, classes are suitable when you need objects with behavior and complex logic,
structs are suitable for lightweight values and minimal behavior,
and records are ideal for immutable data structures with straightforward equality rules.

Kort gezegd zijn classes geschikt wanneer je objecten met gedrag en complexe logica nodig hebt,
structs zijn geschikt voor lichtgewicht waarden met minimaal gedrag,
en records zijn ideaal voor onveranderlijke datastructuren met eenvoudige gelijkheidsregels.
*/
