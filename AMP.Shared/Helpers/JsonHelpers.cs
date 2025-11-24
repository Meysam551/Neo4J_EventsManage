
using System.Text.Json;

namespace AMP.Shared.Helpers;

public static class JsonHelpers
{
    public static string GetString(JsonElement element, string propertyName, string defaultValue = "Unknown")
    {
        return element.TryGetProperty(propertyName, out var prop)
            ? prop.GetString() ?? defaultValue
            : defaultValue;
    }
}