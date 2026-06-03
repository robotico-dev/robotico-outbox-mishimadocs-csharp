using System.Text.Json;

namespace Robotico.Outbox.MishimaDocs;

internal static class MishimaDocsOutboxJsonOptions
{
    internal static readonly JsonSerializerOptions Instance = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
    };
}
