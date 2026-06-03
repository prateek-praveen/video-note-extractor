# Quick Start Guide - Video Note Extractor

## 1. ONE-TIME SETUP

### Install Global Tools
```bash
# If not already installed
brew install yt-dlp ffmpeg
```

### Setup Backend Environment
```bash
cd ~/Projects/video-note-extractor/VideoNoteExtractor.Api

# IMPORTANT: Add your OpenAI API key to appsettings.json
# Edit the file and replace "YOUR_OPENAI_API_KEY_HERE" with your actual key
nano appsettings.json
# Or use your favorite editor
```

---

## 2. START THE APPLICATION

### Terminal 1 - Backend (.NET Core)
```bash
cd ~/Projects/video-note-extractor/VideoNoteExtractor.Api
dotnet run

# You should see:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:7000
#       Now listening on: http://localhost:5000
```

### Terminal 2 - Frontend (React)
```bash
cd ~/Projects/video-note-extractor/frontend
npm run dev

# You should see:
#   ➜  Local:   http://localhost:5173/
#   ➜  Network: use --host to expose
```

---

## 3. USE THE APPLICATION

Open: **http://localhost:5173** in your browser

### Option A: Upload a Local Audio/Video File
1. Click "Upload File" tab
2. Click the upload area
3. Select an MP3, WAV, or MP4 file
4. Wait for processing (1-2 minutes typical)
5. View extracted notes
6. Download as JSON or Text

### Option B: Process a YouTube Video
1. Click "YouTube URL" tab
2. Paste any YouTube URL: `https://www.youtube.com/watch?v=...`
3. Click "Process"
4. Wait for yt-dlp to extract audio + Whisper to transcribe (3-10 minutes)
5. View extracted notes
6. Download results

---

## 4. EXPECTED OUTPUT

When processing completes, you should see:
- ✅ **Summary**: 2-3 sentence overview
- ✅ **Key Points**: 3-5 bullet points
- ✅ **Timestamps**: Specific moments from the video
- ✅ **Action Items**: Extracted tasks/todos
- ✅ **Download**: Save as JSON or Text file

---

## 5. FILES SAVED LOCALLY

### Backend Generated Files
```
~/Projects/video-note-extractor/VideoNoteExtractor.Api/data/notes/
  └── notes_YYYYMMDD_HHMMSS.json
```

### Frontend Downloads
Your browser's Downloads folder:
- `notes-YYYY-MM-DD-HH-MM-SS.json`
- `notes-YYYY-MM-DD-HH-MM-SS.txt`

---

## 6. STOP THE APPLICATION

In each terminal:
```bash
# Press Ctrl+C to stop the server
^C
```

---

## 7. TROUBLESHOOTING DURING TESTING

| Problem | Solution |
|---------|----------|
| "Connection refused" | Backend not running - start it in Terminal 1 |
| "API Key error" | Missing OpenAI key - add to appsettings.json |
| "yt-dlp not found" | `brew install yt-dlp` |
| "CORS error" | Check port numbers (5000 for API, 5173 for React) |
| "File upload hangs" | File too large - use files under 50MB |
| "No results after 5 mins" | Check backend terminal for errors |

---

## 8. TEST CASES

### Test 1: Small MP3 (Fastest)
- Duration: ~5 minutes
- Expected Time: 2-3 minutes
- Expected: Clear summary + 4-5 key points

### Test 2: YouTube Short (10-15 min)
- Expected Time: 5-8 minutes
- Covers: Download + Transcription + Notes

### Test 3: YouTube Long (1 hour+)
- Expected Time: 15-30 minutes
- Tests: Long content handling

---

## 9. MONITORING PROGRESS

Watch these console windows while processing:

### Backend (Terminal 1)
```
info: VideoNoteExtractor.Api.Services.WhisperService[0]
      Starting transcription for file: /tmp/audio_123456.m4a
info: VideoNoteExtractor.Api.Services.WhisperService[0]
      Transcription completed successfully
info: VideoNoteExtractor.Api.Services.OpenAiService[0]
      Notes generation completed successfully
```

### Frontend (Terminal 2)
- Page shows "Processing..." spinner while waiting
- Results appear when API responds

---

## 10. NEXT TEST AFTER MVP

Once MVP is working, you can:

1. **Add Database** (SQL Server):
   - Store notes with timestamps
   - Add user accounts
   - Track processing history

2. **Deploy to Azure**:
   - App Service for API
   - App Service for React SPA
   - Azure Functions for async processing
   - Service Bus for job queue

3. **Add Features**:
   - Video chapter detection
   - Multi-language support
   - Email export
   - Note sharing

---

## 11. API ENDPOINTS FOR CURL TESTING

```bash
# Test 1: Upload a file
curl -X POST http://localhost:5000/api/process/upload \
  -F "file=@/path/to/audio.mp3"

# Test 2: Process YouTube URL
curl -X POST http://localhost:5000/api/youtube/process \
  -H "Content-Type: application/json" \
  -d '{"url":"https://www.youtube.com/watch?v=..."}'

# Test 3: Swagger UI (API docs)
# Visit: https://localhost:7000/swagger/index.html
```

---

## SUCCESS CRITERIA FOR MVP

- [x] Backend API builds without errors
- [x] Frontend builds and runs
- [x] File upload works
- [x] YouTube URL processing works
- [x] Notes display correctly
- [x] Export to JSON works
- [x] Export to Text works

✅ **MVP COMPLETE** - Ready for production improvements!
