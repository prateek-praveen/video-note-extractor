import { useState } from 'react';
import { processYoutubeUrl, ProcessResponse } from '../services/api';

interface YoutubeInputProps {
  onSuccess: (data: ProcessResponse) => void;
  onError: (error: string) => void;
}

export function YoutubeInput({ onSuccess, onError }: YoutubeInputProps) {
  const [url, setUrl] = useState('');
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!url.trim()) {
      onError('Please enter a YouTube URL');
      return;
    }

    setLoading(true);
    try {
      const result = await processYoutubeUrl(url);
      onSuccess(result);
      setUrl('');
    } catch (error) {
      onError(error instanceof Error ? error.message : 'Processing failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <form onSubmit={handleSubmit} className="w-full">
      <div className="flex gap-2">
        <input
          type="url"
          placeholder="Paste YouTube URL (https://www.youtube.com/watch?v=...)"
          value={url}
          onChange={(e) => setUrl(e.target.value)}
          disabled={loading}
          className="flex-1 px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:bg-gray-100"
        />
        <button
          type="submit"
          disabled={loading}
          className="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:bg-gray-400 transition font-medium"
        >
          {loading ? 'Processing...' : 'Process'}
        </button>
      </div>
    </form>
  );
}
