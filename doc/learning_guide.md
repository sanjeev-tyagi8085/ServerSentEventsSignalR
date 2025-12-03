# 📘 Deep Dive: Project Architecture & Inner Workings

This guide details exactly how the project works, following the flow of data, services, and methods.

---

## 1. 🌊 Flow of Data

### Scenario: A Product is Updated

1.  **Source:** The data changes in the **SQL Server Database** (e.g., via an API call or external tool).

2.  **Detection:** The `ProductMonitorService` (Background Worker) queries the DB and detects the change.

3.  **Internal Bus:** The service sends a message to the `ProductBroadcaster` (Channel).

4.  **Distribution:**
    *   **Path A (SSE):** The `ProductStreamController` receives the message from the Broadcaster and writes it to the HTTP Response Stream.
    *   **Path B (SignalR):** The `ProductMonitorService` also calls the `ProductHub` to send a WebSocket message.
    
5.  **Destination:** The **React Frontend** receives the event and updates the UI state.

---

## 2. 🔄 Flow of Services & Methods

Here is the chain of command when the application runs:

1.  **Startup (`Program.cs`):**
    *   Builds the app.
    *   Registers `ProductBroadcaster` (Singleton).
    *   Starts `ProductMonitorService` (Hosted Service).
    *   Maps routes (`/api/...`, `/hubs/...`).

2.  **Background Loop (`ProductMonitorService`):**
    *   `ExecuteAsync()` starts.
    *   Calls `CheckForChangesAsync()` every 2 seconds.
    *   If change found -> Calls `BroadcastAsync()`.
    *   `BroadcastAsync()` calls `_broadcaster.PublishAsync()`.

3.  **Client Connection (`ProductStreamController`):**
    *   Client requests `GET /api/ProductStream/sse`.
    *   `StreamProducts()` method starts.
    *   Enters a loop: `await foreach(var change in _broadcaster.SubscribeAsync())`.
    *   Waits here until the Background Loop publishes a message.

---

## 3. ⚙️ Method Working (Key Functions)

### `ProductMonitorService.CheckForChangesAsync()`
*   **How it works:** It fetches *all* products from the DB and compares them one-by-one with a cached dictionary (`_snapshot`) kept in memory.
*   **Logic:**
    *   If ID is new -> **Insert**.
    *   If ID exists but data differs -> **Update**.
    *   If ID was in cache but not in DB -> **Delete**.

### `ProductBroadcaster.PublishAsync()`
*   **How it works:** It writes a `ProductChange` object into a `System.Threading.Channels.Channel`.
*   **Why:** This is a thread-safe way to pass data from a background thread to the API thread without locking or race conditions.

### `ProductStreamController.StreamProducts()`
*   **How it works:** It keeps the HTTP connection **open** indefinitely.
*   **Critical Step:** It sets `Content-Type: text/event-stream`. This tells the browser "Don't close this; I'll send more data later."

---

## 4. 📦 Packages We Need

| Package | Version | Purpose |
| :--- | :--- | :--- |
| `Microsoft.AspNetCore.SignalR` | (Built-in) | Handles WebSocket connections for Chat/Notifications. |
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.0 | The driver to talk to the SQL Server database. |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.0 | Allows running commands like `dotnet ef migrations add`. |
| `Swashbuckle.AspNetCore` | 7.0.0 | Generates the Swagger UI (API documentation page). |

---

## 5. 🧑‍💻 Who Does What? (Function Responsibilities)

| Component | Function/Method | Responsibility | How? |
| :--- | :--- | :--- | :--- |
| **Frontend** | `connectSignalR()` | Connects to Chat. | Uses `signalR.HubConnectionBuilder`. |
| **Frontend** | `startProductSse()` | Listens for updates. | Uses browser's `EventSource` API. |
| **Backend** | `ProductController.AddProduct` | Saves to DB. | Uses `_context.Products.Add()`. |
| **Backend** | `ProductMonitorService` | Watches DB. | Runs a `while` loop with `Task.Delay`. |
| **Backend** | `ProductBroadcaster` | Moves messages. | Uses `Channel.CreateUnbounded`. |
| **Backend** | `ChatHub.SendMessage` | Relays chat. | Uses `Clients.All.SendAsync`. |

---

## 6. 💾 Where is Data Stored?

### 🗄️ Persistent Data (Saved Forever)
*   **Products:** Stored in **SQL Server**.
    *   If you restart the server, products **remain**.
    *   Managed by `AppDbContext`.

### 💭 Ephemeral Data (Lost on Restart)
*   **Chat Messages:** Stored **in-memory** (in the React state on the client). The server just relays them; it does not save them to the DB.
*   **Notifications:** Same as chat; transient and not saved.
*   **Connection Status:** Live state, recalculated on connection.

---

## 7. 🌐 Overall Project & Technology

### Technology Stack
*   **Framework:** .NET 10 (Latest high-performance framework).
*   **Language:** C# 12+.
*   **Frontend:** React 18 (via CDN for simplicity in this demo).
*   **Transport:**
    *   **SignalR:** Uses WebSockets (binary, bidirectional). Best for Chat.
    *   **SSE:** Uses HTTP (text, unidirectional). Best for Feeds/Tickers.

### Summary
This project is a **Hybrid Real-Time System**. It doesn't rely on just one method.
1.  It uses **REST** for standard actions (Create Product).
2.  It uses **Polling + Broadcasting** to turn a standard SQL Database into a real-time data source.
3.  It uses **SSE** to efficiently stream these changes to thousands of clients.
4.  It uses **SignalR** for interactive features like Chat where the client needs to talk back.

This architecture is scalable and decouples the "Reading" (SSE) from the "Writing" (REST) and the "Monitoring" (Background Service).
