# LocalReviewClaw

LocalReviewClaw is a production-style .NET 9 product review intelligence API. It searches recent X/Twitter posts, stores review data in PostgreSQL, analyzes sentiment with Ollama and Qwen, and exposes an OpenClaw-compatible tool endpoint.

## Architecture

- `src/LocalReviewClaw.Domain`: product, social post, search job, sentiment result, and report entities.
- `src/LocalReviewClaw.Application`: DTOs, interfaces, validation, and orchestration services.
- `src/LocalReviewClaw.Infrastructure`: EF Core persistence, PostgreSQL repositories, X/Twitter client, Ollama client, and scheduled monitoring worker.
- `src/LocalReviewClaw.Api`: controllers, Swagger, dependency injection, and error handling.
- `openclaw/skills/product-review/SKILL.md`: OpenClaw skill documentation.

## Prerequisites

- Docker Desktop
- .NET 9 SDK
- X/Twitter API bearer token with recent search access

## Setup

```bash
cd LocalReviewClaw
set X_BEARER_TOKEN=your_x_bearer_token
docker compose up -d
docker exec -it localreviewclaw-ollama-1 ollama pull qwen2.5:7b
dotnet ef database update --project src/LocalReviewClaw.Infrastructure --startup-project src/LocalReviewClaw.Api
```

Swagger runs at:

```text
http://localhost:8080/swagger
```

## Configuration

Environment variables:

```text
POSTGRES_CONNECTION=Host=postgres;Port=5432;Database=reviewsdb;Username=postgres;Password=postgres
OLLAMA_BASE_URL=http://ollama:11434
OLLAMA_MODEL=qwen2.5:7b
X_BEARER_TOKEN=your_x_bearer_token
```

The X/Twitter recent search query includes English and Arabic review keywords:

```text
"{productName}" review OR rating OR complaint OR تجربة OR تقييم OR مشكلة OR رأي
```

## API Endpoints

```http
POST /api/products
GET /api/products
POST /api/reviews/search
POST /api/reviews/analyze
GET /api/reviews/report?productName=
GET /api/reviews/report/export-md?productName=
POST /api/openclaw/search-product-reviews
```

## Sample curl Commands

Create a product:

```bash
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\"}"
```

Search recent X/Twitter reviews:

```bash
curl -X POST http://localhost:8080/api/reviews/search \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\",\"maxResults\":50,\"enableMonitoring\":true}"
```

Analyze stored or newly searched posts:

```bash
curl -X POST http://localhost:8080/api/reviews/analyze \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\",\"maxResults\":50}"
```

Get latest report:

```bash
curl "http://localhost:8080/api/reviews/report?productName=ABC%20Coffee"
```

Export latest report as Markdown:

```bash
curl -L "http://localhost:8080/api/reviews/report/export-md?productName=ABC%20Coffee" -o ABC-Coffee-review-report.md
```

OpenClaw tool endpoint:

```bash
curl -X POST http://localhost:8080/api/openclaw/search-product-reviews \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\",\"maxResults\":50}"
```

## Sample Response

```json
{
  "productName": "ABC Coffee",
  "country": "Egypt",
  "estimatedRating": 4.1,
  "overallSentiment": "Mixed Positive",
  "positivePoints": ["Good taste", "Nice packaging"],
  "negativePoints": ["High price", "Limited availability"],
  "topComplaints": ["Price", "Delivery delay"],
  "topKeywords": ["taste", "packaging", "price"],
  "customerPainPoints": ["Limited availability"],
  "recommendations": ["Improve availability", "Create bundle offers"],
  "postsAnalyzed": 50,
  "createdAt": "2026-06-05T12:00:00Z"
}
```

## OpenClaw Integration

Copy or register `openclaw/skills/product-review/SKILL.md` with OpenClaw. The skill points OpenClaw to:

```http
POST http://localhost:8080/api/openclaw/search-product-reviews
```

Sample OpenClaw command:

```text
Search reviews for "ABC Coffee" in Egypt. Give me rating, sentiment, complaints, positive points, and recommendations.
```

## Scheduled Monitoring

`ReviewMonitoringWorker` is registered as a hosted service. When `/api/reviews/search` is called with `enableMonitoring: true`, a `ReviewSearchJob` is saved. The worker checks due jobs every five minutes, reruns search and analysis, and writes a new `ProductReviewReport`.
