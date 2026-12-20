using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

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



    // Using a struct for GS1 AI data to provide value semantics and efficient memory usage
    // https://ref.gs1.org/ai/
    internal struct GS1AIData
    {
        internal string ai { get; set; }
        internal string description { get; set; }
        internal string title { get; set; }
        internal string format { get; set; }
        internal string regex { get; set; }
        internal bool fnc1Required { get; set; }
        internal string mandatory { get; set; }
        internal string invalid { get; set; }
        internal bool primaryKey { get; set; }
        internal string qualifiers { get; set; }
        internal bool dataAttribute { get; set; }

        //internal List<string> mandatory { get; set; }
        //internal List<string> invalid { get; set; }
        //internal List<string> qualifiers { get; set; }

        // Add GS1 AI data here - Not all of the data must be added to the GS1AIData record type
        internal static void AddGS1Data()
        {
            GS1AIData ai_00 = new()
            {
                ai = "00",
                description = "Serial Shipping Container Code",
                title = "SSCC",
                format = "N18",
                regex = @"\d{18}",
                fnc1Required = false,
                primaryKey = true,
                dataAttribute = true
            };

            GS1AIData ai_01 = new()
            {
                ai = "01",
                description = "Global Trade Item Number",
                title = "GTIN",
                format = "N14",
                regex = @"\d{14}",
                fnc1Required = false,
                invalid = "02 OR 03 OR 255 OR 37",
                primaryKey = true,
                qualifiers = "(22 AND 10 AND 21) OR (235)",
                dataAttribute = true
            };

            GS1AIData ai_02 = new()
            {
                ai = "02",
                description = "Identification of trade items contained in a logistic unit"
                title = "CONTENT",
                format = "N14",
                regex = @"\d{14}",
                fnc1Required = false,
                mandatory = "00 AND 37",
                invalid = "01",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_10 = new()
            {
                ai = "10",
                description = "Batch or lot number",
                title = "BATCH/LOT",
                format = "X..20",
                regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                fnc1Required = true,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_11 = new()
            {
                ai = "11",
                description = "Production date (YYMMDD)",
                title = "PROD DATE",
                format = "N6",
                regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                fnc1Required = false,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_12 = new()
            {
                ai = "12",
                description = "Due date for amount on payment slip (YYMMDD)",
                title = "DUE DATE",
                format = "N6",
                regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                fnc1Required = false,
                mandatory = "8020 AND 415",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_13 = new()
            {
                ai = "13",
                description = "Packaging date (YYMMDD)",
                title = "PACK DATE",
                format = "N6",
                regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                fnc1Required = false,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_15 = new()
            {
                ai = "15",
                description = "Best before date (YYMMDD)",
                title = "BEST BEFORE or BEST BY",
                format = "N6",
                regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                fnc1Required = false,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_16 = new()
            {
                ai = "16",
                description = "Sell by date (YYMMDD)",
                title = "SELL BY",
                format = "N6",
                regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                fnc1Required = false,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_17 = new()
            {
                ai = "17",
                description = "Expiration date (YYMMDD)",
                title = "USE BY or EXPIRY",
                format = "N6",
                regex = @"(\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01]))",
                fnc1Required = false,
                mandatory = "oneOf(01, 02, 255, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_20 = new()
            {
                ai = "20",
                description = "Internal product variant",
                title = "VARIANT",
                format = "N2",
                regex = @"(\d{2})",
                fnc1Required = false,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_21 = new()
            {
                ai = "21",
                description = "Serial number",
                title = "SERIAL",
                format = "X..20",
                regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                fnc1Required = true,
                mandatory = "oneOf(01, 8006)",
                invalid = "235",
                primaryKey = false,
                dataAttribute = false
            };

            GS1AIData ai_22 = new()
            {
                ai = "22",
                description = "Consumer product variant",
                title = "CPV",
                format = "X..20",
                regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                fnc1Required = true,
                mandatory = "01",
                primaryKey = false,
                dataAttribute = false
            };

            GS1AIData ai_23 = new()
            {
                ai = "30",
                description = "Variable count of items (variable measure trade item)",
                title = "VAR. COUNT",
                format = "N..8",
                regex = @"(\d{0,8})",
                fnc1Required = true,
                mandatory = "oneOf(01, 02)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_37 = new()
            {
                ai = "37",
                description = "Count of trade items or trade item pieces contained in a logistic unit",
                title = "COUNT",
                format = "N..8",
                regex = @"(\d{1,8})",
                fnc1Required = true,
                mandatory = "oneOf((00 AND 02), (00 AND 8026))",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_90 = new()
            {
                ai = "90",
                description = "Information mutually agreed between trading partners",
                title = "INTERNAL",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_91 = new()
            {
                ai = "91",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_92 = new()
            {
                ai = "92",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_93 = new()
            {
                ai = "93",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_94 = new()
            {
                ai = "94",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_95 = new()
            {
                ai = "95",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_96 = new()
            {
                ai = "96",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_97 = new()
            {
                ai = "97",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_98 = new()
            {
                ai = "98",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_99 = new()
            {
                ai = "99",
                description = "Company internal information",
                title = "INTERNAL",
                format = "X..90",
                regex = @"([!%-?A-Z_a-z\x22]{1,90})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_235 = new()
            {
                ai = "235",
                description = "Third Party Controlled, Serialised Extension of Global Trade Item Number",
                title = "TPX",
                format = "X..28",
                regex = @"([!%-?A-Z_a-z\x22]{1,28})",
                fnc1Required = true,
                mandatory = "01",
                primaryKey = false,
                dataAttribute = false
            };

            GS1AIData ai_240 = new()
            {
                ai = "240",
                description = "Additional product identification assigned by the manufacturer",
                title = "ADDITIONAL ID",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_241 = new()
            {
                ai = "241",
                description = "Customer part number",
                title = "CUST. PART NO.",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_242 = new()
            {
                ai = "242",
                description = "Made-to-Order variation number",
                title = "MTO VARIANT",
                format = "N..6",
                regex = @"(\d{1,6})",
                fnc1Required = true,
                mandatory = "oneOf(01, 02, 8006, 8026)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_243 = new()
            {
                ai = "243",
                description = "Packaging component number",
                title = "PCN",
                format = "X..20",
                regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                fnc1Required = true,
                mandatory = "01",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_250 = new()
            {
                ai = "250",
                description = "Secondary serial number",
                title = "SECONDARY SERIAL",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                mandatory = "oneOf((01 AND 21), (8006 AND 21))",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_251 = new()
            {
                ai = "251",
                description = "Reference to source entity",
                title = "REF. TO SOURCE",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                mandatory = "oneOf(01, 8006)",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_253 = new()
            {
                ai = "253",
                description = "Global Document Type Identifier)",
                title = "GDTI",
                format = "N13[+X..17]",
                regex = @"(\d{13})([!%-?A-Z_a-z\x22]{0,17})",
                fnc1Required = true,
                primaryKey = true,
                dataAttribute = true
            };

            GS1AIData ai_254 = new()
            {
                ai = "254",
                description = "Global Location Number extension component",
                title = "GLN EXTENSION COMPONENT",
                format = "X..20",
                regex = @"([!%-?A-Z_a-z\x22]{1,20})",
                fnc1Required = true,
                mandatory = "414",
                primaryKey = false,
                dataAttribute = false
            };

            GS1AIData ai_255 = new()
            {
                ai = "255",
                description = "Global Coupon Number",
                title = "GCN",
                format = "N13[+N..12]",
                regex = @"(\d{13})(\d{0,12})",
                fnc1Required = true,
                invalid = "01 OR 02 OR 415 OR 8006 OR 8020 OR 8026",
                primaryKey = true,
                dataAttribute = true
            };

            GS1AIData ai_400 = new()
            {
                ai = "400",
                description = "Customer purchase order number",
                title = "ORDER NUMBER",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_401 = new()
            {
                ai = "401",
                description = "Global Identification Number for Consignment",
                title = "GINC",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                primaryKey = true,
                dataAttribute = true
            };

            GS1AIData ai_402 = new()
            {
                ai = "402",
                description = "Global Shipment Identification Number",
                title = "GSIN",
                format = "N17",
                regex = @"(\d{17})",
                fnc1Required = true,
                primaryKey = true,
                dataAttribute = true
            };

            GS1AIData ai_403 = new()
            {
                ai = "403",
                description = "Routing code",
                title = "ROUTE",
                format = "X..30",
                regex = @"([!%-?A-Z_a-z\x22]{1,30})",
                fnc1Required = true,
                mandatory = "00",
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_410 = new()
            {
                ai = "410",
                description = "Ship to / Deliver to Global Location Number",
                title = "SHIP TO LOC",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_411 = new()
            {
                ai = "411",
                description = "Bill to / Invoice to Global Location Number",
                title = "BILL TO",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_412 = new()
            {
                ai = "412",
                description = "Purchased from Global Location Number",
                title = "PURCHASE FROM",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_413 = new()
            {
                ai = "413",
                description = "Ship for / Deliver for Global Location Number",
                title = "SHIP FOR LOC",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_414 = new()
            {
                ai = "414",
                description = "Identification of a physical location - Global Location Number",
                title = "LOC NO.",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                primaryKey = true,
                qualifiers = "(254) OR (7040)",
                dataAttribute = true
            };

            GS1AIData ai_415 = new()
            {
                ai = "415",
                description = "Global Location Number of the invoicing party",
                title = "PAY TO",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                mandatory = "8020",
                primaryKey = true,
                qualifiers = "8020",
                dataAttribute = true
            };

            GS1AIData ai_416 = new()
            {
                ai = "416",
                description = "Global Location Number of the production or service location",
                title = "PROD/SERV LOC",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                primaryKey = false,
                dataAttribute = true
            };

            GS1AIData ai_417 = new()
            {
                ai = "417",
                description = "Party Global Location Number",
                title = "PARTY",
                format = "N13",
                regex = @"(\d{13})",
                fnc1Required = false,
                primaryKey = true,
                qualifiers = "7040",
                dataAttribute = true
            };






















            Debug.WriteLine($"ai_00 struct: {ai_00.title}");
            Debug.WriteLine($"ai_00 struct: {ai_00}");
        }
    }
}