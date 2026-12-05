namespace BarcodeGenerator
{
    internal class ClassLoadDataFromFile
    {
        // Dictionary to hold GS1 Application Identifiers (AI) and their corresponding values
        internal static readonly Dictionary<string, string> dicGs1 = new();

        // Add once in the class - central place for all supported GS1 Application Identifiers (AI) (keys and data attributes)
        internal static readonly Dictionary<string, string> _knownGs1AppIDs = new();

        // Add once in the class - central place for all supported GS1 Application Identifiers (AI) and their value patterns (keys and regex patterns)
        internal static readonly Dictionary<string, string> _knownGs1ValuePatterns = new();

        // Add once in the class - central place for all supported IBAN data (country and length)
        internal static readonly Dictionary<string, int> _knownIbanData = new();

        // Add once in the class - central place for all supported ISO country codes (country name; country code A2; country code A3; country code N3)
        internal static readonly string[,] _knownIsoCountryCodes = new string[249, 4];

        // Add once in the class - central place for all supported ISO currency codes (country name; currency name; currency code A3; currency code N3; minor unit N1)
        internal static readonly string[,] _knownIsoCurrencyCodes = new string[280, 5];

        /// <summary>
        /// Copy the GS1 Application Identifiers and their values from a text file to a dictionary for validation
        /// </summary>
        internal static async Task LoadKnownGs1AppIDsAsync()
        {
            // Load the GS1 Application Identifiers and their values from a text file into the dictionary
            await using var stream = await FileSystem.OpenAppPackageFileAsync("GS1ApplicationIdentifiers.csv");
            using var reader = new StreamReader(stream);

            string? line;
            while ((line = await reader.ReadLineAsync()) is not null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';', 3, StringSplitOptions.TrimEntries);
                if (parts.Length != 3 || string.IsNullOrWhiteSpace(parts[0]))
                {
                    continue;
                }

                if (_knownGs1AppIDs.TryAdd(parts[0], parts[1]))
                {
                    Debug.WriteLine($"Added GS1 Application Identifier: {parts[0]} = {parts[1]}");
                }

                if (_knownGs1ValuePatterns.TryAdd(parts[0], parts[2]))
                {
                    Debug.WriteLine($"Added GS1 Value Pattern: {parts[0]} = {parts[2]}");
                }
            }
        }

        /// <summary>
        /// Loads the known IBAN data from a text file into the dictionary
        /// </summary>
        /// <returns></returns>
        internal static async Task LoadKnownIbanDataAsync()
        {
            // Load the IBAN data from a text file into the dictionary
            await using var stream = await FileSystem.OpenAppPackageFileAsync("IBANData.csv");
            using var reader = new StreamReader(stream);

            string? line;
            while ((line = await reader.ReadLineAsync()) is not null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';', 2, StringSplitOptions.TrimEntries);
                if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]))
                {
                    continue;
                }

                if (_knownIbanData.TryAdd(parts[0], int.Parse(parts[1])))
                {
                    Debug.WriteLine($"Added IBAN Data: {parts[0]} = {parts[1]}");
                }
            }
        }

        /// <summary>
        /// Loads the known ISO country codes from a text file into the array
        /// </summary>
        /// <returns></returns>
        internal static async Task LoadKnownIsoCountryCodesAsync()
        {
            // Load the ISO country codes from a text file into the array
            await using var stream = await FileSystem.OpenAppPackageFileAsync("ISOCountryCodes.csv");
            using var reader = new StreamReader(stream);
            int index = 0;
            string? line;
            
            while ((line = await reader.ReadLineAsync()) is not null && index < _knownIsoCountryCodes.GetLength(0))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                
                string[] parts = line.Split(';', 4, StringSplitOptions.TrimEntries);
                
                if (parts.Length != 4)
                {
                    continue;
                }
                
                for (int i = 0; i < 4; i++)
                {
                    _knownIsoCountryCodes[index, i] = parts[i];
                }
                
                index++;

                Debug.WriteLine($"Added ISO Country Code: {parts[0]} = {parts[1]}, {parts[2]}, {parts[3]}");
            }
        }
        
        /// <summary>
        /// Loads the known ISO currency codes from a text file into the array
        /// </summary>
        /// <returns></returns>
        internal static async Task LoadKnownIsoCurrencyCodesAsync()
        {
            // Load the ISO currency codes from a text file into the array
            await using var stream = await FileSystem.OpenAppPackageFileAsync("ISOCurrencyCodes.csv");
            using var reader = new StreamReader(stream);
            int index = 0;
            string? line;

            while ((line = await reader.ReadLineAsync()) is not null && index < _knownIsoCurrencyCodes.GetLength(0))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';', 5, StringSplitOptions.TrimEntries);

                if (parts.Length != 5)
                {
                    continue;
                }

                for (int i = 0; i < 5; i++)
                {
                    _knownIsoCurrencyCodes[index, i] = parts[i];
                }

                index++;
                Debug.WriteLine($"Added ISO Currency Code: {parts[0]} = {parts[1]}, {parts[2]}, {parts[3]}, {parts[4]}");
            }
        }
    }
}
