using System.Text.Json;
using System.Text;

namespace ConversorJson.App.Services;

public class JsonToCsvConverter : IJsonConverter
{
    public void ConvertJsonToCsv(string inputPath, string outputPath)
    {
        if (!File.Exists(inputPath))
            throw new FileNotFoundException("O arquivo de entrada não foi encontrado.", inputPath);

        string jsonString = File.ReadAllText(inputPath);
        
        using var document = JsonDocument.Parse(jsonString);

        if (document.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("O JSON de entrada deve ser um array de objetos.");

        var csvData = ProcessJsonArray(document.RootElement);
        
        WriteCsvFile(csvData, outputPath);
    }

    private IEnumerable<IDictionary<string, string>> ProcessJsonArray(JsonElement root)
    {
        var records = new List<IDictionary<string, string>>();

        foreach (var element in root.EnumerateArray())
        {
            var record = new Dictionary<string, string>();
            FlattenElement(element, record);
            records.Add(record);
        }

        return records;
    }

    private void FlattenElement(JsonElement element, IDictionary<string, string> record, string prefix = "")
    {
        foreach (var property in element.EnumerateObject())
        {
            string key = string.IsNullOrEmpty(prefix) ? property.Name : $"{prefix}_{property.Name}";

            switch (property.Value.ValueKind)
            {
                case JsonValueKind.Object:
                    FlattenElement(property.Value, record, key);
                    break;
                case JsonValueKind.Array:
                    record[key] = property.Value.GetRawText();
                    break;
                case JsonValueKind.String:
                    record[key] = property.Value.GetString() ?? string.Empty;
                    break;
                case JsonValueKind.Number:
                    record[key] = property.Value.GetRawText();
                    break;
                case JsonValueKind.True:
                case JsonValueKind.False:
                    record[key] = property.Value.GetBoolean().ToString().ToLower();
                    break;
                case JsonValueKind.Null:
                    record[key] = string.Empty;
                    break;
                default:
                    record[key] = property.Value.GetRawText();
                    break;
            }
        }
    }

    private void WriteCsvFile(IEnumerable<IDictionary<string, string>> data, string outputPath)
    {
        if (!data.Any()) return;

        // Collect all unique keys as headers
        var headers = data.SelectMany(d => d.Keys).Distinct().ToList();

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", headers.Select(EscapeCsvField)));

        foreach (var record in data)
        {
            var row = headers.Select(header => record.ContainsKey(header) ? record[header] : string.Empty);
            sb.AppendLine(string.Join(",", row.Select(EscapeCsvField)));
        }

        File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
    }

    private string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field)) return "";
        
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }
        
        return field;
    }
}
