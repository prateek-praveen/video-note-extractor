const API_BASE = 'http://localhost:5012/api';

export interface ExtractedNotes {
  summary: string;
  keyPoints: string[];
  timestamps: Array<{ time: string; content: string }>;
  actionItems: string[];
  rawTranscript: string;
}

export interface ProcessResponse {
  success: boolean;
  message: string;
  notes: ExtractedNotes;
}

export const uploadFile = async (file: File): Promise<ProcessResponse> => {
  const formData = new FormData();
  formData.append('file', file);
  
  const response = await fetch(`${API_BASE}/process/upload`, {
    method: 'POST',
    body: formData,
  });
  
  if (!response.ok) {
    throw new Error('Failed to process file');
  }
  
  return response.json();
};

export const processYoutubeUrl = async (url: string): Promise<ProcessResponse> => {
  const response = await fetch(`${API_BASE}/youtube/process`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ url }),
  });
  
  if (!response.ok) {
    throw new Error('Failed to process YouTube URL');
  }
  
  return response.json();
};

export const downloadAsJson = (notes: ExtractedNotes, filename: string = 'notes.json') => {
  const jsonString = JSON.stringify(notes, null, 2);
  const element = document.createElement('a');
  element.setAttribute('href', 'data:text/json;charset=utf-8,' + encodeURIComponent(jsonString));
  element.setAttribute('download', filename);
  element.style.display = 'none';
  document.body.appendChild(element);
  element.click();
  document.body.removeChild(element);
};
