import { ExtractedNotes } from '../services/api';

interface ResultsDisplayProps {
  notes: ExtractedNotes;
}

export function ResultsDisplay({ notes }: ResultsDisplayProps) {
  return (
    <div className="space-y-6">
      {/* Summary */}
      <div className="bg-blue-50 border-l-4 border-blue-500 p-4 rounded">
        <h3 className="font-semibold text-lg text-blue-900 mb-2">Summary</h3>
        <p className="text-gray-800 leading-relaxed">{notes.summary}</p>
      </div>

      {/* Key Points */}
      <div>
        <h3 className="font-semibold text-lg text-gray-900 mb-3">Key Points</h3>
        <ul className="space-y-2">
          {notes.keyPoints.map((point, idx) => (
            <li key={idx} className="flex items-start gap-3">
              <span className="text-blue-600 font-bold mt-1">•</span>
              <span className="text-gray-800">{point}</span>
            </li>
          ))}
        </ul>
      </div>

      {/* Timestamps */}
      {notes.timestamps.length > 0 && (
        <div>
          <h3 className="font-semibold text-lg text-gray-900 mb-3">Important Timestamps</h3>
          <div className="space-y-3">
            {notes.timestamps.map((ts, idx) => (
              <div key={idx} className="flex gap-4 bg-gray-50 p-3 rounded">
                <span className="text-blue-600 font-mono font-semibold min-w-fit">{ts.time}</span>
                <span className="text-gray-800">{ts.content}</span>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Action Items */}
      {notes.actionItems.length > 0 && (
        <div className="bg-green-50 border-l-4 border-green-500 p-4 rounded">
          <h3 className="font-semibold text-lg text-green-900 mb-3">Action Items</h3>
          <ul className="space-y-2">
            {notes.actionItems.map((item, idx) => (
              <li key={idx} className="flex items-start gap-3">
                <input
                  type="checkbox"
                  className="mt-1 cursor-pointer"
                  defaultChecked={false}
                />
                <span className="text-gray-800">{item}</span>
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}
