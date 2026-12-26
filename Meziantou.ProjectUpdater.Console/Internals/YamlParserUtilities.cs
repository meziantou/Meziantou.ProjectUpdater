using Meziantou.Framework.Yaml.Nodes;

namespace Meziantou.ProjectUpdater.Console.Internals;

internal static class YamlParserUtilities
{
    public static YamlStream? LoadYamlDocument(string text)
    {
        using var textReader = new StringReader(text);
        return LoadYamlDocument(textReader);
    }

    public static YamlStream? LoadYamlDocument(Stream stream)
    {
        using var textReader = new StreamReader(stream, leaveOpen: true);
        return LoadYamlDocument(textReader);
    }

    public static YamlStream? LoadYamlDocument(TextReader textReader)
    {
        try
        {
            return YamlStream.Load(textReader);
        }
        catch
        {
            return null;
        }
    }

    public static YamlNode? GetPropertyValue(YamlNode? node, string propertyName, StringComparison stringComparison)
    {
        return GetProperty(node, propertyName, stringComparison)?.Value;
    }
    
    public static KeyValuePair<YamlNode, YamlNode?>? GetProperty(YamlNode? node, string propertyName, StringComparison stringComparison)
    {
        if (node is YamlMapping mapping)
        {
            foreach (var child in mapping)
            {
                if (child.Key is YamlValue scalar && string.Equals(scalar.Value, propertyName, stringComparison))
                    return child;
            }
        }

        return null;
    }

    public static string? GetScalarValue(YamlNode? node)
    {
        if (node is YamlValue scalar)
            return scalar.Value;

        return null;
    }
}