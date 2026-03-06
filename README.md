# Kibo Agent — Customer Service AI Assistant

An agentic AI-powered customer service tool that enables CSRs to retrieve order information and perform actions through natural language conversations.

![Stack: React 18 + TypeScript | .NET 8 | PostgreSQL | OpenAI GPT-4o](https://img.shields.io/badge/stack-React%20%7C%20.NET%208%20%7C%20PostgreSQL%20%7C%20GPT--4o-6366f1)

## Features

- **Natural Language Order Lookup** — CSRs type "pull up order #101" and get a rich, structured `<OrderCard />` rendered inline in the chat
- **Order Cancellation with Confirmation** — Agent asks "Are you sure?" before executing cancellations, ensuring no accidental actions
- **Business Rule Enforcement** — Only `Pending` orders can be cancelled; shipped/cancelled orders are rejected with clear explanations
- **Rich UI Components** — Orders render as structured cards with status badges, item lists, and totals — not just plain text
- **LLM Observability** — Request/response logging with token usage tracking for every OpenAI call

## Architecture

```
┌──────────────┐     HTTP/JSON     ┌──────────────────┐     Function     ┌──────────┐
│   React UI   │ ◄──────────────► │  .NET 8 Web API  │ ◄──Calling────► │  OpenAI  │
│  (TypeScript) │                  │                  │                  │  GPT-4o  │
└──────────────┘                  │  AgentService    │                  └──────────┘
                                  │  OrderService    │
                                  │  ConversationMgr │
                                  └────────┬─────────┘
                                           │ EF Core
                                  ┌────────▼─────────┐
                                  │   PostgreSQL 16   │
                                  └──────────────────┘
```

**Agent Flow:**
1. User sends natural language message → `POST /api/chat`
2. `AgentService` builds conversation context and calls OpenAI with tool definitions
3. OpenAI decides if a tool call is needed (`GetOrder` / `CancelOrder`)
4. If yes: tool executes → result fed back to OpenAI for natural language response
5. Response returned with `type` field (`text` | `order` | `confirmation`)
6. Frontend renders the appropriate component based on response type

## Quick Start

### Prerequisites
- Docker & Docker Compose
- An OpenAI API key

### Run with Docker Compose (One Step)

```bash
# Clone the repository
git clone https://github.com/vinay9977/kibo-agent.git && cd kibo-agent

# Start everything (provide your OpenAI API key)
LLM_API_KEY=sk-your-key-here docker-compose up --build
```

**Windows PowerShell:**
```powershell
$env:LLM_API_KEY="sk-your-key-here"
docker-compose up --build
```

**Alternative:** Copy `.env.example` to `.env`, add your key, then run `docker-compose up --build`.

The app will be available at:
- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:5179
- **Swagger**: http://localhost:5179/swagger

### Run Tests

**Backend (via Docker):**
```bash
docker run --rm -v $(pwd)/backend:/src -w /src mcr.microsoft.com/dotnet/sdk:8.0 dotnet test --verbosity normal
```

**Backend (local, requires .NET 8 SDK):**
```bash
cd backend
dotnet test --verbosity normal
```

**Frontend (via Docker):**
```bash
docker run --rm -v $(pwd)/frontend:/app -w /app node:20-alpine sh -c "npm install && npm test"
```

**Frontend (local, requires Node.js 20+):**
```bash
cd frontend
npm install
npm test
```

**Test Results:** 34 total tests (21 backend + 13 frontend), all passing.

## Seed Data

| Order ID | Customer       | Status    | Total    | Items                                     |
|----------|---------------|-----------|----------|-------------------------------------------|
| ORD-101  | Alice Johnson | Pending   | $124.99  | Wireless Mouse, USB-C Hub, Laptop Stand   |
| ORD-102  | Bob Smith     | Shipped   | $249.50  | Mechanical Keyboard, Monitor Arm          |
| ORD-103  | Carol Davis   | Cancelled | $89.00   | Webcam HD Pro                             |
| ORD-104  | Dan Wilson    | Pending   | $432.75  | Standing Desk, Desk Mat, Cable Organizer  |
| ORD-105  | Eva Martinez  | Shipped   | $67.20   | Mouse Pad XL, Screen Cleaner Kit          |

## Test Scenarios

**Story 1 — Rich Lookup:**
> "Can you pull up order #101?"
> → Agent calls `GetOrder`, returns `<OrderCard />` with Pending badge

**Story 2 — Successful Cancel:**
> "Customer wants to cancel order #101"
> → Agent asks "Are you sure?" → User confirms → DB updated to Cancelled

**Story 3 — Blocked Cancel (Shipped):**
> "Cancel order #102"
> → Agent explains order has been shipped and cannot be cancelled

**Story 4 — Aborted Cancel:**
> "Cancel order #104" → Agent asks confirmation → User says "No" → Cancellation aborted

## Project Structure

```
kibo-agent/
├── docker-compose.yml
├── README.md
├── developer-log.md
├── backend/
│   ├── Dockerfile
│   ├── KiboAgent.sln
│   ├── KiboAgent.Api/
│   │   ├── Controllers/        # ChatController, OrdersController
│   │   ├── Services/           # AgentService (LLM), OrderService, ConversationManager
│   │   ├── Models/             # Order, ChatDtos
│   │   ├── Data/               # EF Core DbContext + seed data
│   │   ├── Tools/              # OpenAI function definitions
│   │   └── Middleware/         # Request logging
│   └── KiboAgent.Tests/        # xUnit tests with Moq + FluentAssertions
├── frontend/
│   ├── Dockerfile
│   ├── src/
│   │   ├── components/
│   │   │   ├── Chat/           # ChatWindow, ChatMessage
│   │   │   └── OrderCard/      # Rich order display component
│   │   ├── services/           # API client
│   │   ├── types/              # TypeScript interfaces
│   │   └── __tests__/          # Vitest + React Testing Library
│   └── vite.config.ts
```

## Design Decisions

1. **Server-side tool orchestration**: The LLM tool-calling loop runs entirely on the backend. The frontend only knows about message types — it doesn't know about OpenAI, tools, or function calling. This keeps the architecture clean and the API key secure.

2. **Confirmation via conversation state**: Instead of a UI modal, cancellation confirmation flows through the natural conversation. The `ConversationManager` tracks `PendingCancelOrderId` and interprets the next user message as a yes/no response. This feels more natural for CSRs on the phone.

3. **Order ID normalization**: CSRs might type "101", "#101", or "ORD-101". The `OrderService` normalizes all formats, so the LLM doesn't need to worry about formatting.

4. **Response type discrimination**: The backend returns a `type` field (`text` | `order` | `confirmation`) that the frontend uses to decide how to render each message. This is the mechanism that enables rich inline components.