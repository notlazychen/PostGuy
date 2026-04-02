# PostGuy Implementation Plan

## Project Overview
- **Project Name**: PostGuy
- **Type**: Windows Desktop Application (WinForms)
- **Core Functionality**: HTTP请求发送工具，支持curl导入、大body处理、请求持久化
- **Target Users**: 后端开发者

## Technology Stack
- .NET 8 SDK
- WinForms (System.Windows.Forms)
- C# 12
- No external dependencies (minimal code)

## UI/UX Specification

### Layout Structure
- **Single Window Model**: Main window with split panels
- **Layout**:
  - Left Panel (250px): Collection tree view (folder-based)
  - Right Panel: Request editor and response viewer
  - Top: Toolbar (Send, Import curl, Clear)
  - Bottom: Status bar

### Visual Design
- **Theme**: Default Windows theme (system colors)
- **Colors**: Standard WinForms colors
- **Font**: Segoe UI, 9pt
- **Spacing**: Standard form padding (10px)

### Components
1. **Collection Panel (Left)**
   - TreeView for folders/requests
   - Context menu: New folder, New request, Delete, Rename
   - Double-click to load request

2. **Request Editor (Right-Top)**
   - URL input (TextBox)
   - Method dropdown (GET, POST, PUT, DELETE, PATCH)
   - Headers grid (DataGridView: Key-Value)
   - Body tab (TextBox for large content)
   - Save button (to collection)

3. **Response Viewer (Right-Bottom)**
   - Status code display
   - Response headers
   - Response body (TextBox, read-only)

4. **Toolbar**
   - Send button
   - Import curl button
   - Clear button

## Functionality Specification

### Core Features

#### 1. HTTP Request
- Support methods: GET, POST, PUT, DELETE, PATCH
- Custom headers support
- Request body support (plain text)
- Display response status, headers, body

#### 2. Curl Import
- Parse curl command string
- Extract: URL, method, headers, body
- Support large body (几十MB) - use string directly
- TextBox for curl paste input
- Button to parse and load

#### 3. File Drag-and-Drop
- Accept .json files containing request data
- Accept .txt files containing curl command
- Drop zone on main form

#### 4. Request Persistence
- Data directory: `./data` (relative to exe)
- Structure:
  ```
  data/
    CollectionName/
      request1.json
      request2.json
  ```
- JSON format for each request

#### 5. Collection Management
- Create/rename/delete folders (collections)
- Save requests to selected collection
- Load requests from tree view

### Data Format (request.json)
```json
{
  "name": "Request Name",
  "method": "POST",
  "url": "https://api.example.com/endpoint",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "Bearer xxx"
  },
  "body": "large body content here..."
}
```

### Edge Cases
- Invalid curl command: Show error message
- Network error: Display in status bar
- Large body (10MB+): No special handling needed, string handles it
- Missing data folder: Create automatically

## Implementation Tasks

### T1: Project Initialization
- [ ] Create .NET 8 WinForms project
- [ ] Set up project structure
- [ ] Verify empty shell builds

### T2: UI Layout
- [ ] Create main form with split container
- [ ] Add TreeView for collections (left)
- [ ] Add request editor panel (right-top)
- [ ] Add response viewer panel (right-bottom)
- [ ] Add toolbar buttons

### T3: HTTP Request Logic
- [ ] Implement HttpClient send logic
- [ ] Handle async request/response
- [ ] Display response in viewer

### T4: Curl Parser
- [ ] Parse curl command line arguments
- [ ] Extract URL, method, headers, body
- [ ] Populate request fields

### T5: File Import
- [ ] Implement drag-and-drop handlers
- [ ] Parse dropped JSON/curl files

### T6: Persistence
- [ ] Create data directory if not exists
- [ ] Implement save/load request JSON
- [ ] Implement collection folder management

### T7: Build and Test
- [ ] Build release executable
- [ ] Verify basic functionality

## Acceptance Criteria

1. ✅ Application launches without errors
2. ✅ Can send HTTP GET/POST requests
3. ✅ Can import curl command via paste
4. ✅ Can drag-drop JSON/curl files
5. ✅ Can save requests to collection folders
6. ✅ Can load requests from collections
7. ✅ Large body (10MB+) works without issues
8. ✅ Data persists in data/ folder as JSON