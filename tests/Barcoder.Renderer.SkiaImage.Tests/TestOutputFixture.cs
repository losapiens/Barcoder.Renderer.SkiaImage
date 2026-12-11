using System;
using System.IO;

namespace Barcoder.Renderer.SkiaImage.Tests
{
    public class TestOutputFixture
    {
        public string OutputDirectory { get; }

        public TestOutputFixture()
        {
            DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && directory.GetFiles("*.sln*").Length == 0)
            {
                directory = directory.Parent;
            }

            string solutionDir = directory?.FullName
                ?? throw new DirectoryNotFoundException("Cartella della solution non trovata.");

            OutputDirectory = Path.Combine(solutionDir, "TestResults");

            // Crea la cartella una volta sola all'avvio
            Directory.CreateDirectory(OutputDirectory);
        }

        // Metodo di comodità per ottenere subito il percorso completo di un file
        public string GetFilePath(string fileName) => Path.Combine(OutputDirectory, fileName);
    }
}