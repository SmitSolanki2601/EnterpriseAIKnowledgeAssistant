# Enterprise AI Knowledge Assistant

An AI-powered Retrieval-Augmented Generation (RAG) backend built with
ASP.NET Core, Google Gemini, PostgreSQL and pgvector.

The application processes documents into chunks, generates embeddings,
stores them in a PostgreSQL vector database, retrieves the most relevant
content for a user query, and uses the retrieved context to generate
grounded responses through Gemini.

## 🚀 Features

- RAG-based question answering
- Document chunking with configurable chunk size and overlap
- Gemini-powered text embeddings
- Vector similarity search using PostgreSQL + pgvector
- Context-aware LLM responses
- Source-aware responses
- RESTful APIs
- OpenAPI support
- Dependency Injection
- Clean service-based architecture

## 🏗️ RAG Pipeline

```text
Document
   ↓
Text Chunking
   ↓
Gemini Embeddings
   ↓
PostgreSQL + pgvector
   ↓
User Question
   ↓
Question Embedding
   ↓
Vector Similarity Search
   ↓
Top-K Relevant Chunks
   ↓
Context + Question
   ↓
Gemini LLM
   ↓
Grounded Answer
