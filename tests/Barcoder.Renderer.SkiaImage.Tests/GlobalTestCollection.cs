using Xunit;

namespace Barcoder.Renderer.SkiaImage.Tests
{
    [CollectionDefinition("GlobalTestCollection")]
    public class GlobalTestCollection : ICollectionFixture<TestOutputFixture>
    {
        // Questa classe non contiene codice, serve solo a xUnit per la configurazione
    }
}
