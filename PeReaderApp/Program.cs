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

        foreach (var app in GetApps())
        {
            var binFile = Path.Combine(solutionDir, $"{app.Name}/bin/Release/{app.Tfm}/iossimulator-arm64/{app.Name}.dll");
            var objDir = Path.Combine(solutionDir, $"{app.Name}/obj/Release/{app.Tfm}/iossimulator-arm64");
            var objBase = Path.Combine(solutionDir, $"{objDir}/{app.Name}.dll");
            var objStripped = Path.Combine(solutionDir, $"{objDir}/stripped/{app.Name}.dll");

            var prefix = $"{app.Tfm}_";
            DescribeAssembly(prefix + nameof(binFile), binFile);
            // DescribeAssembly(prefix + nameof(objBase), objBase);
            DescribeAssembly(prefix + nameof(objStripped), objStripped);
        }

        AppInfo[] GetApps() => [
            new AppInfo("MauiTestApp", "net9.0-ios"), 
            new AppInfo("Maui8TestApp", "net8.0-ios")
        ];
    }

    private record AppInfo(string Name, string Tfm);

    private static void DescribeAssembly(string label, string assemblyPath)
    {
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
            
            foreach (var entry in debugDirectory.Where(entry => entry.Type == DebugDirectoryEntryType.CodeView))
            {
                var codeView = peReader.ReadCodeViewDebugDirectoryData(entry);
                Console.WriteLine($"{label}-IsPortableCodeView: {entry.IsPortableCodeView}");
                Console.WriteLine($"{label}-Guid:  {codeView.Guid}");
                Console.WriteLine($"{label}-Stamp: {entry.Stamp:x8}");
                Console.WriteLine($"{label}-Age:   {codeView.Age}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading PE file: {ex.Message}");
        }
    }
}
