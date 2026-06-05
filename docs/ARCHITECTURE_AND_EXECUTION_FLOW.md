# LocalReviewClaw Architecture and Execution Flow

## Project Architecture

LocalReviewClaw uses Clean Architecture so business rules stay independent from infrastructure details.

```text
LocalReviewClaw
  src
    LocalReviewClaw.Api
    LocalReviewClaw.Application
    LocalReviewClaw.Domain
    LocalReviewClaw.Infrastructure
  openclaw
    skills
      product-review
  docker
  docker-compose.yml
```

## Layer Responsibilities

### Domain

Path:

```text
src/LocalReviewClaw.Domain
```

Contains core entities only:

- `Product`
- `SocialPost`
- `ReviewSearchJob`
- `SentimentAnalysisResult`
- `ProductReviewReport`

The domain layer does not know about HTTP, PostgreSQL, Ollama, X/Twitter, Docker, or OpenClaw.

### Application

Path:

```text
src/LocalReviewClaw.Application
```

Contains use cases, DTOs, validation, and service contracts.

Important interfaces:

```csharp
IXTwitterSearchService
IOllamaAnalysisService
IProductRepository
IReviewRepository
IReviewIntelligenceService
```

Main orchestration service:

```text
ReviewIntelligenceService
```

It coordinates:

1. Product creation or lookup.
2. X/Twitter recent search.
3. Saving collected posts.
4. Ollama sentiment analysis.
5. Saving product review reports.

### Infrastructure

Path:

```text
src/LocalReviewClaw.Infrastructure
```

Contains external implementations:

- PostgreSQL EF Core DbContext and repositories.
- X/Twitter recent search HTTP client.
- Ollama HTTP client.
- Scheduled monitoring worker.

Important classes:

```text
ReviewDbContext
ProductRepository
ReviewRepository
XTwitterSearchService
OllamaAnalysisService
ReviewMonitoringWorker
```

### API

Path:

```text
src/LocalReviewClaw.Api
```

Contains HTTP endpoints, Swagger, dependency injection, and error handling.

Controllers:

```text
ProductsController
ReviewsController
OpenClawController
```

## Runtime Architecture

```text
Client / OpenClaw
      |
      v
LocalReviewClaw.Api
      |
      v
Application Services
      |
      +--------------------+
      |                    |
      v                    v
Infrastructure        PostgreSQL
      |
      +--> X/Twitter API
      |
      +--> Ollama
              |
              v
          Qwen model
```

## Main Product Review Search Flow

Endpoint:

```http
POST /api/openclaw/search-product-reviews
```

Example request:

```json
{
  "productName": "ABC Coffee",
  "country": "Egypt",
  "maxResults": 50
}
```

Execution steps:

1. OpenClaw or a client sends a request to the API.
2. `OpenClawController` receives the request.
3. Controller calls `IReviewIntelligenceService.SearchAndAnalyzeAsync`.
4. `ReviewIntelligenceService` validates:
   - product name is not empty
   - country is not empty
   - max results is between 10 and 100
5. Application checks if product exists in PostgreSQL.
6. If product does not exist, it creates a new `Product`.
7. Application calls `IXTwitterSearchService.SearchRecentPostsAsync`.
8. Infrastructure builds the X/Twitter query:

```text
"ABC Coffee" (review OR rating OR complaint OR تجربة OR تقييم OR مشكلة OR رأي)
```

9. X/Twitter API returns recent matching posts.
10. Infrastructure maps tweets to `SocialPostDto`.
11. Application stores new posts in PostgreSQL as `SocialPost`.
12. Application sends post text to `IOllamaAnalysisService`.
13. Infrastructure calls Ollama:

```http
POST http://ollama:11434/api/generate
```

14. Ollama runs Qwen model:

```text
qwen2.5:7b
```

15. Ollama returns strict JSON sentiment analysis.
16. Application saves `ProductReviewReport` and `SentimentAnalysisResult`.
17. API returns the final report to OpenClaw or the client.

## Example curl Flow

### 1. Start Services

```bash
cd LocalReviewClaw
docker compose up -d
docker exec -it localreviewclaw-ollama-1 ollama pull qwen2.5:7b
dotnet ef database update --project src/LocalReviewClaw.Infrastructure --startup-project src/LocalReviewClaw.Api
```

### 2. Create Product

```bash
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\"}"
```

Expected response:

```json
{
  "id": "9d54babc-c612-4e46-818b-5c28fb55f5fb",
  "productName": "ABC Coffee",
  "country": "Egypt",
  "createdAt": "2026-06-05T13:00:00Z"
}
```

### 3. Search Recent Product Reviews

```bash
curl -X POST http://localhost:8080/api/reviews/search \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\",\"maxResults\":50,\"enableMonitoring\":true}"
```

This searches X/Twitter and stores posts in PostgreSQL.

### 4. Analyze Reviews

```bash
curl -X POST http://localhost:8080/api/reviews/analyze \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\",\"maxResults\":50}"
```

This sends stored posts to Ollama and stores a report.

### 5. OpenClaw One-Step Search and Analyze

```bash
curl -X POST http://localhost:8080/api/openclaw/search-product-reviews \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"ABC Coffee\",\"country\":\"Egypt\",\"maxResults\":50}"
```

Expected response:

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
  "createdAt": "2026-06-05T13:00:00Z"
}
```

## OpenClaw Execution Example

User command:

```text
Search reviews for "ABC Coffee" in Egypt. Give me rating, sentiment, complaints, positive points, and recommendations.
```

OpenClaw should call:

```http
POST http://localhost:8080/api/openclaw/search-product-reviews
```

With body:

```json
{
  "productName": "ABC Coffee",
  "country": "Egypt",
  "maxResults": 50
}
```

Then OpenClaw can summarize the JSON result for the user.

## Export Result to Markdown

The API currently returns JSON. To export the result to a Markdown file, run the API request, save the JSON, then format it.

### PowerShell Example

```powershell
$body = @{
  productName = "ABC Coffee"
  country = "Egypt"
  maxResults = 50
} | ConvertTo-Json

$result = Invoke-RestMethod `
  -Uri "http://localhost:8080/api/openclaw/search-product-reviews" `
  -Method Post `
  -ContentType "application/json" `
  -Body $body

$markdown = @"
# Product Review Report: $($result.productName)

Country: $($result.country)

Estimated Rating: $($result.estimatedRating)

Overall Sentiment: $($result.overallSentiment)

## Positive Points

$($result.positivePoints | ForEach-Object { "- $_" } | Out-String)

## Negative Points

$($result.negativePoints | ForEach-Object { "- $_" } | Out-String)

## Top Complaints

$($result.topComplaints | ForEach-Object { "- $_" } | Out-String)

## Top Keywords

$($result.topKeywords | ForEach-Object { "- $_" } | Out-String)

## Customer Pain Points

$($result.customerPainPoints | ForEach-Object { "- $_" } | Out-String)

## Recommendations

$($result.recommendations | ForEach-Object { "- $_" } | Out-String)

## Metadata

- Posts analyzed: $($result.postsAnalyzed)
- Created at: $($result.createdAt)
"@

$markdown | Set-Content -Path ".\ABC-Coffee-review-report.md" -Encoding UTF8
```

Output file:

```text
ABC-Coffee-review-report.md
```

### Example Markdown Output

```markdown
# Product Review Report: ABC Coffee

Country: Egypt

Estimated Rating: 4.1

Overall Sentiment: Mixed Positive

## Positive Points

- Good taste
- Nice packaging

## Negative Points

- High price
- Limited availability

## Top Complaints

- Price
- Delivery delay

## Recommendations

- Improve availability
- Create bundle offers
```

## Scheduled Monitoring Flow

When this request is sent:

```json
{
  "productName": "ABC Coffee",
  "country": "Egypt",
  "maxResults": 50,
  "enableMonitoring": true
}
```

Execution steps:

1. API searches recent posts.
2. API saves a `ReviewSearchJob`.
3. `ReviewMonitoringWorker` checks due jobs every five minutes.
4. When a job is due, the worker reruns search and analysis.
5. A new report is saved in PostgreSQL.
6. The latest report is available from:

```http
GET /api/reviews/report?productName=ABC%20Coffee
```
