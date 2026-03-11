namespace ConversorJson.App.Services;

public interface IJsonConverter
{
    void ConvertJsonToCsv(string inputPath, string outputPath);
}
