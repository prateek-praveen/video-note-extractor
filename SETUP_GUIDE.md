# Video Note Extractor - MVP Setup Guide

## Architecture Overview

```
Frontend (React + Vite + Tailwind)
        ↓
ASP.NET Core Web API (http://localhost:5000)
        ↓
        ├→ OpenAI Whisper API (transcription)
        ├→ OpenAI GPT-4 API (notes generation)
        ├→ yt-dlp (YouTube audio extraction)
        └→ JSON File Storage (local)
```

---

## 1. PREREQUISITES

### Required Tools
```bash
# Check installations
dotnet --version  # Should be 8.0+
node --version    # Should be 18+
npm --version     # Should be 10+
yt-dlp --version  # Should be latest
ffmpeg -version   # Check if installed
```

### API Keys Required
1. **OpenAI API Key** - Get from: https://platform.openai.com/api-keys
   - Cost: ~$0.01-0.10 per test depending on file length
   - Models used: `whisper-1` (transcription), `gpt-4o-mini` (notes)

---

## 2. BACKEND SETUP

### Step 1: Navigate to Backend
```bash
cd ~/Projects/video-note-extractor/VideoNoteExtractor.Api
```

### Step 2: Add OpenAI API Key
Edit `appsettings.json`:
```json
{
  "OpenAI": {
    "ApiKey": "YOUR_ACTUAL_OPENAI_API_KEY"
  }
}
```

### Step 3: Run Backend
```bash
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7000
      Now listening on: http://localhost:5000
```

### Backend API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/process/upload` | Upload file (audio/video) |
| POST | `/api/youtube/process` | Process YouTube URL |

---

## 3. FRONTEND SETUP

### Step 1: Navigate to Frontend
```bash
cd ~/Projects/video-note-extractor/frontend
```

### Step 2: Update API URL (if needed)
Check `src/services/api.ts` - API_BASE should be `http://localhost:5000/api`

### Step 3: Run Frontend Dev Server
```bash
npm run dev
```

Expected output:
```
  VITE v8.0.14  ready in 419 ms
  ➜  Local:   http://localhost:5173/
```

---

## 4. LOCAL TESTING

### Test 1: File Upload (MP3)
1. Open: http://localhost:5173
2. Click "Upload File" tab
3. Select an MP3 file (or use a test file)
4. Wait for processing (may take 1-2 minutes for longer files)
5. View results

### Test 2: YouTube URL
1. Keep browser open at http://localhost:5173
2. Click "YouTube URL" tab
3. Paste a YouTube URL: `https://www.youtube.com/watch?v=...`
4. Click "Process"
5. Wait for yt-dlp to extract audio + Whisper to transcribe
6. View results

### Test 3: Export Notes
1. After processing, click "Download as JSON" or "Download as Text"
2. File saved to your Downloads folder

---

## 5. EXPECTED FILES GENERATED

### Backend Output (JSON Notes)
```
~/Projects/video-note-extractor/VideoNoteExtractor.Api/data/notes/
  └── notes_20260527_120000.json
```

### Sample JSON Output
```json
{
  "summary": "Brief overview of the video content",
  "keyPoints": [
    "First key point",
    "Second key point"
  ],
  "timestamps": [
    {
      "time": "00:00",
      "content": "Opening remark"
    },
    {
      "time": "02:30",
      "content": "Main topic discussion"
    }
  ],
  "actionItems": [
    "Follow up on XYZ",
    "Complete ABC"
  ],
  "rawTranscript": "Full transcribed text here..."
}
```

---

## 6. TROUBLESHOOTING

### Issue: "Failed to process file"
**Cause**: Backend not running
**Solution**: 
```bash
cd ~/Projects/video-note-extractor/VideoNoteExtractor.Api
dotnet run
```

### Issue: "API Key not configured"
**Cause**: Missing OpenAI API key in appsettings.json
**Solution**: 
1. Get key from https://platform.openai.com/api-keys
2. Update `appsettings.json` with valid key

### Issue: "yt-dlp not found"
**Cause**: yt-dlp not installed
**Solution**: 
```bash
brew install yt-dlp
# Or: pip install yt-dlp
```

### Issue: "CORS error" in browser console
**Cause**: Frontend & backend port mismatch
**Solution**: Verify:
- Backend running on `http://localhost:5000`
- Frontend running on `http://localhost:5173`
- API_BASE in `src/services/api.ts` is `http://localhost:5000/api`

### Issue: "Transcription failing"
**Cause**: File too large or unsupported format
**Solution**: 
- Ensure file is MP3, MP4, WAV (under 100MB)
- Check OpenAI API account has quota remaining

---

## 7. PROJECT STRUCTURE

```
~/Projects/video-note-extractor/
├── VideoNoteExtractor.Api/          # .NET Backend
│   ├── Controllers/
│   │   ├── ProcessController.cs      # File upload endpoint
│   │   └── YoutubeController.cs      # YouTube URL endpoint
│   ├── Services/
│   │   ├── WhisperService.cs         # Transcription
│   │   ├── OpenAiService.cs          # Notes generation
│   │   ├── YoutubeService.cs         # Audio extraction
│   │   └── FileService.cs            # File handling
│   ├── Models/
│   │   ├── ProcessRequest.cs
│   │   └── ProcessResponse.cs
│   ├── Program.cs                    # Configuration
│   └── appsettings.json              # API keys
│
├── frontend/                         # React Frontend
│   ├── src/
│   │   ├── components/
│   │   │   ├── FileUpload.tsx
│   │   │   ├── YoutubeInput.tsx
│   │   │   ├── ResultsDisplay.tsx
│   │   │   └── ExportButton.tsx
│   │   ├── services/
│   │   │   └── api.ts                # API client
│   │   ├── App.tsx                   # Main app
│   │   └── index.css                 # Tailwind
│   └── tailwind.config.js
│
└── data/
    └── notes/                        # JSON exports
```

---

## 8. API CONTRACT

### POST /api/process/upload
Upload an audio/video file for transcription

**Request**:
```
Form Data:
- file: [binary file]
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Notes generated successfully",
  "notes": {
    "summary": "...",
    "keyPoints": ["..."],
    "timestamps": [{"time": "00:00", "content": "..."}],
    "actionItems": ["..."],
    "rawTranscript": "..."
  }
}
```

**Error** (500):
```json
{
  "success": false,
  "message": "Error: File too large"
}
```

---

### POST /api/youtube/process
Process a YouTube video URL

**Request**:
```json
{
  "url": "https://www.youtube.com/watch?v=dQw4w9WgXcQ"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Notes generated successfully from YouTube video",
  "notes": {
    "summary": "...",
    "keyPoints": ["..."],
    "timestamps": [{"time": "00:00", "content": "..."}],
    "actionItems": ["..."],
    "rawTranscript": "..."
  }
}
```

---

## 9. NEXT STEPS (PHASE 2)

To convert to Azure Functions + Service Bus architecture:

### Changes Required:
1. **Split Services into Azure Functions**:
   - `TranscriptionFunction` - process uploaded files
   - `YoutubeDownloadFunction` - extract YouTube audio
   - `NotesGenerationFunction` - generate notes

2. **Add Azure Service Bus**:
   - Queue: `transcription-queue`
   - Topic: `notes-generation-topic`

3. **Add Blob Storage**:
   - Store uploaded files
   - Store generated notes

4. **Update Frontend**:
   - Call Azure Functions instead of Web API
   - Use Azure Storage for downloads

### Estimated Time: 4-6 hours

---

## 10. PERFORMANCE NOTES

- **Transcription**: 30 seconds audio = ~30 seconds processing
- **Notes Generation**: Varies by content length, usually 10-30 seconds
- **YouTube Download**: 10-20 minutes video = 3-5 minutes download + 30s transcription

**Total Time** for 20-min video: ~5-10 minutes end-to-end
