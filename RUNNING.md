# Quick Start Commands

## Running the Application

From the root directory (`D:\demo\backend.project`), use one of these commands:

### Option 1: Use the helper script (Recommended)
```cmd
.\run.cmd
```

### Option 2: Specify the project explicitly
```cmd
dotnet run --project ServerSentEventsSignalR.API/ServerSentEventsSignalR.API.csproj
```

### Option 3: Navigate to the API directory first
```cmd
cd ServerSentEventsSignalR.API
dotnet run
```

## Why `dotnet run` doesn't work from root

The project has been refactored to follow **Onion Architecture** with multiple projects:
- `ServerSentEventsSignalR.Domain` - Core entities
- `ServerSentEventsSignalR.Application` - Business logic & interfaces
- `ServerSentEventsSignalR.Infrastructure` - Data access & external services
- `ServerSentEventsSignalR.API` - Web API entry point

The `dotnet run` command requires a single project file in the directory, so you must specify which project to run (the API project).

## Building the Solution
```cmd
dotnet build ServerSentEventsSignalR.sln
```

## Accessing the Application
- API: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger
- SSE Endpoint: http://localhost:5000/api/productstream/sse
