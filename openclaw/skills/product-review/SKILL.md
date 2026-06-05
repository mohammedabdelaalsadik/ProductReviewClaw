# Product Review Intelligence Skill

Use this skill when the user asks to search product reviews, ratings, complaints, or customer feedback.

Tool endpoint:

POST http://localhost:8080/api/openclaw/search-product-reviews

Input:

```json
{
  "productName": "string",
  "country": "string",
  "maxResults": 50
}
```

Expected output:

- overall sentiment
- estimated rating
- positive points
- negative points
- top complaints
- recommendations
