
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class CropRotation
{
    // Properties (match JSON exactly)
    public string CropName { get; set; }
    public bool IsNitrogenFixer { get; set; }
    public bool IsNitrogenDepleter { get; set; }

    // Method (logic for recommendation)
    public string GetNextCrop()
    {
        if (IsNitrogenDepleter)
        {
            return "Beans (Nitrogen Fixer)";
        }
        else if (IsNitrogenFixer)
        {
            return "Leafy Greens (Lettuce/Spinach)";
        }
        else
        {
            return "Root Crops (Carrots/Onions)";
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Crop Rotation Planner (JSON Version) ===\n");

        // 1. Read JSON file
        string json = File.ReadAllText("crops.json");

        // 2. Convert JSON into array of objects (List)
        List<CropRotation> crops =
            JsonSerializer.Deserialize<List<CropRotation>>(json);

        // Safety check (in case JSON fails)
        if (crops == null)
        {
            Console.WriteLine("Error: Could not load crop data.");
            return;
        }

        // 3. Loop through array of objects
        foreach (CropRotation crop in crops)
        {
            Console.WriteLine("Crop Name: " + crop.CropName);
            Console.WriteLine("Is Nitrogen Fixer: " + crop.IsNitrogenFixer);
            Console.WriteLine("Is Nitrogen Depleter: " + crop.IsNitrogenDepleter);

            // 4. METHOD CALL ON CLASS INSTANCE (REQUIRED)
            Console.WriteLine("Next Crop Recommendation: " + crop.GetNextCrop());

            Console.WriteLine("-----------------------------------");
        }

        Console.WriteLine("\nProgram complete.");
    }
}