using System.Text.RegularExpressions;

namespace McpManager.Core.Mcp;

/// <summary>
/// Builds the tool names that are exposed to MCP clients. A server can define a tool prefix
/// that is prepended to each of its tool names, so tools from different servers don't collide.
/// The prefix is applied literally, so include any separator you want (e.g. "ha_").
/// </summary>
public static class McpToolNaming
{
    public const int MaxPrefixLength = 64;

    public static string GetExposedName(string prefix, string toolName) =>
        string.IsNullOrEmpty(prefix) ? toolName : prefix + toolName;

    public static string NormalizePrefix(string prefix) =>
        string.IsNullOrWhiteSpace(prefix) ? null : prefix.Trim();

    // \A...\z anchors the whole string (plain $ would also match before a trailing newline).
    public static bool IsValidPrefix(string prefix) =>
        string.IsNullOrEmpty(prefix)
        || (prefix.Length <= MaxPrefixLength && Regex.IsMatch(prefix, @"\A[A-Za-z0-9_-]+\z"));
}
