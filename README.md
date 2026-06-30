# Distributed Transaction Demo

A demo application showcasing a distributed transaction flow across three services (Service A, Service B, and Service C) using RabbitMQ and gRPC.

## How to Run

### Option 1: Docker Compose (Recommended)

Ensure Docker is running, then execute:
```bash
docker compose up --build
```

This starts:
- **Service A** (REST API) — `http://localhost:8085`
- **Service B** (RabbitMQ Consumer)
- **Service C** (gRPC Server)
- **RabbitMQ** — `localhost:5672` (Management UI: `http://localhost:15672`, credentials: `guest` / `guest`)

---

### Option 2: Running Locally (without Docker for services)

1. Start RabbitMQ:
   ```bash
   docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
   ```
2. Start each service:
   - **Service C**: `dotnet run --project src/ServiceC/ServiceC.csproj`
   - **Service B**: `dotnet run --project src/ServiceB/ServiceB.csproj`
   - **Service A**: `dotnet run --project src/ServiceA/ServiceA.csproj`

---

## How to Execute Request

To trigger the distributed transaction, send a POST request to Service A:

```bash
curl -X POST http://localhost:8085/api/transaction
```

### Example Successful Response:
```json
{
  "transactionId": "5f26c117-91a3-41c3-ab59-ec5a7cfde28e",
  "step1_RabbitMQ_ServiceA": {
    "transactionId": "5f26c117-91a3-41c3-ab59-ec5a7cfde28e",
    "success": true,
    "serviceName": "ServiceA"
  },
  "step1_RabbitMQ_ServiceB": {
    "transactionId": "5f26c117-91a3-41c3-ab59-ec5a7cfde28e",
    "success": true,
    "serviceName": "ServiceB"
  },
  "step2_gRPC_ServiceC": {
    "success": true,
    "message": "Transaction processed successfully by Service C."
  },
  "finalStatus": "COMPLETED"
}
```
