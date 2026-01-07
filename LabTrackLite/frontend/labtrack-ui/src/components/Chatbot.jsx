import { useState } from 'react';
import { queryChatbot } from '../services/chatbotService';

const Chatbot = () => {
  const [query, setQuery] = useState('');
  const [response, setResponse] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!query.trim()) return;

    setLoading(true);
    setError('');
    setResponse('');

    try {
      const result = await queryChatbot(query);
      if (result.success) {
        setResponse(result.data);
      } else {
        setError(result.message);
      }
    } catch (err) {
      setError('An error occurred while querying the chatbot');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>LabTrack Chatbot</h2>
      <p>Ask me questions about assets and tickets. For example:</p>
      <ul style={{ marginBottom: '1rem', paddingLeft: '1.5rem' }}>
        <li>"Show all assets in chemistry lab"</li>
        <li>"List open tickets"</li>
        <li>"Which assets are under maintenance"</li>
      </ul>

      <div className="card">
        <form onSubmit={handleSubmit} style={{ marginBottom: '1rem' }}>
          <div className="form-group">
            <label htmlFor="query" className="form-label">Ask a question:</label>
            <input
              type="text"
              id="query"
              className="form-input"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder="Enter your query here..."
              disabled={loading}
            />
          </div>
          <button
            type="submit"
            className="btn btn-primary"
            disabled={loading || !query.trim()}
          >
            {loading ? 'Asking...' : 'Ask'}
          </button>
        </form>

        {error && (
          <div style={{
            backgroundColor: '#f8d7da',
            color: '#721c24',
            padding: '1rem',
            borderRadius: '0.25rem',
            marginBottom: '1rem'
          }}>
            {error}
          </div>
        )}

        {response && (
          <div style={{
            backgroundColor: '#d1ecf1',
            color: '#0c5460',
            padding: '1rem',
            borderRadius: '0.25rem',
            whiteSpace: 'pre-line'
          }}>
            <strong>Response:</strong><br />
            {response}
          </div>
        )}
      </div>
    </div>
  );
};

export default Chatbot;
