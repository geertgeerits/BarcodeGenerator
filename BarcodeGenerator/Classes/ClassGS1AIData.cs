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



    // Using a struct for GS1 AI data to provide value semantics and efficient memory usage
    internal struct ClassGS1AIData4
    {
        public string Ai { get; set; }
        public string Title { get; set; }
        public string Flags { get; set; }
        public string Specification { get; set; }
        public string Attributes { get; set; }

        // Add GS1 AI data here - Not all of the data must be added to the GS1AIData record type
        // https://github.com/gs1/gs1-syntax-dictionary
        // https://github.com/gs1/gs1-syntax-dictionary/blob/2026-01-27/gs1-syntax-dictionary.txt
        public static void AddGS1Data4()
        {
            ClassGS1AIData4 ai_00 = new()
            {
                Ai = "00",
                Title = "SSCC",
                Flags = "*?",
                Specification = "N18,csum,gcppos2",
                Attributes = "dlpkey"
            };

            ClassGS1AIData4 ai_01 = new()
            {
                Ai = "01",
                Title = "GTIN",
                Flags = "*?",
                Specification = "N14,csum,gcppos2",
                Attributes = "ex=255,37 dlpkey=22,10,21|235"
            };

            ClassGS1AIData4 ai_02 = new()
            {
                Ai = "02",
                Title = "CONTENT",
                Flags = "*?",
                Specification = "N14,csum,gcppos2",
                Attributes = "ex=01,03 req=37"
            };

            Debug.WriteLine($"ai_00 struct: {ai_00.Title}");
            Debug.WriteLine($"ai_00 struct: {ai_00}");
        }
    }
}