using ConversorJson.App.Services;
using System.Text.Json;
using Xunit;

namespace ConversorJson.Tests;

public class JsonToCsvConverterTests
{
    private readonly JsonToCsvConverter _converter;
    private readonly string _tempInputPath;
    private readonly string _tempOutputPath;

    public JsonToCsvConverterTests()
    {
        _converter = new JsonToCsvConverter();
        _tempInputPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");
        _tempOutputPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.csv");
    }

    [Fact]
    public void ConvertJsonToCsv_SimpleArray_CreatesCorrectCsv()
    {
        // Arrange
        var json = "[{\"id\": 1, \"nome\": \"A\"}, {\"id\": 2, \"nome\": \"B\"}]";
        File.WriteAllText(_tempInputPath, json);

        // Act
        _converter.ConvertJsonToCsv(_tempInputPath, _tempOutputPath);

        // Assert
        Assert.True(File.Exists(_tempOutputPath));
        var csvLines = File.ReadAllLines(_tempOutputPath);
        Assert.Equal(3, csvLines.Length);
        Assert.Equal("id,nome", csvLines[0]);
        Assert.Equal("1,A", csvLines[1]);
        Assert.Equal("2,B", csvLines[2]);

        Cleanup();
    }

    [Fact]
    public void ConvertJsonToCsv_NestedObject_FlattensCorrectly()
    {
        // Arrange
        var json = "[{\"id\": 1, \"info\": {\"idade\": 30, \"cidade\": \"SP\"}}]";
        File.WriteAllText(_tempInputPath, json);

        // Act
        _converter.ConvertJsonToCsv(_tempInputPath, _tempOutputPath);

        // Assert
        var csvLines = File.ReadAllLines(_tempOutputPath);
        Assert.Equal("id,info_idade,info_cidade", csvLines[0]);
        Assert.Equal("1,30,SP", csvLines[1]);

        Cleanup();
    }

    [Fact]
    public void ConvertJsonToCsv_InvalidJson_ThrowsJsonException()
    {
        // Arrange
        var json = "[{\"id\": 1, \"nome\": \"A\""; // Missing closing bracket
        File.WriteAllText(_tempInputPath, json);

        // Act & Assert
        Assert.ThrowsAny<JsonException>(() => _converter.ConvertJsonToCsv(_tempInputPath, _tempOutputPath));

        Cleanup();
    }

    [Fact]
    public void ConvertJsonToCsv_FileNotFound_ThrowsFileNotFoundException()
    {
        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => _converter.ConvertJsonToCsv("non_existent.json", _tempOutputPath));
    }

    private void Cleanup()
    {
        if (File.Exists(_tempInputPath)) File.Delete(_tempInputPath);
        if (File.Exists(_tempOutputPath)) File.Delete(_tempOutputPath);
    }
}
