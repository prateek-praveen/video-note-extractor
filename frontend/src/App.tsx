import { useState } from 'react';
import { FileUpload } from './components/FileUpload';
import { YoutubeInput } from './components/YoutubeInput';
import { ResultsDisplay } from './components/ResultsDisplay';
import { ExportButton } from './components/ExportButton';
import { ProcessResponse, ExtractedNotes } from './services/api';
import './App.css';

function App() {
  const [notes, setNotes] = useState<ExtractedNotes | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [tab, setTab] = useState<'file' | 'youtube'>('file');

  const handleSuccess = (data: ProcessResponse) => {
    if (data.success && data.notes) {
      setNotes(data.notes);
      setError(null);
    } else {
      setError(data.message || 'Something went wrong');
    }
  };

  const handleError = (error: string) => {
    setError(error);
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-900 via-purple-900 to-slate-900">
      <div className="max-w-4xl mx-auto px-4 py-12">
        {/* Header */}
        <div className="text-center mb-12">
          <h1 className="text-4xl font-bold text-white mb-2">Video Note Extractor</h1>
          <p className="text-gray-300">Transform videos and audio into organized, actionable notes</p>
        </div>

        {/* Main Container */}
        <div className="bg-white rounded-lg shadow-2xl overflow-hidden">
          {/* Tabs */}
          <div className="flex border-b">
            <button
              onClick={() => setTab('file')}
              className={`flex-1 py-4 px-6 font-medium transition ${
                tab === 'file'
                  ? 'bg-blue-600 text-white'
                  : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
              }`}
            >
              Upload File
            </button>
            <button
              onClick={() => setTab('youtube')}
              className={`flex-1 py-4 px-6 font-medium transition ${
                tab === 'youtube'
                  ? 'bg-blue-600 text-white'
                  : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
              }`}
            >
              YouTube URL
            </button>
          </div>

          {/* Content */}
          <div className="p-8">
            {/* Error Message */}
            {error && (
              <div className="mb-6 p-4 bg-red-100 border border-red-400 text-red-700 rounded-lg">
                {error}
                <button
                  onClick={() => setError(null)}
                  className="float-right font-bold"
                >
                  ×
                </button>
              </div>
            )}

            {/* Input Section */}
            {!notes ? (
              <div className="space-y-6">
                {tab === 'file' && <FileUpload onSuccess={handleSuccess} onError={handleError} />}
                {tab === 'youtube' && <YoutubeInput onSuccess={handleSuccess} onError={handleError} />}
              </div>
            ) : (
              <>
                {/* Results Section */}
                <div className="space-y-6">
                  <div className="flex justify-between items-center">
                    <h2 className="text-2xl font-bold text-gray-900">Extracted Notes</h2>
                    <button
                      onClick={() => {
                        setNotes(null);
                        setError(null);
                      }}
                      className="px-4 py-2 bg-gray-600 text-white rounded-lg hover:bg-gray-700 transition"
                    >
                      Start Over
                    </button>
                  </div>

                  {/* Display Notes */}
                  <ResultsDisplay notes={notes} />

                  {/* Export Buttons */}
                  <ExportButton notes={notes} />
                </div>
              </>
            )}
          </div>
        </div>

        {/* Footer */}
        <div className="mt-8 text-center text-gray-300 text-sm">
          <p>Built with React, Tailwind CSS, and OpenAI Whisper API</p>
          <p className="mt-2">Powered by .NET Core & Azure OpenAI</p>
        </div>
      </div>
    </div>
  );
}

export default App;
