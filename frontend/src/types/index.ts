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
