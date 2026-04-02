# PostGuy Implementation Plan

## TODOs

### T1: Project Initialization
- [x] Create .NET 8 WinForms project with `dotnet new winforms -n PostGuy`
- [x] Set up project structure (Models, Services, Forms folders)
- [x] Verify empty shell builds with `dotnet build`

### T2: UI Layout
- [x] Create MainForm with SplitContainer (left 250px / right fill)
- [x] Add TreeView for collections panel (left side)
- [x] Add request editor panel (right-top): URL TextBox, Method ComboBox, Headers DataGridView, Body TextBox, Save button
- [x] Add response viewer panel (right-bottom): status label, headers TextBox, body TextBox (read-only)
- [x] Add toolbar with Send, Import Curl, Clear buttons
- [x] Add status bar at bottom

### T3: HTTP Request Logic
- [x] Implement HttpClient singleton service with async SendAsync
- [x] Handle response: status code, headers, body display
- [x] Wire Send button to execute request and populate response viewer
- [x] Handle network errors gracefully (display in status bar)

### T4: Curl Parser
- [x] Parse curl command: extract URL, method (-X), headers (-H), body (-d / --data-raw)
- [x] Handle cookie flag (-b) by converting to Cookie header
- [x] Handle ANSI-C quoting ($'...' syntax) in body values
- [x] Add Import Curl dialog: TextBox for paste + Parse button
- [x] Populate request editor fields from parsed result

### T5: File Import (Drag-and-Drop)
- [x] Enable AllowDrop on MainForm
- [x] Handle DragEnter and DragDrop events
- [x] Parse .txt files as curl commands, .json files as request data
- [x] Populate request editor from imported file

### T6: Persistence
- [x] Create data directory (./data) if not exists on startup
- [x] Implement save request to JSON file in collection folder
- [x] Implement load collection tree from data/ folder structure
- [x] Implement collection CRUD: create, rename, delete folders via TreeView context menu
- [x] Implement double-click TreeView node to load saved request

### T7: Build and Test
- [ ] Build release executable (`dotnet publish`)
- [ ] Verify basic functionality: launch app, send request, import curl, save/load

## Final Verification Wave
- [ ] F1: Oracle reviews architecture and code quality
- [ ] F2: Momus reviews plan completeness and adherence
- [ ] F3: Build passes without errors
- [ ] F4: Manual smoke test via Playwright/dev-browser (app launches, core flow works)
