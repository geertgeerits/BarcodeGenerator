/*
When deciding whether to use classes, structs, or records in C#, consider their intended usage, features,
equality comparison, immutability, and performance characteristics.
In a nutshell, classes are suitable when you need objects with behavior and complex logic,
structs are suitable for lightweight values and minimal behavior,
and records are ideal for immutable data structures with straightforward equality rules.

Kort gezegd zijn classes geschikt wanneer je objecten met gedrag en complexe logica nodig hebt,
structs zijn geschikt voor lichtgewicht waarden met minimaal gedrag,
en records zijn ideaal voor onveranderlijke datastructuren met eenvoudige gelijkheidsregels.
*/

namespace BarcodeGenerator
{
    // Using a class for GS1 AI data because the type contains nested GS1AIData values.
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

        //internal List<string> Mandatory { get; set; }
        //internal List<string> Invalid { get; set; }
        //internal List<string> Qualifiers { get; set; }

        // Add GS1 AI data here - Not all of the data must be added to the GS1AIData record type

        internal static GS1AIData ai_00 { get; } = new()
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

        internal static GS1AIData ai_01 { get; } = new()
            {
                Ai = "01",
                Description = "Global Trade Item Number",
                Title = "GTIN",
                Format = "N14",
                Regex = @"\d{14}",
                CheckDigit = true,
                Invalid = "02 OR 03 OR 255 OR 37",
                PrimaryKey = true,
                Qualifiers = "(22 AND 10 AND 21) OR (235)",
                DataAttribute = true
            };

        internal static GS1AIData ai_02 { get; } = new()
            {
                Ai = "02",
                Description = "Identification of trade items contained in a logistic unit",
                Title = "CONTENT",
                Format = "N14",
                Regex = @"\d{14}",
                CheckDigit = true,
                Mandatory = "00 AND 37",
                Invalid = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_10 { get; } = new()
            {
                Ai = "10",
                Description = "Batch or lot number",
                Title = "BATCH/LOT",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_11 { get; } = new()
            {
                Ai = "11",
                Description = "Production date (YYMMDD)",
                Title = "PROD DATE",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_12 = new()
            {
                Ai = "12",
                Description = "Due date for amount on payment slip (YYMMDD)",
                Title = "DUE DATE",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "8020 AND 415",
                DataAttribute = true
            };

            internal static GS1AIData ai_13 { get; } = new()
            {
                Ai = "13",
                Description = "Packaging date (YYMMDD)",
                Title = "PACK DATE",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_15 { get; } = new()
            {
                Ai = "15",
                Description = "Best before date (YYMMDD)",
                Title = "BEST BEFORE or BEST BY",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_16 { get; } = new()
            {
                Ai = "16",
                Description = "Sell by date (YYMMDD)",
                Title = "SELL BY",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_17 { get; } = new()
            {
                Ai = "17",
                Description = "Expiration date (YYMMDD)",
                Title = "USE BY or EXPIRY",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 255, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_20 { get; } = new()
            {
                Ai = "20",
                Description = "Internal product variant",
                Title = "VARIANT",
                Format = "N2",
                Regex = @"(\d{2})",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_21 { get; } = new()
            {
                Ai = "21",
                Description = "Serial number",
                Title = "SERIAL",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 8006)",
                Invalid = "235"
            };

            internal static GS1AIData ai_22 { get; } = new()
            {
                Ai = "22",
                Description = "Consumer product variant",
                Title = "CPV",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01"
            };

            internal static GS1AIData ai_23 { get; } = new()
            {
                Ai = "30",
                Description = "Variable count of items (variable measure trade item)",
                Title = "VAR. COUNT",
                Format = "N..8",
                Regex = @"(\d{0,8})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02)",
                DataAttribute = true
            };

            internal static GS1AIData ai_37 { get; } = new()
            {
                Ai = "37",
                Description = "Count of trade items or trade item pieces contained in a logistic unit",
                Title = "COUNT",
                Format = "N..8",
                Regex = @"(\d{1,8})",
                Fnc1Required = true,
                Mandatory = "oneOf((00 AND 02), (00 AND 8026))",
                DataAttribute = true
            };

            internal static GS1AIData ai_90 { get; } = new()
            {
                Ai = "90",
                Description = "Information mutually agreed between trading partners",
                Title = "INTERNAL",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_91 { get; } = new()
            {
                Ai = "91",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_92 { get; } = new()
            {
                Ai = "92",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_93 { get; } = new()
            {
                Ai = "93",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_94 { get; } = new()
            {
                Ai = "94",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_95 { get; } = new()
            {
                Ai = "95",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_96 { get; } = new()
            {
                Ai = "96",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_97 { get; } = new()
            {
                Ai = "97",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_98 { get; } = new()
            {
                Ai = "98",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_99 { get; } = new()
            {
                Ai = "99",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_235 { get; } = new()
            {
                Ai = "235",
                Description = "Third Party Controlled, Serialised Extension of Global Trade Item Number",
                Title = "TPX",
                Format = "X..28",
                Regex = @"([!%-?A-Z_a-z\x22]{1,28})",
                Fnc1Required = true,
                Mandatory = "01"
            };

            internal static GS1AIData ai_240 { get; } = new()
            {
                Ai = "240",
                Description = "Additional product identification assigned by the manufacturer",
                Title = "ADDITIONAL ID",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_241 { get; } = new()
            {
                Ai = "241",
                Description = "Customer part number",
                Title = "CUST. PART NO.",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_242 { get; } = new()
            {
                Ai = "242",
                Description = "Made-to-Order variation number",
                Title = "MTO VARIANT",
                Format = "N..6",
                Regex = @"(\d{1,6})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            internal static GS1AIData ai_243 { get; } = new()
            {
                Ai = "243",
                Description = "Packaging component number",
                Title = "PCN",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_250 { get; } = new()
            {
                Ai = "250",
                Description = "Secondary serial number",
                Title = "SECONDARY SERIAL",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                Mandatory = "oneOf((01 AND 21), (8006 AND 21))",
                DataAttribute = true
            };

            internal static GS1AIData ai_251 { get; } = new()
            {
                Ai = "251",
                Description = "Reference to source entity",
                Title = "REF. TO SOURCE",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 8006)",
                DataAttribute = true
            };

            internal static GS1AIData ai_253 { get; } = new()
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

            internal static GS1AIData ai_254 { get; } = new()
            {
                Ai = "254",
                Description = "Global Location Number extension component",
                Title = "GLN EXTENSION COMPONENT",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "414"
            };

            internal static GS1AIData ai_255 { get; } = new()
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
                DataAttribute = true
            };

            internal static GS1AIData ai_400 { get; } = new()
            {
                Ai = "400",
                Description = "Customer purchase order number",
                Title = "ORDER NUMBER",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_401 { get; } = new()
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

            internal static GS1AIData ai_402 { get; } = new()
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

            internal static GS1AIData ai_403 { get; } = new()
            {
                Ai = "403",
                Description = "Routing code",
                Title = "ROUTE",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                Mandatory = "00",
                DataAttribute = true
            };

            internal static GS1AIData ai_410 { get; } = new()
            {
                Ai = "410",
                Description = "Ship to / Deliver to Global Location Number",
                Title = "SHIP TO LOC",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_411 { get; } = new()
            {
                Ai = "411",
                Description = "Bill to / Invoice to Global Location Number",
                Title = "BILL TO",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_412 { get; } = new()
            {
                Ai = "412",
                Description = "Purchased from Global Location Number",
                Title = "PURCHASE FROM",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_413 { get; } = new()
            {
                Ai = "413",
                Description = "Ship for / Deliver for Global Location Number",
                Title = "SHIP FOR LOC",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_414 { get; } = new()
            {
                Ai = "414",
                Description = "Identification of a physical location - Global Location Number",
                Title = "LOC NO.",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                PrimaryKey = true,
                Qualifiers = "(254) OR (7040)",
                DataAttribute = true
            };

            internal static GS1AIData ai_415 { get; } = new()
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
                DataAttribute = true
            };

            internal static GS1AIData ai_416 { get; } = new()
            {
                Ai = "416",
                Description = "Global Location Number of the production or service location",
                Title = "PROD/SERV LOC",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_417 { get; } = new()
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

            internal static GS1AIData ai_420 { get; } = new()
            {
                Ai = "420",
                Description = "Ship to / Deliver to postal code within a single postal authority",
                Title = "SHIP TO POST",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                DataAttribute = true
            };

            internal static GS1AIData ai_421 { get; } = new()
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

            internal static GS1AIData ai_422 { get; } = new()
            {
                Ai = "422",
                Description = "Country of origin of a trade item",
                Title = "BILL TO POST",
                Format = "N3",
                Regex = @"(\d{3})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                Invalid = "426",
                DataAttribute = true
            };

            internal static GS1AIData ai_423 { get; } = new()
            {
                Ai = "423",
                Description = "Country of initial processing",
                Title = "COUNTRY - INITIAL PROCESS",
                Format = "N3+N..12",
                Regex = @"((?:\d{3}){1,5})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02)",
                Invalid = "426",
                DataAttribute = true
            };

            internal static GS1AIData ai_424 { get; } = new()
            {
                Ai = "424",
                Description = "Country of processing",
                Title = "COUNTRY - PROCESS",
                Format = "N3",
                Regex = @"(\d{3})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02)",
                Invalid = "426",
                DataAttribute = true
            };

            internal static GS1AIData ai_425 { get; } = new()
            {
                Ai = "425",
                Description = "Country of disassembly",
                Title = "COUNTRY - DISASSEMBLY",
                Format = "N3+N..12",
                Regex = @"((?:\d{3}){1,5})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02)",
                Invalid = "426",
                DataAttribute = true
            };

            internal static GS1AIData ai_426 { get; } = new()
            {
                Ai = "426",
                Description = "Country covering full process chain",
                Title = "COUNTRY - FULL PROCESS",
                Format = "N3",
                Regex = @"(\d{3})",
                Fnc1Required = true,
                Mandatory = "oneOf(01, 02)",
                DataAttribute = true
            };

            internal static GS1AIData ai_427 { get; } = new()
            {
                Ai = "427",
                Description = "Country subdivision of origin code for a trade item",
                Title = "ORIGIN SUBDIVISION",
                Format = "X..3",
                Regex = @"([!%-?A-Z_a-z\x22]{1,3})",
                Fnc1Required = true,
                Mandatory = "oneOf((422 AND 01), (422 AND 02))",
                DataAttribute = true
            };

            internal static GS1AIData ai_710 { get; } = new()
            {
                Ai = "710",
                Description = "National Healthcare Reimbursement Number - Germany PZN",
                Title = "NHRN PZN",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_711 { get; } = new()
            {
                Ai = "711",
                Description = "National Healthcare Reimbursement Number - France CIP",
                Title = "NHRN CIP",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_712 { get; } = new()
            {
                Ai = "712",
                Description = "National Healthcare Reimbursement Number - Spain CN",
                Title = "NHRN CN",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_713 { get; } = new()
            {
                Ai = "713",
                Description = "National Healthcare Reimbursement Number - Brasil DRN",
                Title = "NHRN DRN",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_714 { get; } = new()
            {
                Ai = "714",
                Description = "National Healthcare Reimbursement Number - Portugal AIM",
                Title = "NHRN AIC",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_715 { get; } = new()
            {
                Ai = "715",
                Description = "National Healthcare Reimbursement Number - United States of America NDC",
                Title = "NHRN NDC",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_716 { get; } = new()
            {
                Ai = "716",
                Description = "National Healthcare Reimbursement Number - Italy AIC",
                Title = "NHRN AIC",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_717 { get; } = new()
            {
                Ai = "717",
                Description = "National Healtcare Reimbursement Number – Costa Rica Sanitary Register Number",
                Title = "NHRN SRN",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01",
                DataAttribute = true
            };

            internal static GS1AIData ai_3100 { get; } = new()
            {
                Ai = "3100",
                Description = "Net weight, kilograms (variable measure trade item)",
                Title = "NET WEIGHT (kg)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3101 OR 3102 OR 3103 OR 3104 OR 3105",
                DataAttribute = true
            };

            internal static GS1AIData ai_3101 { get; } = new()
            {
                Ai = "3101",
                Description = "Net weight, kilograms (variable measure trade item)",
                Title = "NET WEIGHT (kg)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3101 OR 3102 OR 3103 OR 3104 OR 3105",
                DataAttribute = true
            };

            internal static GS1AIData ai_3102 { get; } = new()
            {
                Ai = "3102",
                Description = "Net weight, kilograms (variable measure trade item)",
                Title = "NET WEIGHT (kg)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3101 OR 3102 OR 3103 OR 3104 OR 3105",
                DataAttribute = true
            };

            internal static GS1AIData ai_3103 { get; } = new()
            {
                Ai = "3103",
                Description = "Net weight, kilograms (variable measure trade item)",
                Title = "NET WEIGHT (kg)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3101 OR 3102 OR 3103 OR 3104 OR 3105",
                DataAttribute = true
            };

            internal static GS1AIData ai_3104 { get; } = new()
            {
                Ai = "3104",
                Description = "Net weight, kilograms (variable measure trade item)",
                Title = "NET WEIGHT (kg)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3101 OR 3102 OR 3103 OR 3104 OR 3105",
                DataAttribute = true
            };

            internal static GS1AIData ai_3105 { get; } = new()
            {
                Ai = "3105",
                Description = "Net weight, kilograms (variable measure trade item)",
                Title = "NET WEIGHT (kg)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3101 OR 3102 OR 3103 OR 3104 OR 3105",
                DataAttribute = true
            };

            internal static GS1AIData ai_3110 { get; } = new()
            {
                Ai = "3110",
                Description = "Length or first dimension, metres (variable measure trade item)",
                Title = "LENGTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3111 OR 3112 OR 3113 OR 3114 OR 3115",
                DataAttribute = true
            };

            internal static GS1AIData ai_3111 { get; } = new()
            {
                Ai = "3111",
                Description = "Length or first dimension, metres (variable measure trade item)",
                Title = "LENGTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3111 OR 3112 OR 3113 OR 3114 OR 3115",
                DataAttribute = true
            };

            internal static GS1AIData ai_3112 { get; } = new()
            {
                Ai = "3112",
                Description = "Length or first dimension, metres (variable measure trade item)",
                Title = "LENGTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3111 OR 3112 OR 3113 OR 3114 OR 3115",
                DataAttribute = true
            };

            internal static GS1AIData ai_3113 { get; } = new()
            {
                Ai = "3113",
                Description = "Length or first dimension, metres (variable measure trade item)",
                Title = "LENGTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3111 OR 3112 OR 3113 OR 3114 OR 3115",
                DataAttribute = true
            };

            internal static GS1AIData ai_3114 { get; } = new()
            {
                Ai = "3114",
                Description = "Length or first dimension, metres (variable measure trade item)",
                Title = "LENGTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3111 OR 3112 OR 3113 OR 3114 OR 3115",
                DataAttribute = true
            };

            internal static GS1AIData ai_3115 { get; } = new()
            {
                Ai = "3115",
                Description = "Length or first dimension, metres (variable measure trade item)",
                Title = "LENGTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3111 OR 3112 OR 3113 OR 3114 OR 3115",
                DataAttribute = true
            };

            internal static GS1AIData ai_3120 { get; } = new()
            {
                Ai = "3120",
                Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
                Title = "WIDTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3121 OR 3122 OR 3123 OR 3124 OR 3125",
                DataAttribute = true
            };

            internal static GS1AIData ai_3121 { get; } = new()
            {
                Ai = "3121",
                Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
                Title = "WIDTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3121 OR 3122 OR 3123 OR 3124 OR 3125",
                DataAttribute = true
            };

            internal static GS1AIData ai_3122 { get; } = new()
            {
                Ai = "3122",
                Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
                Title = "WIDTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3121 OR 3122 OR 3123 OR 3124 OR 3125",
                DataAttribute = true
            };

            internal static GS1AIData ai_3123 { get; } = new()
            {
                Ai = "3123",
                Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
                Title = "WIDTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3121 OR 3122 OR 3123 OR 3124 OR 3125",
                DataAttribute = true
            };

            internal static GS1AIData ai_3124 { get; } = new()
            {
                Ai = "3124",
                Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
                Title = "WIDTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3121 OR 3122 OR 3123 OR 3124 OR 3125",
                DataAttribute = true
            };

            internal static GS1AIData ai_3125 { get; } = new()
            {
                Ai = "3125",
                Description = "Width, diameter, or second dimension, metres (variable measure trade item)",
                Title = "WIDTH (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3121 OR 3122 OR 3123 OR 3124 OR 3125",
                DataAttribute = true
            };

            internal static GS1AIData ai_3130 { get; } = new()
            {
                Ai = "3130",
                Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
                Title = "HEIGHT (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3131 OR 3132 OR 3133 OR 3134 OR 3135",
                DataAttribute = true
            };

            internal static GS1AIData ai_3131 { get; } = new()
            {
                Ai = "3131",
                Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
                Title = "HEIGHT (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3131 OR 3132 OR 3133 OR 3134 OR 3135",
                DataAttribute = true
            };

            internal static GS1AIData ai_3132 { get; } = new()
            {
                Ai = "3132",
                Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
                Title = "HEIGHT (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3131 OR 3132 OR 3133 OR 3134 OR 3135",
                DataAttribute = true
            };

            internal static GS1AIData ai_3133 { get; } = new()
            {
                Ai = "3133",
                Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
                Title = "HEIGHT (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3131 OR 3132 OR 3133 OR 3134 OR 3135",
                DataAttribute = true
            };

            internal static GS1AIData ai_3134 { get; } = new()
            {
                Ai = "3134",
                Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
                Title = "HEIGHT (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3131 OR 3132 OR 3133 OR 3134 OR 3135",
                DataAttribute = true
            };

            internal static GS1AIData ai_3135 { get; } = new()
            {
                Ai = "3135",
                Description = "Depth, thickness, height, or third dimension, metres (variable measure trade item)",
                Title = "HEIGHT (m)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3131 OR 3132 OR 3133 OR 3134 OR 3135",
                DataAttribute = true
            };

            internal static GS1AIData ai_3140 { get; } = new()
            {
                Ai = "3140",
                Description = "Area, square metres (variable measure trade item)",
                Title = "AREA (m²)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3141 OR 3142 OR 3143 OR 3144 OR 3145",
                DataAttribute = true
            };

            internal static GS1AIData ai_3141 { get; } = new()
            {
                Ai = "3141",
                Description = "Area, square metres (variable measure trade item)",
                Title = "AREA (m²)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3141 OR 3142 OR 3143 OR 3144 OR 3145",
                DataAttribute = true
            };

            internal static GS1AIData ai_3142 { get; } = new()
            {
                Ai = "3142",
                Description = "Area, square metres (variable measure trade item)",
                Title = "AREA (m²)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3141 OR 3142 OR 3143 OR 3144 OR 3145",
                DataAttribute = true
            };

            internal static GS1AIData ai_3143 { get; } = new()
            {
                Ai = "3143",
                Description = "Area, square metres (variable measure trade item)",
                Title = "AREA (m²)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3141 OR 3142 OR 3143 OR 3144 OR 3145",
                DataAttribute = true
            };

            internal static GS1AIData ai_3144 { get; } = new()
            {
                Ai = "3144",
                Description = "Area, square metres (variable measure trade item)",
                Title = "AREA (m²)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3141 OR 3142 OR 3143 OR 3144 OR 3145",
                DataAttribute = true
            };

            internal static GS1AIData ai_3145 { get; } = new()
            {
                Ai = "3145",
                Description = "Area, square metres (variable measure trade item)",
                Title = "AREA (m²)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3141 OR 3142 OR 3143 OR 3144 OR 3145",
                DataAttribute = true
            };

            internal static GS1AIData ai_3150 { get; } = new()
            {
                Ai = "3150",
                Description = "Net volume, litres (variable measure trade item)",
                Title = "NET VOLUME (l)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3151 OR 3152 OR 3153 OR 3154 OR 3155",
                DataAttribute = true
            };

            internal static GS1AIData ai_3151 { get; } = new()
            {
                Ai = "3151",
                Description = "Net volume, litres (variable measure trade item)",
                Title = "NET VOLUME (l)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3151 OR 3152 OR 3153 OR 3154 OR 3155",
                DataAttribute = true
            };

            internal static GS1AIData ai_3152 { get; } = new()
            {
                Ai = "3152",
                Description = "Net volume, litres (variable measure trade item)",
                Title = "NET VOLUME (l)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3151 OR 3152 OR 3153 OR 3154 OR 3155",
                DataAttribute = true
            };

            internal static GS1AIData ai_3153 { get; } = new()
            {
                Ai = "3153",
                Description = "Net volume, litres (variable measure trade item)",
                Title = "NET VOLUME (l)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3151 OR 3152 OR 3153 OR 3154 OR 3155",
                DataAttribute = true
            };

            internal static GS1AIData ai_3154 { get; } = new()
            {
                Ai = "3154",
                Description = "Net volume, litres (variable measure trade item)",
                Title = "NET VOLUME (l)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3151 OR 3152 OR 3153 OR 3154 OR 3155",
                DataAttribute = true
            };

            internal static GS1AIData ai_3155 { get; } = new()
            {
                Ai = "3155",
                Description = "Net volume, litres (variable measure trade item)",
                Title = "NET VOLUME (l)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3151 OR 3152 OR 3153 OR 3154 OR 3155",
                DataAttribute = true
            };

            internal static GS1AIData ai_3160 { get; } = new()
            {
                Ai = "3160",
                Description = "Net volume, cubic metres (variable measure trade item)",
                Title = "NET VOLUME (m³)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3161 OR 3162 OR 3163 OR 3164 OR 3165",
                DataAttribute = true
            };

            internal static GS1AIData ai_3161 { get; } = new()
            {
                Ai = "3161",
                Description = "Net volume, cubic metres (variable measure trade item)",
                Title = "NET VOLUME (m³)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3161 OR 3162 OR 3163 OR 3164 OR 3165",
                DataAttribute = true
            };

            internal static GS1AIData ai_3162 { get; } = new()
            {
                Ai = "3162",
                Description = "Net volume, cubic metres (variable measure trade item)",
                Title = "NET VOLUME (m³)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3161 OR 3162 OR 3163 OR 3164 OR 3165",
                DataAttribute = true
            };

            internal static GS1AIData ai_3163 { get; } = new()
            {
                Ai = "3163",
                Description = "Net volume, cubic metres (variable measure trade item)",
                Title = "NET VOLUME (m³)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3161 OR 3162 OR 3163 OR 3164 OR 3165",
                DataAttribute = true
            };

            internal static GS1AIData ai_3164 { get; } = new()
            {
                Ai = "3164",
                Description = "Net volume, cubic metres (variable measure trade item)",
                Title = "NET VOLUME (m³)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3161 OR 3162 OR 3163 OR 3164 OR 3165",
                DataAttribute = true
            };

            internal static GS1AIData ai_3165 { get; } = new()
            {
                Ai = "3165",
                Description = "Net volume, cubic metres (variable measure trade item)",
                Title = "NET VOLUME (m³)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3161 OR 3162 OR 3163 OR 3164 OR 3165",
                DataAttribute = true
            };

            internal static GS1AIData ai_3200 { get; } = new()
            {
                Ai = "3200",
                Description = "Net weight, pounds (variable measure trade item)",
                Title = "NET WEIGHT (lb)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3201 OR 3202 OR 3203 OR 3204 OR 3205",
                DataAttribute = true
            };

            internal static GS1AIData ai_3201 { get; } = new()
            {
                Ai = "3201",
                Description = "Net weight, pounds (variable measure trade item)",
                Title = "NET WEIGHT (lb)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3201 OR 3202 OR 3203 OR 3204 OR 3205",
                DataAttribute = true
            };

            internal static GS1AIData ai_3202 { get; } = new()
            {
                Ai = "3202",
                Description = "Net weight, pounds (variable measure trade item)",
                Title = "NET WEIGHT (lb)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3201 OR 3202 OR 3203 OR 3204 OR 3205",
                DataAttribute = true
            };

            internal static GS1AIData ai_3203 { get; } = new()
            {
                Ai = "3203",
                Description = "Net weight, pounds (variable measure trade item)",
                Title = "NET WEIGHT (lb)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3201 OR 3202 OR 3203 OR 3204 OR 3205",
                DataAttribute = true
            };

            internal static GS1AIData ai_3204 { get; } = new()
            {
                Ai = "3204",
                Description = "Net weight, pounds (variable measure trade item)",
                Title = "NET WEIGHT (lb)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3201 OR 3202 OR 3203 OR 3204 OR 3205",
                DataAttribute = true
            };

            internal static GS1AIData ai_3205 { get; } = new()
            {
                Ai = "3205",
                Description = "Net weight, pounds (variable measure trade item)",
                Title = "NET WEIGHT (lb)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3201 OR 3202 OR 3203 OR 3204 OR 3205",
                DataAttribute = true
            };

            internal static GS1AIData ai_3210 { get; } = new()
            {
                Ai = "3210",
                Description = "Length or first dimension, inches (variable measure trade item)",
                Title = "LENGTH (in)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3211 OR 3212 OR 3213 OR 3214 OR 3215",
                DataAttribute = true
            };

            internal static GS1AIData ai_3211 { get; } = new()
            {
                Ai = "3211",
                Description = "Length or first dimension, inches (variable measure trade item)",
                Title = "LENGTH (in)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3211 OR 3212 OR 3213 OR 3214 OR 3215",
                DataAttribute = true
            };

            internal static GS1AIData ai_3212 { get; } = new()
            {
                Ai = "3212",
                Description = "Length or first dimension, inches (variable measure trade item)",
                Title = "LENGTH (in)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3211 OR 3212 OR 3213 OR 3214 OR 3215",
                DataAttribute = true
            };

            internal static GS1AIData ai_3213 { get; } = new()
            {
                Ai = "3213",
                Description = "Length or first dimension, inches (variable measure trade item)",
                Title = "LENGTH (in)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3211 OR 3212 OR 3213 OR 3214 OR 3215",
                DataAttribute = true
            };

            internal static GS1AIData ai_3214 { get; } = new()
            {
                Ai = "3214",
                Description = "Length or first dimension, inches (variable measure trade item)",
                Title = "LENGTH (in)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3211 OR 3212 OR 3213 OR 3214 OR 3215",
                DataAttribute = true
            };

            internal static GS1AIData ai_3215 { get; } = new()
            {
                Ai = "3215",
                Description = "Length or first dimension, inches (variable measure trade item)",
                Title = "LENGTH (in)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3211 OR 3212 OR 3213 OR 3214 OR 3215",
                DataAttribute = true
            };

            internal static GS1AIData ai_3220 { get; } = new()
            {
                Ai = "3220",
                Description = "Length or first dimension, feet (variable measure trade item)",
                Title = "LENGTH (ft)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3221 OR 3222 OR 3223 OR 3224 OR 3225",
                DataAttribute = true
            };

            internal static GS1AIData ai_3221 { get; } = new()
            {
                Ai = "3221",
                Description = "Length or first dimension, feet (variable measure trade item)",
                Title = "LENGTH (ft)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3221 OR 3222 OR 3223 OR 3224 OR 3225",
                DataAttribute = true
            };

            internal static GS1AIData ai_3222 { get; } = new()
            {
                Ai = "3222",
                Description = "Length or first dimension, feet (variable measure trade item)",
                Title = "LENGTH (ft)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3221 OR 3222 OR 3223 OR 3224 OR 3225",
                DataAttribute = true
            };

            internal static GS1AIData ai_3223 { get; } = new()
            {
                Ai = "3223",
                Description = "Length or first dimension, feet (variable measure trade item)",
                Title = "LENGTH (ft)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3221 OR 3222 OR 3223 OR 3224 OR 3225",
                DataAttribute = true
            };

            internal static GS1AIData ai_3224 { get; } = new()
            {
                Ai = "3224",
                Description = "Length or first dimension, feet (variable measure trade item)",
                Title = "LENGTH (ft)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3221 OR 3222 OR 3223 OR 3224 OR 3225",
                DataAttribute = true
            };

            internal static GS1AIData ai_3225 { get; } = new()
            {
                Ai = "3225",
                Description = "Length or first dimension, feet (variable measure trade item)",
                Title = "LENGTH (ft)",
                Format = "N6",
                Regex = @"(\d{6})",
                Mandatory = "oneOf(01, 02)",
                Invalid = "3221 OR 3222 OR 3223 OR 3224 OR 3225",
                DataAttribute = true
            };





















    }
}
