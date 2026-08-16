# RAG Service API

A local RAG-based API for intelligent document question answering.

## Overview

RAG Service API is a .NET-based Retrieval-Augmented Generation (RAG) service designed to answer user questions based on provided documents.

The system retrieves relevant information from indexed documents and uses a local Large Language Model (LLM) to generate the final response.

The entire AI pipeline runs locally without requiring an external AI API.

## Architecture

The project consists of the following main components:

- **ASP.NET Core Web API** - Provides the REST API and chat endpoints.
- **Qdrant** - Used as the vector database for storing and searching document embeddings.
- **LLamaSharp** - Used to run the local LLM.
- **Qwen 2.5 3B** - Local language model used for response generation.
- **Multilingual E5 Small** - Used to generate embeddings for documents and user queries.
- **ONNX Runtime** - Used to run the embedding model.
- **Hugging Face Tokenizer** - Used for text tokenization.
- **Document Processing** - Used to extract and process content from documents such as Word files.

## RAG Pipeline

The general workflow is:

```text
Document
   ↓
Text Extraction
   ↓
Text Chunking
   ↓
Embedding Generation
   ↓
Qdrant Vector Database
   ↓
User Question
   ↓
Question Embedding
   ↓
Similarity Search
   ↓
Relevant Chunks
   ↓
Local LLM (Qwen 2.5 3B)
   ↓
Generated Answer
```

## Technologies

- C#
- .NET 10
- ASP.NET Core
- LLamaSharp
- Qdrant
- ONNX Runtime
- Hugging Face Tokenizer
- Docker

## Features

- Local LLM inference
- Retrieval-Augmented Generation (RAG)
- Vector similarity search
- Document indexing
- Embedding generation
- Streaming chat responses
- Configurable application settings
- Dockerized deployment
- No external AI API required

## Docker

The application can be deployed using Docker and Docker Compose.

The Docker image contains the required AI models and runtime dependencies, while documents can be mounted through the `Documents` directory.

Example:

```bash
docker compose up -d
```

The API is available on:

```text
http://localhost:8080
```

Swagger UI:

```text
http://localhost:8080/swagger
```

## Project Structure

```text
RagServiceApi/
├── AI_Models/
├── Chunking/
├── Controllers/
├── Documents/
├── Embedding/
├── Models/
├── Readers/
├── Services/
├── VectorStore/
├── Dockerfile
├── docker-compose.yml
└── RagServiceApi.csproj
```

## Purpose

The main purpose of this project is to provide an AI-powered support system that can answer questions using information retrieved from application documentation, while keeping the AI processing and data locally hosted.

## License

This project was developed as part of the bachelor's degree project at IUST.
