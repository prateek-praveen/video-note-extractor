import { ExtractedNotes, downloadAsJson } from '../services/api';

interface ExportButtonProps {
  notes: ExtractedNotes;
}

export function ExportButton({ notes }: ExportButtonProps) {
  const handleDownload = () => {
    const timestamp = new Date().toLocaleString().replace(/[/:]/g, '-');
    downloadAsJson(notes, `notes-${timestamp}.json`);
  };

  const handleDownloadText = () => {
    const timestamp = new Date().toLocaleString().replace(/[/:]/g, '-');
    const text = `
NOTES - Generated ${new Date().toLocaleString()}
${'='.repeat(60)}

SUMMARY
${'-'.repeat(60)}
${notes.summary}

KEY POINTS
${'-'.repeat(60)}
${notes.keyPoints.map((p) => `• ${p}`).join('\n')}

IMPORTANT TIMESTAMPS
${'-'.repeat(60)}
${notes.timestamps.map((ts) => `[${ts.time}] ${ts.content}`).join('\n')}

ACTION ITEMS
${'-'.repeat(60)}
${notes.actionItems.map((item) => `☐ ${item}`).join('\n')}

FULL TRANSCRIPT
${'-'.repeat(60)}
${notes.rawTranscript}
`;

    const element = document.createElement('a');
    element.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(text));
    element.setAttribute('download', `notes-${timestamp}.txt`);
    element.style.display = 'none';
    document.body.appendChild(element);
    element.click();
    document.body.removeChild(element);
  };

  return (
    <div className="flex gap-2">
      <button
        onClick={handleDownload}
        className="flex-1 px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition font-medium"
      >
        Download as JSON
      </button>
      <button
        onClick={handleDownloadText}
        className="flex-1 px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition font-medium"
      >
        Download as Text
      </button>
    </div>
  );
}
