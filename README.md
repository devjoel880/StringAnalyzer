# String Analyzer API

A RESTful API built with ASP.NET Core 8 (non-minimal) that analyzes strings and stores their computed properties.

It calculates string statistics (length, palindrome, word count, unique characters, etc.), supports advanced filtering and natural-language queries, and persists analyzed strings for later retrieval.

# Features

🔍 Analyze and store string properties

📏 Compute: length, word count, unique characters, palindrome check

🔐 Generate a SHA-256 hash for unique identification

🗺️ Build a character frequency map

🔎 Filter results using query parameters or natural language

🗑️ Delete strings cleanly

✅ Proper HTTP status codes and validation

# Tech Stack

.NET 8 (ASP.NET Core Web API)

C#

In-memory repository (no external DB)

Dependency Injection

SHA-256 hashing

JSON serialization

# Project Structure
StringAnalyzerApi/
│
├── Controllers/
│   └── StringsController.cs
│
├── Models/
│   └── StringRecord.cs
│
├── DTOs/
│   ├── CreateStringRequest.cs
│   └── StringResponse.cs
│
├── Services/
│   ├── StringAnalysisService.cs
│   └── CharacterFrequencyService.cs
│
├── Repository/
│   └── InMemoryStringRepository.cs
│
├── Helpers/
│   └── StringResponseHelper.cs
│
└── Program.cs

# Setup Instructions
## 1️⃣ Prerequisites

.NET 8 SDK

Git

(Optional) Postman or cURL for API testing

## 2️⃣ Clone the Repository
```bash
git clone https://github.com/<your-username>/string-analyzer-api.git
cd string-analyzer-api
```

## 3️⃣ Run the Application
```bash
dotnet run
```

The API will start (by default) on:
```script
http://localhost:5000
https://localhost:7000
```

## 🧪 Example Usage
🔹 1. Analyze String (POST /strings)
```curl
Request

{
  "value": "racecar level civic"
}
```

```curl
Response (201 Created)

{
  "id": "4a7d1ed414474e4033ac29ccb8653d9b",
  "value": "racecar level civic",
  "properties": {
    "length": 19,
    "is_palindrome": false,
    "unique_characters": 10,
    "word_count": 3,
    "sha256_hash": "4a7d1ed414474e4033ac29ccb8653d9b",
    "character_frequency_map": { "r": 3, "a": 2, "c": 4, "e": 2, "l": 2, "v": 1, " ": 2, "i": 3 }
  },
  "created_at": "2025-10-20T10:00:00Z"
}
```

🔹 2. Get String by Value (GET /strings/{string_value})
```curl
GET /strings/racecar level civic
```

🔹 3. Get All Strings (GET /strings)

Example:
```curl
GET /strings?is_palindrome=true&min_length=5&max_length=20&contains_character=a
```

🔹 4. Natural Language Filter
```curl
GET /strings/filter-by-natural-language?query=all single word palindromic strings
```

🔹 5. Delete String
```curl
DELETE /strings/hello world
```

```curl
Response

204 No Content
```

## ⚠️ Error Responses
Status	Description
400	Invalid request body or query parameters
409	String already exists
404	String not found
422	Unprocessable entity (e.g. wrong data type)

# 🧑‍💻 Local Testing with cURL
## Create a string
```curl
curl -X POST -H "Content-Type: application/json" -d '{"value": "madam"}' https://localhost:7000/strings
```

## Get a string
```curl
curl https://localhost:7000/strings/madam
```

## Filter
```curl
curl "https://localhost:7000/strings?is_palindrome=true&min_length=3"
```

## Natural language
```curl
curl "https://localhost:7000/strings/filter-by-natural-language?query=strings longer than 10 characters"
```

## Delete
```curl
curl -X DELETE https://localhost:7000/strings/madam
```

## Environment Variables

No environment variables are required for local execution.
You can optionally configure:

ASPNETCORE_ENVIRONMENT=Development

## Deployment Options

You can host on:

Railway

Render

Heroku

AWS Elastic Beanstalk

PXXL App
(Vercel not allowed per cohort instructions)



# Author

DevJoel
Built with ❤️ using .NET 8
GitHub: @devjoel880
