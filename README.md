# CarRent

.NET Web API for a simple car rental domain.

## Prerequisites

- .NET SDK (see `CarRent.csproj` target framework)
- PostgreSQL

## Configuration

The app uses the `DefaultConnection` connection string:

- **File**: `appsettings.json`
- **Key**: `ConnectionStrings:DefaultConnection`

Example (current default):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=CarRent;Username=postgres;Password=postgres"
  }
}
```

## PostgreSQL via Docker Compose

If you don't have Postgres running locally, you can start one with Docker.

This repo already includes `docker-compose.yml`, which starts PostgreSQL and reads credentials from `.env`.

```yaml
services:
  postgres:
    image: postgres:18.2-alpine3.23
    env_file:
      - .env
    environment:
      POSTGRES_USER: ${POSTGRES_USER}
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
      POSTGRES_DB: ${POSTGRES_DB}
    ports:
      - 5432:5432
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

Example `.env` (align these with your app connection string):

```bash
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_DB=CarRent
```

Start/stop:

```bash
docker compose up -d
docker compose down
```

## Run

```bash
dotnet run
```

Health endpoint:

- `GET /health`

## Tests

```bash
dotnet test
```

## API requests (Bruno)

The repository includes a Bruno collection in `bruno/`:

- `Get health status` -> `GET http://localhost:5052/health`
- `Rent a car` -> `POST http://localhost:5052/rent`

Open the `bruno/` folder in Bruno and run the requests.
