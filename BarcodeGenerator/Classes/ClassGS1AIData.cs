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
    // Using a struct for GS1 AI data to provide value semantics and efficient memory usage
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

        //internal List<string> mandatory { get; set; }
        //internal List<string> invalid { get; set; }
        //internal List<string> qualifiers { get; set; }

        // Add GS1 AI data here - Not all of the data must be added to the GS1AIData record type
        internal static void AddGS1Data()
        {
            GS1AIData ai_00 = new()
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

            GS1AIData ai_01 = new()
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

            GS1AIData ai_02 = new()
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

            GS1AIData ai_10 = new()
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

            GS1AIData ai_11 = new()
            {
                Ai = "11",
                Description = "Production date (YYMMDD)",
                Title = "PROD DATE",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            GS1AIData ai_12 = new()
            {
                Ai = "12",
                Description = "Due date for amount on payment slip (YYMMDD)",
                Title = "DUE DATE",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "8020 AND 415",
                DataAttribute = true
            };

            GS1AIData ai_13 = new()
            {
                Ai = "13",
                Description = "Packaging date (YYMMDD)",
                Title = "PACK DATE",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            GS1AIData ai_15 = new()
            {
                Ai = "15",
                Description = "Best before date (YYMMDD)",
                Title = "BEST BEFORE or BEST BY",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            GS1AIData ai_16 = new()
            {
                Ai = "16",
                Description = "Sell by date (YYMMDD)",
                Title = "SELL BY",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            GS1AIData ai_17 = new()
            {
                Ai = "17",
                Description = "Expiration date (YYMMDD)",
                Title = "USE BY or EXPIRY",
                Format = "N6",
                Regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                Mandatory = "oneOf(01, 02, 255, 8006, 8026)",
                DataAttribute = true
            };

            GS1AIData ai_20 = new()
            {
                Ai = "20",
                Description = "Internal product variant",
                Title = "VARIANT",
                Format = "N2",
                Regex = @"(\d{2})",
                Mandatory = "oneOf(01, 02, 8006, 8026)",
                DataAttribute = true
            };

            GS1AIData ai_21 = new()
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

            GS1AIData ai_22 = new()
            {
                Ai = "22",
                Description = "Consumer product variant",
                Title = "CPV",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "01"
            };

            GS1AIData ai_23 = new()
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

            GS1AIData ai_37 = new()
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

            GS1AIData ai_90 = new()
            {
                Ai = "90",
                Description = "Information mutually agreed between trading partners",
                Title = "INTERNAL",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_91 = new()
            {
                Ai = "91",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_92 = new()
            {
                Ai = "92",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_93 = new()
            {
                Ai = "93",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_94 = new()
            {
                Ai = "94",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_95 = new()
            {
                Ai = "95",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_96 = new()
            {
                Ai = "96",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_97 = new()
            {
                Ai = "97",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_98 = new()
            {
                Ai = "98",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_99 = new()
            {
                Ai = "99",
                Description = "Company internal information",
                Title = "INTERNAL",
                Format = "X..90",
                Regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_235 = new()
            {
                Ai = "235",
                Description = "Third Party Controlled, Serialised Extension of Global Trade Item Number",
                Title = "TPX",
                Format = "X..28",
                Regex = @"([!%-?A-Z_a-z\x22]{1,28})",
                Fnc1Required = true,
                Mandatory = "01"
            };

            GS1AIData ai_240 = new()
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

            GS1AIData ai_241 = new()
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

            GS1AIData ai_242 = new()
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

            GS1AIData ai_243 = new()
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

            GS1AIData ai_250 = new()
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

            GS1AIData ai_251 = new()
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

            GS1AIData ai_253 = new()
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

            GS1AIData ai_254 = new()
            {
                Ai = "254",
                Description = "Global Location Number extension component",
                Title = "GLN EXTENSION COMPONENT",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                Mandatory = "414"
            };

            GS1AIData ai_255 = new()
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

            GS1AIData ai_400 = new()
            {
                Ai = "400",
                Description = "Customer purchase order number",
                Title = "ORDER NUMBER",
                Format = "X..30",
                Regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_401 = new()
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

            GS1AIData ai_402 = new()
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

            GS1AIData ai_403 = new()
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

            GS1AIData ai_410 = new()
            {
                Ai = "410",
                Description = "Ship to / Deliver to Global Location Number",
                Title = "SHIP TO LOC",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            GS1AIData ai_411 = new()
            {
                Ai = "411",
                Description = "Bill to / Invoice to Global Location Number",
                Title = "BILL TO",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            GS1AIData ai_412 = new()
            {
                Ai = "412",
                Description = "Purchased from Global Location Number",
                Title = "PURCHASE FROM",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            GS1AIData ai_413 = new()
            {
                Ai = "413",
                Description = "Ship for / Deliver for Global Location Number",
                Title = "SHIP FOR LOC",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            GS1AIData ai_414 = new()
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

            GS1AIData ai_415 = new()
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

            GS1AIData ai_416 = new()
            {
                Ai = "416",
                Description = "Global Location Number of the production or service location",
                Title = "PROD/SERV LOC",
                Format = "N13",
                Regex = @"(\d{13})",
                CheckDigit = true,
                DataAttribute = true
            };

            GS1AIData ai_417 = new()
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

            GS1AIData ai_420 = new()
            {
                Ai = "420",
                Description = "Ship to / Deliver to postal code within a single postal authority",
                Title = "SHIP TO POST",
                Format = "X..20",
                Regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                Fnc1Required = true,
                DataAttribute = true
            };

            GS1AIData ai_421 = new()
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

            GS1AIData ai_422 = new()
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

            GS1AIData ai_423 = new()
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

            GS1AIData ai_424 = new()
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

            GS1AIData ai_425 = new()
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

            GS1AIData ai_426 = new()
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

            GS1AIData ai_427 = new()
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

            GS1AIData ai_710 = new()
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

            GS1AIData ai_711 = new()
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

            GS1AIData ai_712 = new()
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

            GS1AIData ai_713 = new()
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

            GS1AIData ai_714 = new()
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

            GS1AIData ai_715 = new()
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

            GS1AIData ai_716 = new()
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

            GS1AIData ai_717 = new()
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

            GS1AIData ai_3100 = new()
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

            GS1AIData ai_3101 = new()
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

            GS1AIData ai_3102 = new()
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

            GS1AIData ai_3103 = new()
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

            GS1AIData ai_3104 = new()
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

            GS1AIData ai_3105 = new()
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

            GS1AIData ai_3110 = new()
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

            GS1AIData ai_3111 = new()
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

            GS1AIData ai_3112 = new()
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

            GS1AIData ai_3113 = new()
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

            GS1AIData ai_3114 = new()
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

            GS1AIData ai_3115 = new()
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




















            Debug.WriteLine($"ai_00 struct: {ai_00.Title}");
            Debug.WriteLine($"ai_00 struct: {ai_00}");
        }
    }

    //// Using a record type for GS1 AI data to make it immutable and concise
    //internal class ClassGS1AIData
    //{
    //    public record GS1AIData(
    //        string Ai,
    //        string Title,
    //        string Description,
    //        string Format,
    //        string Regex,
    //        bool Optional,
    //        string Type,
    //        bool FixedLength,
    //        int Length,
    //        bool CheckDigit,
    //        bool PrimaryKey,
    //        bool DataAttribute,
    //        List<string> Mandatory,
    //        List<string> Invalid,
    //        List<string> Qualifiers);

    //    public static void AddGS1Data()
    //    {
    //        // Add GS1 AI data here - All of the data must be added to the GS1AIData record type, which is immutable and concise.
    //        GS1AIData ai_00 = new(
    //            Ai: "00",
    //            Title: "SSCC",
    //            Description: "Serial Shipping Container Code",
    //            Format: "N18",
    //            Regex: @"\d{18}",
    //            Optional: false,
    //            Type: "numeric",
    //            FixedLength: true,
    //            Length: 18,
    //            CheckDigit: true,
    //            PrimaryKey: true,
    //            DataAttribute: true,
    //            Mandatory: new List<string>(),
    //            Invalid: new List<string>(),
    //            Qualifiers: new List<string>());

    //        GS1AIData ai_01 = new(Ai: "01", Title: "GTIN", Description: "Global Trade Item Number", Format: "N14", Regex: @"\d{14}", Optional: false, Type: "numeric", FixedLength: true, Length: 14, CheckDigit: true, PrimaryKey: true, DataAttribute: true, Mandatory: [], Invalid: ["02", "03", "255", "37"], Qualifiers: ["22", "10", "21", "235"]);
    //        GS1AIData ai_02 = new(Ai: "02", Title: "CONTENT", Description: "Identification of trade items contained in a logistic unit", Format: "N14", Regex: @"\d{14}", Optional: false, Type: "numeric", FixedLength: true, Length: 14, CheckDigit: true, PrimaryKey: false, DataAttribute: true, Mandatory: ["00", "37"], Invalid: ["01"], Qualifiers: []);

    //        Debug.WriteLine($"ai_00 record: {ai_00.Title}");
    //        Debug.WriteLine($"ai_01 record: {ai_01}");
    //        Debug.WriteLine($"ai_01 record: {ai_01.Invalid[0]}");
    //        Debug.WriteLine($"ai_02 record: {ai_02}");
    //    }
    //}



    //// Using a class for GS1 AI data to allow for mutability and more complex behavior
    //internal class ClassGS1AIData2
    //{
    //    public string? Ai { get; set; }
    //    public string? Title { get; set; }
    //    public string? Description { get; set; }
    //    public string? Format { get; set; }
    //    public string? Regex { get; set; }
    //    public bool Optional { get; set; }
    //    public string? Type { get; set; }
    //    public bool FixedLength { get; set; }
    //    public int Length { get; set; }
    //    public bool CheckDigit { get; set; }
    //    public bool PrimaryKey { get; set; }
    //    public bool DataAttribute { get; set; }
    //    public List<string>? Mandatory { get; set; }
    //    public List<string>? Invalid { get; set; }
    //    public List<string>? Qualifiers { get; set; }

    //    Add GS1 AI data here - Not all of the data must be added to the GS1AIData record type
    //    public static void AddGS1Data2()
    //    {
    //        var ai_00 = new ClassGS1AIData2
    //        {
    //            Ai = "00",
    //            Title = "SSCC",
    //            Description = "Serial Shipping Container Code",
    //            Format = "N18",
    //            Regex = @"\d{18}",
    //            Optional = false,
    //            Type = "numeric",
    //            FixedLength = true,
    //            Length = 18,
    //            CheckDigit = true,
    //            PrimaryKey = true,
    //            DataAttribute = true,
    //            Mandatory = new List<string>(),
    //            Invalid = new List<string>(),
    //            Qualifiers = new List<string>()
    //        };

    //        Debug.WriteLine($"ai_00 class: {ai_00.Title}");
    //        Debug.WriteLine($"ai_00 class: {ai_00}");

    //    }
    //}



    //// Using a struct for GS1 AI data to provide value semantics and efficient memory usage
    //internal struct ClassGS1AIData3
    //{
    //    public string Ai { get; set; }
    //    public string Title { get; set; }
    //    public string Description { get; set; }
    //    public string Format { get; set; }
    //    public string Regex { get; set; }
    //    public bool Optional { get; set; }
    //    public string Type { get; set; }
    //    public bool FixedLength { get; set; }
    //    public int Length { get; set; }
    //    public bool CheckDigit { get; set; }
    //    public bool PrimaryKey { get; set; }
    //    public bool DataAttribute { get; set; }
    //    public List<string> Mandatory { get; set; }
    //    public List<string> Invalid { get; set; }
    //    public List<string> Qualifiers { get; set; }


    //    // Add GS1 AI data here - Not all of the data must be added to the GS1AIData record type
    //    public static void AddGS1Data3()
    //    {
    //        ClassGS1AIData3 ai_00 = new ClassGS1AIData3();
    //        ai_00.Ai = "00";
    //        ai_00.Title = "SSCC";
    //        ai_00.Description = "Serial Shipping Container Code";
    //        ai_00.Format = "N18";
    //        ai_00.Regex = @"\d{18}";
    //        ai_00.Optional = false;
    //        ai_00.Type = "numeric";
    //        ai_00.FixedLength = true;
    //        ai_00.CheckDigit = true;
    //        ai_00.PrimaryKey = true;
    //        ai_00.DataAttribute = true;
    //        ai_00.Mandatory = new List<string>();
    //        ai_00.Invalid = new List<string>();
    //        ai_00.Qualifiers = new List<string>();

    //        Debug.WriteLine($"ai_00 struct: {ai_00.Title}");
    //        Debug.WriteLine($"ai_00 struct: {ai_00}");
    //    }
    //}



    //// Using a struct for GS1 AI data to provide value semantics and efficient memory usage
    //internal struct ClassGS1AIData4
    //{
    //    public string Ai { get; set; }
    //    public string Title { get; set; }
    //    public string Flags { get; set; }
    //    public string Specification { get; set; }
    //    public string Attributes { get; set; }

    //    // Add GS1 AI data here - Not all of the data must be added to the GS1AIData record type
    //    // https://github.com/gs1/gs1-syntax-dictionary
    //    // https://github.com/gs1/gs1-syntax-dictionary/blob/2026-01-27/gs1-syntax-dictionary.txt
    //    public static void AddGS1Data4()
    //    {
    //        ClassGS1AIData4 ai_00 = new()
    //        {
    //            Ai = "00",
    //            Title = "SSCC",
    //            Flags = "*?",
    //            Specification = "N18,csum,gcppos2",
    //            Attributes = "dlpkey"
    //        };

    //        ClassGS1AIData4 ai_01 = new()
    //        {
    //            Ai = "01",
    //            Title = "GTIN",
    //            Flags = "*?",
    //            Specification = "N14,csum,gcppos2",
    //            Attributes = "ex=255,37 dlpkey=22,10,21|235"
    //        };

    //        ClassGS1AIData4 ai_02 = new()
    //        {
    //            Ai = "02",
    //            Title = "CONTENT",
    //            Flags = "*?",
    //            Specification = "N14,csum,gcppos2",
    //            Attributes = "ex=01,03 req=37"
    //        };

    //        Debug.WriteLine($"ai_00 struct: {ai_00.Title}");
    //        Debug.WriteLine($"ai_00 struct: {ai_00}");
    //    }
    //}
}