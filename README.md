# Enterprise AI Knowledge Assistant

A proof-of-concept Retrieval-Augmented Generation (RAG) API built with **ASP.NET Core (.NET 10)**, **Google Gemini**, **PostgreSQL**, and **pgvector**.

The project explores how an application can answer questions using information retrieved from a document store rather than relying only on an LLM's general knowledge. It includes services for text chunking, embedding generation, vector persistence, semantic retrieval, and context-grounded answer generation.

> **Project status:** Proof of concept / active development. The current implementation uses a sample text file (`Data/mock.txt`) as its document source. It is not yet a production-ready document management platform.

## Table of Contents

- [Overview](#overview)
- [RAG Workflow](#rag-workflow)
- [Technology Stack](#technology-stack)
- [Current Capabilities](#current-capabilities)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Configuration](#configuration)
- [Database Setup](#database-setup)
- [Run Locally](#run-locally)
- [API Endpoints](#api-endpoints)
- [Example Requests](#example-requests)
- [How the RAG Pipeline Works](#how-the-rag-pipeline-works)
- [Current Scope and Limitations](#current-scope-and-limitations)
- [Planned Improvements](#planned-improvements)
- [Security](#security)

## Overview

The application demonstrates the main stages of a RAG workflow:

1. Read sample document content.
2. Split the content into smaller text chunks.
3. Generate an embedding for each chunk using Gemini's embedding API.
4. Store the chunks and their vectors in PostgreSQL using pgvector.
5. Convert a user's question into an embedding.
6. Retrieve the most similar document chunks using vector similarity.
7. Send the retrieved context and question to Gemini.
8. Return an answer generated from the retrieved context, along with source information.

The RAG prompt instructs the model to answer using the supplied context and to say when the requested information is not available in that context.

## RAG Workflow

```text
                 DOCUMENT INGESTION
                         |
                         v
                Read sample document
                         |
                         v
                   Text chunking
                         |
                         v
               Gemini embeddings API
                         |
                         v
              PostgreSQL + pgvector
                         |
                         |
                  USER QUESTION
                         |
                         v
              Generate query embedding
                         |
                         v
              Vector similarity search
                         |
                         v
               Retrieve top-K chunks
                         |
                         v
             Build context + question
                         |
                         v
                  Gemini LLM
                         |
                         v
              Context-grounded answer
```

## Technology Stack

| Area | Technology |
|---|---|
| Language | C# |
| Backend | ASP.NET Core Web API |
| Target framework | .NET 10 |
| LLM | Google Gemini |
| Embeddings | Gemini Embedding API (`gemini-embedding-001`) |
| Relational database | PostgreSQL |
| Vector search | pgvector |
| Data access | Entity Framework Core |
| PostgreSQL provider | Npgsql |
| API format | REST |
| API specification | ASP.NET Core OpenAPI |

## Current Capabilities

- **Text chunking:** Splits document text into smaller chunks. The service includes fixed-length chunking with overlap and paragraph-based chunking.
- **Embedding generation:** Generates vector embeddings using Google's Gemini embedding API.
- **Vector persistence:** Saves document content, source filename, and vector embeddings to PostgreSQL using pgvector.
- **Semantic retrieval:** Uses cosine distance to find the most relevant stored chunks for a question.
- **Context-grounded generation:** Supplies retrieved text to Gemini as context before generating an answer.
- **Source information:** Returns retrieved chunks and their source metadata from the RAG search flow.
- **Separate service abstractions:** Uses interfaces for AI, embedding, text chunking, and vector-store operations.

## Project Structure

```text
EnterpriseAIKnowledgeAssistant/
├── Controllers/
│   ├── ChatController.cs
│   ├── DocumentController.cs
│   └── WeatherForecastController.cs
├── Data/
│   ├── KnowledgeDbContext.cs
│   └── mock.txt
├── Models/
│   ├── DocumentChunk.cs
│   ├── DocumentChunkEntity.cs
│   ├── GeminiEmbeddingResponse.cs
│   ├── GeminiResponse.cs
│   └── VectorSearchResult.cs
├── Services/
│   ├── AIService.cs
│   ├── IAIService.cs
│   ├── EmbeddingService.cs
│   ├── IEmbeddingService.cs
│   ├── ITextChunkingService.cs
│   ├── TextChunkingService.cs
│   ├── IVectorStore.cs
│   ├── SupabaseVectorStore.cs
│   └── InMemoryVectorStore.cs
├── Properties/
├── Program.cs
├── appsettings.json
└── EnterpriseAIKnowledgeAssistant.csproj
```

## Prerequisites

Before running the project, make sure you have:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A PostgreSQL database with the **pgvector** extension available
- A Google Gemini API key
- An IDE such as Visual Studio or Visual Studio Code (optional)

## Configuration

The application reads its AI service base URL, Gemini API key, system prompt, and PostgreSQL connection string through ASP.NET Core configuration.

Do not commit real API keys, passwords, or connection strings.

For local development, use .NET User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "AI:BaseUrl" "https://generativelanguage.googleapis.com/"
dotnet user-secrets set "AI:ApiKey" "YOUR_GEMINI_API_KEY"
dotnet user-secrets set "AI:SystemPrompt" "You are a helpful assistant."
dotnet user-secrets set "ConnectionStrings:KnowledgeDb" "YOUR_POSTGRES_CONNECTION_STRING"
```

The project expects these configuration keys:

| Key | Purpose |
|---|---|
| `AI:BaseUrl` | Base URL used by the Gemini HTTP clients |
| `AI:ApiKey` | Gemini API key |
| `AI:SystemPrompt` | System instruction used by the general chat service |
| `ConnectionStrings:KnowledgeDb` | PostgreSQL connection string |

The current source code uses a Gemini model identifier directly in the AI service implementation. The `AI:Model` setting in configuration is not currently used by that implementation.

## Database Setup

The vector store expects PostgreSQL with the pgvector extension enabled.

Enable the extension in the target database:

```sql
CREATE EXTENSION IF NOT EXISTS vector;
```

The application maps document chunks to a `public.document_chunks` table. The entity stores:

- `id` – generated record identifier
- `content` – text chunk
- `source_file` – originating filename
- `embedding` – vector embedding (`vector(768)`)
- `created_at` – creation timestamp

Ensure the database table and its vector column are created with a schema compatible with `DocumentChunkEntity` before running ingestion. Database migrations or automated schema creation are not currently included in this proof of concept.

## Run Locally

Clone the repository:

```bash
git clone https://github.com/<your-github-username>/EnterpriseAIKnowledgeAssistant.git
cd EnterpriseAIKnowledgeAssistant
```

Restore dependencies and build:

```bash
dotnet restore
dotnet build
```

Run the API:

```bash
dotnet run
```

Use the local URL printed by ASP.NET Core in the terminal.

### OpenAPI

The project maps an OpenAPI document in the Development environment:

```text
/openapi/v1.json
```

This is an OpenAPI JSON document, not a Swagger UI page.

## API Endpoints

The routes below reflect the controller actions in the current project source. The document controller contains experimental/in-progress code, so verify and resolve any duplicate action methods before expecting the project to build and run.

| Method | Route | Purpose |
|---|---|---|
| `POST` | `/api/chat` | Sends a question directly to the configured Gemini chat service. |
| `POST` | `/api/document/process-mock` | Reads `Data/mock.txt`, chunks its content, generates embeddings, and saves the chunks to the configured vector store. |
| `POST` | `/api/document/search` | Embeds a question and searches the persistent vector store for the top matching chunks. |
| `GET` | `/api/document/db-test` | Checks whether the configured database can be reached. |

The document controller also contains experimental in-memory search and RAG code. The current source has duplicate `POST /api/document/ask` action declarations and an inconsistent in-memory/persistent vector-store reference. Consolidate these before publishing a working RAG endpoint. Once resolved, document the final route and request/response contract here.

## Example Requests

The chat and search actions currently accept a JSON string in the request body.

### Chat

```http
POST /api/chat
Content-Type: application/json

"What is dependency injection in .NET?"
```

### Process the sample document

```http
POST /api/document/process-mock
```

This action reads the included `Data/mock.txt` file, generates embeddings for its chunks, and saves them to the configured persistent vector store.

### Semantic search

```http
POST /api/document/search
Content-Type: application/json

"What is the leave policy?"
```

### Database connectivity check

```http
GET /api/document/db-test
```

Example response:

```json
{
  "connected": true
}
```

The exact response depends on the database connection result.

## How the RAG Pipeline Works

### 1. Document chunking

`TextChunkingService` provides methods to split text into chunks. The sample ingestion action reads `Data/mock.txt` and uses paragraph-based chunking.

### 2. Embedding generation

`EmbeddingService` sends text to Gemini's `gemini-embedding-001` embedding endpoint and requests 768-dimensional output vectors.

### 3. Vector storage

`SupabaseVectorStore` persists each chunk, its source filename, and its embedding in PostgreSQL. The implementation uses the pgvector EF Core integration.

### 4. Similarity search

For a user question, the application generates a query embedding and uses pgvector cosine distance to retrieve the nearest stored chunks.

### 5. Context-based answer generation

`AIService.AskWithContextAsync` constructs a prompt containing the retrieved context and the user's question. The prompt instructs Gemini to answer only from the provided context and to indicate when the answer is not present.

## Current Scope and Limitations

This repository represents a learning and implementation proof of concept. The current scope is intentionally limited:

- The ingestion flow reads a local sample text file; general PDF/DOCX upload and parsing are not implemented.
- There is no Angular frontend included in this repository.
- Authentication, authorization, and user/tenant isolation are not implemented.
- Conversation persistence and chat history are not implemented.
- Database migrations and automated schema provisioning are not included.
- Production deployment, monitoring, rate limiting, and CI/CD are not configured.
- The document controller contains experimental code that needs consolidation before the API can be treated as a working end-to-end RAG service.

## Planned Improvements

- Add document upload and parsing for PDF and DOCX files.
- Add a frontend for interactive document question-answering.
- Consolidate the RAG endpoint and remove experimental/duplicate code.
- Add database migrations and repeatable database setup.
- Add authentication, authorization, and tenant-aware data isolation.
- Add automated tests for chunking, retrieval, and answer generation.
- Add retrieval evaluation, relevance thresholds, and better handling of unsupported questions.
- Add Docker support and a CI/CD deployment pipeline.
- Add structured logging, monitoring, and API rate limiting.

## Security

- Never commit API keys, database passwords, access tokens, or production connection strings.
- Use .NET User Secrets for local development.
- Use environment variables or a managed secrets service for deployed environments.
- Rotate any credential that has accidentally been committed or shared.
- Apply authentication, authorization, input validation, and rate limiting before exposing the API publicly.
- Avoid sending confidential enterprise documents to external AI providers unless the data handling requirements and provider configuration have been reviewed.

## License

No license has been specified yet. Add a license before allowing others to reuse, modify, or distribute this project.
