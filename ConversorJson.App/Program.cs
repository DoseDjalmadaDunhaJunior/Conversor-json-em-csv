using ConversorJson.App.Services;

if (args.Length == 0)
{
    Console.WriteLine("Uso: ConversorJson <caminho_arquivo_json> [caminho_arquivo_csv]");
    return;
}

string inputPath = args[0];
string outputPath = args.Length > 1 ? args[1] : Path.ChangeExtension(inputPath, ".csv");

var converter = new JsonToCsvConverter();

try
{
    Console.WriteLine($"Iniciando conversão de: {inputPath}");
    converter.ConvertJsonToCsv(inputPath, outputPath);
    Console.WriteLine($"Sucesso! Arquivo salvo em: {outputPath}");
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine($"Erro: {ex.Message}");
    Console.Error.WriteLine($"Caminho: {ex.FileName}");
}
catch (System.Text.Json.JsonException ex)
{
    Console.Error.WriteLine("Erro: O arquivo JSON fornecido é inválido.");
    Console.Error.WriteLine($"Detalhes: {ex.Message}");
}
catch (Exception ex)
{
    Console.Error.WriteLine("Ocorreu um erro inesperado durante a conversão:");
    Console.Error.WriteLine(ex.Message);
}
