import { useState } from 'react';
import { uploadFile, ProcessResponse } from '../services/api';

interface FileUploadProps {
  onSuccess: (data: ProcessResponse) => void;
  onError: (error: string) => void;
}

export function FileUpload({ onSuccess, onError }: FileUploadProps) {
  const [loading, setLoading] = useState(false);

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    setLoading(true);
    try {
      const result = await uploadFile(file);
      onSuccess(result);
    } catch (error) {
      onError(error instanceof Error ? error.message : 'Upload failed');
    } finally {
      setLoading(false);
      e.target.value = '';
    }
  };

  return (
    <div className="w-full">
      <label className="flex items-center justify-center w-full p-6 border-2 border-dashed border-blue-300 rounded-lg cursor-pointer hover:bg-blue-50 transition">
        <div className="text-center">
          <svg className="mx-auto h-12 w-12 text-blue-400" stroke="currentColor" fill="none" viewBox="0 0 48 48">
            <path d="M28 8H12a4 4 0 00-4 4v20a4 4 0 004 4h24a4 4 0 004-4V20m-10-6l-3-3m0 0l-3 3m3-3v10m10 0a6 6 0 11-12 0" strokeWidth={2} strokeLinecap="round" strokeLinejoin="round" />
          </svg>
          <p className="mt-2 text-sm font-medium text-gray-700">
            {loading ? 'Processing...' : 'Upload audio or video file'}
          </p>
          <p className="text-xs text-gray-500">MP3, MP4, WAV up to 100MB</p>
        </div>
        <input
          type="file"
          className="hidden"
          accept="audio/*,video/*"
          onChange={handleFileChange}
          disabled={loading}
        />
      </label>
    </div>
  );
}
