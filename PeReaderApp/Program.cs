using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace PeReaderApp;

class Program
{
    static void Main(string[] args)
    {
        // Path to the compiled MAUI app DLL
        var baseDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
        var solutionDir = Path.GetFullPath(Path.Combine(baseDir!, "../../../../"));
        var binFile = Path.Combine(solutionDir, "MauiTestApp/bin/Release/net9.0-ios/iossimulator-arm64/MauiTestApp.dll");
        var objBase = Path.Combine(solutionDir, "MauiTestApp/obj/Release/net9.0-ios/iossimulator-arm64/MauiTestApp.dll");
        var objStripped = Path.Combine(solutionDir, "MauiTestApp/obj/Release/net9.0-ios/iossimulator-arm64/stripped/MauiTestApp.dll");
        
        DescribeAssembly(nameof(binFile), binFile);
        DescribeAssembly(nameof(objBase), objBase);
        DescribeAssembly(nameof(objStripped), objStripped);
    }

    private static void DescribeAssembly(string label, string assemblyPath)
    {
        Console.WriteLine(label);
        Console.WriteLine("=============================");
        
        if (!File.Exists(assemblyPath))
        {
            Console.WriteLine($"Error: Could not find the MAUI app at {assemblyPath}");
            return;
        }

        try
        {
            using var stream = File.OpenRead(assemblyPath);
            using var peReader = new PEReader(stream);
            
            if (!peReader.HasMetadata)
            {
                Console.WriteLine("Error: The file does not contain metadata");
                return;
            }

            var debugDirectory = peReader.ReadDebugDirectory();
            
            Console.WriteLine($"Found {debugDirectory.Length} debug directory entries:");
            Console.WriteLine();

            foreach (var entry in debugDirectory.Where(entry => entry.Type == DebugDirectoryEntryType.CodeView))
            {
                var codeView = peReader.ReadCodeViewDebugDirectoryData(entry);
                Console.WriteLine($"Type: {entry.Type}");
                Console.WriteLine($"    IsPortableCodeView: {entry.IsPortableCodeView}");
                Console.WriteLine($"    Guid:  {codeView.Guid}");
                Console.WriteLine($"    Stamp: {entry.Stamp:x8}");
                Console.WriteLine($"    Age:   {codeView.Age}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading PE file: {ex.Message}");
        }
        Console.WriteLine();
    }
}
