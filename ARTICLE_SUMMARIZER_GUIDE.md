# 📄 AI Article Summarizer Guide

This guide explains how to use the AI Article Summarizer application, which demonstrates Microsoft.Extensions.AI patterns with structured JSON responses, based on [Milan Jovanović's article](https://www.milanjovanovic.tech/blog/working-with-llms-in-dotnet-using-microsoft-extensions-ai).

## 🎯 What is Article Summarization?

Article summarization uses AI to analyze text content and extract:
- **Title**: Main topic or headline
- **Summary**: Concise overview (configurable length)
- **Key Points**: Important takeaways (configurable count)
- **Tags**: Relevant keywords for categorization
- **Category**: Content classification (technology, business, etc.)
- **Reading Time**: Estimated time to read the full article

## 🚀 Getting Started

### 1. Start the Application
```bash
# Start Ollama service
docker-compose up ollama -d

# Setup model
./setup-ollama.sh

# Start full application
docker-compose up --build
```

### 2. Access the Interface
- **Frontend**: http://localhost:3000
- **API Documentation**: http://localhost:5000/swagger

## 📝 How to Use

### Method 1: Text Input
1. Click "📄 Article Summarizer" mode
2. Select "📝 Text Input"
3. Paste your article content
4. Configure options (summary length, key points)
5. Click "📄 Summarize Article"

### Method 2: File Upload
1. Click "📄 Article Summarizer" mode
2. Select "📁 File Upload"
3. Choose a text file (.txt, .md, .doc, .docx)
4. Configure options
5. Click "📄 Summarize Article"

## ⚙️ Configuration Options

### Summary Length
- **Range**: 50-500 words
- **Default**: 100 words
- **Purpose**: Control how detailed the summary is

### Key Points
- **Range**: 3-10 points
- **Default**: 5 points
- **Purpose**: Number of main takeaways to extract

### Additional Features
- **Tags**: Automatically generated relevant keywords
- **Category**: Content classification
- **Reading Time**: Estimated reading time in minutes

## 📊 Example Response

```json
{
  "title": "The Future of Artificial Intelligence in Software Development",
  "summary": "AI is transforming software development through automated code generation, intelligent debugging, and enhanced productivity tools. While offering significant benefits in speed and quality, developers must balance AI assistance with maintaining core programming skills.",
  "tags": ["artificial intelligence", "software development", "automation", "productivity", "programming"],
  "keyPoints": [
    "AI tools like GitHub Copilot revolutionize code generation and completion",
    "Automated testing and code review improve software quality",
    "Developers report significant productivity gains with AI assistance",
    "Over-reliance on AI may impact fundamental programming skills",
    "Future AI systems will understand complex architectures and business logic"
  ],
  "readingTime": 8,
  "category": "technology"
}
```

## 🔧 API Usage

### Summarize Text
```bash
curl -X POST http://localhost:5000/api/ai/summarize \
  -H "Content-Type: application/json" \
  -d '{
    "content": "Your article content here...",
    "fileName": "article.txt",
    "options": {
      "maxSummaryLength": 100,
      "maxKeyPoints": 5,
      "includeTags": true,
      "includeCategory": true,
      "includeReadingTime": true
    }
  }'
```

### Upload File
```bash
curl -X POST http://localhost:5000/api/ai/summarize/file \
  -F "file=@article.txt" \
  -F "maxSummaryLength=150" \
  -F "maxKeyPoints=7"
```

## 🎨 Frontend Features

### Dual Mode Interface
- **Article Summarizer**: Structured summarization with rich metadata
- **Chat Interface**: Real-time conversational AI

### Modern UI Components
- **Mode Selector**: Toggle between summarizer and chat
- **Input Methods**: Text input or file upload
- **Options Panel**: Customizable summarization settings
- **Results Display**: Rich formatting with cards and tags
- **Status Indicators**: Connection status and loading states

### Responsive Design
- **Desktop**: Full-featured interface with side-by-side layout
- **Mobile**: Optimized for touch interaction
- **Tablet**: Balanced layout for medium screens

## 🏗️ Technical Implementation

### Backend Architecture
- **Microsoft.Extensions.AI**: Provider abstraction
- **Ollama Integration**: Local LLM processing
- **Structured Prompts**: RFC8259 compliant JSON responses
- **Error Handling**: Comprehensive logging and validation

### Frontend Architecture
- **React + TypeScript**: Type-safe development
- **Modern CSS**: Flexbox, Grid, and animations
- **File Handling**: Drag-and-drop upload support
- **State Management**: React hooks for local state

### Key Patterns Demonstrated
- **Provider Abstraction**: Switch between AI providers easily
- **Structured Responses**: Consistent JSON output format
- **Configuration Management**: Environment-based settings
- **Error Handling**: Graceful error management
- **Dependency Injection**: Proper service registration

## 🔍 Use Cases

### Content Management
- **Blog Posts**: Generate summaries for content catalogs
- **News Articles**: Extract key information quickly
- **Research Papers**: Identify main points and topics
- **Documentation**: Create overviews of technical content

### Business Applications
- **Market Research**: Summarize industry reports
- **Competitive Analysis**: Extract insights from competitor content
- **Knowledge Management**: Organize and categorize information
- **Content Curation**: Identify relevant articles and topics

### Educational Use
- **Study Materials**: Create study guides from articles
- **Research Assistance**: Quickly understand complex topics
- **Content Analysis**: Learn from well-structured summaries
- **Writing Practice**: Understand effective summarization techniques

## 🚀 Next Steps

### Enhancements
1. **Multiple Models**: Support different LLM models
2. **Batch Processing**: Summarize multiple articles at once
3. **Export Options**: Save summaries in various formats
4. **History**: Track previously summarized articles
5. **Templates**: Predefined summarization styles

### Integration
1. **CMS Integration**: Connect with content management systems
2. **API Keys**: Support for cloud AI providers
3. **Authentication**: User management and access control
4. **Analytics**: Track usage and performance metrics

---

**Built with ❤️ using Microsoft.Extensions.AI patterns and Ollama LLM**

*Inspired by [Milan Jovanović's article](https://www.milanjovanovic.tech/blog/working-with-llms-in-dotnet-using-microsoft-extensions-ai) on working with LLMs in .NET*
