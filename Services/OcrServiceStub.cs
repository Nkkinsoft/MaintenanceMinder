namespace MaintenanceMinder.Services;

public class OcrServiceStub : IOcrService
{
    public Task<string> ExtractTextFromImageAsync(string imagePath)
    {
        // Stub implementation - return empty string or placeholder
        return Task.FromResult("OCR not yet implemented");
    }
}
