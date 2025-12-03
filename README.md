# Server-Sent Events & SignalR Demo

A .NET 8 Web API project demonstrating both Server-Sent Events (SSE) and SignalR real-time communication with a React-based client interface.

## Features

- **Server-Sent Events (SSE)**: Unidirectional server-to-client streaming
  - Standard SSE stream endpoint
  - Custom SSE stream with JSON data
  - Product snapshot SSE endpoint inspired by the native pattern described in [Pedro Constantino’s .NET 10 SSE guide](https://pedrocons.com/server-sent-events-in-net-10/)
- **SignalR**: Bidirectional real-time communication
  - Chat Hub for messaging
  - Notification Hub for broadcasting notifications
- **Client Demo**: Interactive HTML/React page demonstrating all transports
- **SQL Server Streaming**: Background service polls the SQL `Products` table every couple of seconds and pushes any inserts/updates/deletes over SignalR

## Prerequisites

- .NET 8 SDK or later
- A modern web browser

## Getting Started

1. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

3. **Open the demo page:**
   Navigate to `http://localhost:5000` (or the port shown in the console)

## API Endpoints

### Server-Sent Events

- `GET /api/ServerSentEvents/stream` - Standard SSE stream (sends events every 2 seconds)
- `GET /api/ServerSentEvents/stream/custom?interval=1000` - Custom SSE stream with configurable interval
- `GET /api/ProductStream/sse` - Streams rolling product snapshots over SSE (event type `productSnapshot`)
- `POST /api/ServerSentEvents/trigger` - Trigger a custom event

### SignalR Hubs

- `/chathub` - Chat hub for real-time messaging
  - Methods: `SendMessage`, `JoinGroup`, `LeaveGroup`
  - Events: `ReceiveMessage`, `UserConnected`, `UserDisconnected`
  
- `/notificationhub` - Notification hub for broadcasting
  - Methods: `SendNotification`, `BroadcastToAll`
  - Events: `ReceiveNotification`, `BroadcastMessage`

- `/producthub` - Real-time SQL Server product stream
  - Events: `ProductAdded`

### Products API

- `GET /api/Product` - Returns the latest products from the `VedicKart` database
- `POST /api/Product` - Inserts a new product row (and broadcasts via SignalR)

## Client Features

The demo page includes:

- **SSE Section:**
  - Connect to standard or custom SSE streams
  - View real-time event messages
  - Connection status indicator
  - Message counter

- **SignalR Section:**
  - Connect to Chat and Notification hubs
  - Send messages in real-time
  - Send notifications
  - View connection status
  - Message history

- **SQL Server Products Section:**
  - Initial load is automatic, then SignalR streams live updates detected by the background watcher
  - Dedicated “Start/Stop Updates” controls toggle the SignalR connection without refreshing the page
  - Separate SSE snapshot stream viewer lets you compare SignalR and SSE behavior side-by-side
  - Create new product rows from the browser
  - See running total of products received

## Project Structure

```
.
├── Controllers/
│   ├── ProductController.cs           # Products API + hub notifications
│   └── ServerSentEventsController.cs  # SSE endpoints
├── Data/
│   └── AppDbContext.cs                # EF Core DbContext mapping Products
├── Hubs/
│   ├── ChatHub.cs                     # SignalR chat hub
│   ├── NotificationHub.cs             # SignalR notification hub
│   └── ProductHub.cs                  # Broadcasts SQL Server changes
├── Models/
│   └── Product.cs                     # EF Core entity
├── wwwroot/
│   └── index.html                     # Client demo page
├── Program.cs                          # Application configuration
└── ServerSentEventsSignalR.csproj     # Project file
```

## Technologies Used

- **.NET 8** - Backend framework
- **ASP.NET Core SignalR** - Real-time communication
- **Server-Sent Events** - Unidirectional streaming
- **Entity Framework Core + SQL Server** - Data access for `Products`
- **React** (via CDN) - Client-side UI
- **SignalR JavaScript Client** - SignalR client library

## Notes

- CORS is configured to allow all origins for development purposes
- The application includes Swagger UI in development mode
- Static files are served from the `wwwroot` directory
- Update `ConnectionStrings:Default` in `appsettings.json` if your SQL Server settings differ
- The app ensures the database exists at startup (`EnsureCreated`); ensure the `Products` table schema matches `Models/Product.cs`
- A lightweight background service polls the `Products` table roughly every 2 seconds; adjust the interval in `ProductMonitorService` if you need faster/slower updates
- For SSE inspiration and format details see Pedro Constantino’s article on native SSE support in ASP.NET Core [.NET 10](https://pedrocons.com/server-sent-events-in-net-10/)

