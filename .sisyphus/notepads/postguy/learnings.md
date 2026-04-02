# PostGuy Learnings

## Project Context
- .NET 8 WinForms desktop app for sending HTTP requests
- Target: backend developers who need to debug APIs
- Key differentiator: support large body (10MB+) curl import
- No external dependencies, keep code minimal
- Data persisted as JSON in ./data/ folder

## Architecture Notes
- HttpClient must be singleton to avoid socket exhaustion
- TextBox for large body content (RichTextBox alternative if TextBox has issues)
- Curl parser needs to handle: -H, -b, -d, --data-raw, -X, $'...' ANSI-C quoting
