using System.Text;

namespace PostGuy.WinForms.Services;

public class CurlResult
{
    public string Url { get; set; } = "";
    public string Method { get; set; } = "GET";
    public Dictionary<string, string> Headers { get; set; } = new();
    public string Body { get; set; } = "";
}

public static class CurlParser
{
    public static CurlResult Parse(string curlCommand)
    {
        // Handle backslash line continuations
        curlCommand = curlCommand.Replace("\\\r\n", " ").Replace("\\\n", " ");

        var tokens = Tokenize(curlCommand);
        var result = new CurlResult();
        var nextType = NextTokenType.None;
        var hasData = false;

        for (var i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i];

            // Skip 'curl' command itself
            if (i == 0 && token.Equals("curl", StringComparison.OrdinalIgnoreCase))
                continue;

            switch (nextType)
            {
                case NextTokenType.Method:
                    result.Method = token.ToUpperInvariant();
                    nextType = NextTokenType.None;
                    continue;
                case NextTokenType.Header:
                    ParseHeader(token, result.Headers);
                    nextType = NextTokenType.None;
                    continue;
                case NextTokenType.Data:
                    result.Body = token;
                    hasData = true;
                    nextType = NextTokenType.None;
                    continue;
                case NextTokenType.Cookie:
                    result.Headers["Cookie"] = token;
                    nextType = NextTokenType.None;
                    continue;
            }

            switch (token)
            {
                case "-X":
                case "--request":
                    nextType = NextTokenType.Method;
                    continue;
                case "-H":
                case "--header":
                    nextType = NextTokenType.Header;
                    continue;
                case "-d":
                case "--data":
                case "--data-raw":
                case "--data-binary":
                    nextType = NextTokenType.Data;
                    continue;
                case "-b":
                case "--cookie":
                    nextType = NextTokenType.Cookie;
                    continue;
            }

            // URL: first non-flag argument that isn't consumed by a flag
            if (string.IsNullOrEmpty(result.Url) && !token.StartsWith("-"))
                result.Url = token;
        }

        if (hasData && result.Method == "GET")
            result.Method = "POST";

        return result;
    }

    private static void ParseHeader(string header, Dictionary<string, string> headers)
    {
        var idx = header.IndexOf(':');
        if (idx < 0) return;
        var key = header[..idx].Trim();
        var value = header[(idx + 1)..].Trim();
        headers[key] = value;
    }

    private static List<string> Tokenize(string input)
    {
        var tokens = new List<string>();
        var i = 0;

        while (i < input.Length)
        {
            // Skip whitespace
            while (i < input.Length && char.IsWhiteSpace(input[i])) i++;
            if (i >= input.Length) break;

            // ANSI-C quoting: $'...'
            if (input[i] == '$' && i + 1 < input.Length && input[i + 1] == '\'')
            {
                i += 2; // skip $'
                var sb = new StringBuilder();
                while (i < input.Length && input[i] != '\'')
                {
                    if (input[i] == '\\' && i + 1 < input.Length)
                    {
                        i++;
                        switch (input[i])
                        {
                            case 'n': sb.Append('\n'); break;
                            case 't': sb.Append('\t'); break;
                            case 'r': sb.Append('\r'); break;
                            case '\\': sb.Append('\\'); break;
                            case '\'': sb.Append('\''); break;
                            case '"': sb.Append('"'); break;
                            case 'a': sb.Append('\a'); break;
                            case 'b': sb.Append('\b'); break;
                            case 'f': sb.Append('\f'); break;
                            case 'v': sb.Append('\v'); break;
                            case '0': sb.Append('\0'); break;
                            default: sb.Append('\\'); sb.Append(input[i]); break;
                        }
                    }
                    else
                    {
                        sb.Append(input[i]);
                    }
                    i++;
                }
                if (i < input.Length) i++; // skip closing '
                tokens.Add(sb.ToString());
            }
            else if (input[i] == '\'')
            {
                // Single-quoted string: no escape processing
                i++; // skip opening '
                var start = i;
                while (i < input.Length && input[i] != '\'') i++;
                tokens.Add(input[start..i]);
                if (i < input.Length) i++; // skip closing '
            }
            else if (input[i] == '"')
            {
                // Double-quoted string
                i++; // skip opening "
                var sb = new StringBuilder();
                while (i < input.Length && input[i] != '"')
                {
                    if (input[i] == '\\' && i + 1 < input.Length)
                    {
                        i++;
                        switch (input[i])
                        {
                            case '"':
                            case '\\':
                            case '$':
                            case '`':
                                sb.Append(input[i]);
                                break;
                            default:
                                sb.Append('\\');
                                sb.Append(input[i]);
                                break;
                        }
                    }
                    else
                    {
                        sb.Append(input[i]);
                    }
                    i++;
                }
                if (i < input.Length) i++; // skip closing "
                tokens.Add(sb.ToString());
            }
            else
            {
                // Unquoted word
                var start = i;
                while (i < input.Length && !char.IsWhiteSpace(input[i])) i++;
                tokens.Add(input[start..i]);
            }
        }

        return tokens;
    }

    private enum NextTokenType { None, Method, Header, Data, Cookie }
}
