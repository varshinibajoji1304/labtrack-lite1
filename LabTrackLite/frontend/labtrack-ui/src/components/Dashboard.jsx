import { useState, useEffect } from 'react';
import { getAssets } from '../services/assetService';
import { getTickets } from '../services/ticketService';
import AssetList from './AssetList';
import TicketList from './TicketList';
import Chatbot from './Chatbot';

const Dashboard = ({ user, onLogout }) => {
  const [activeTab, setActiveTab] = useState('assets');
  const [assets, setAssets] = useState([]);
  const [tickets, setTickets] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    setLoading(true);
    setError('');

    try {
      const [assetsResult, ticketsResult] = await Promise.all([
        getAssets(),
        getTickets()
      ]);

      if (assetsResult.success) {
        setAssets(assetsResult.data);
      } else {
        setError('Failed to load assets');
      }

      if (ticketsResult.success) {
        setTickets(ticketsResult.data);
      } else {
        setError('Failed to load tickets');
      }
    } catch (err) {
      setError('Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  const handleAssetUpdate = () => {
    loadData();
  };

  const handleTicketUpdate = () => {
    loadData();
  };

  if (loading) {
    return <div className="loading">Loading dashboard...</div>;
  }

  return (
    <div className="dashboard">
      <header style={{
        backgroundColor: '#343a40',
        color: 'white',
        padding: '1rem',
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center'
      }}>
        <h1 style={{ margin: 0 }}>LabTrack Lite</h1>
        <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
          <span>Welcome, {user.username} ({user.role})</span>
          <button
            onClick={onLogout}
            className="btn btn-secondary"
            style={{ margin: 0 }}
          >
            Logout
          </button>
        </div>
      </header>

      <nav style={{
        backgroundColor: '#f8f9fa',
        borderBottom: '1px solid #dee2e6',
        padding: '0 1rem'
      }}>
        <ul style={{
          listStyle: 'none',
          display: 'flex',
          margin: 0,
          padding: 0
        }}>
          <li>
            <button
              onClick={() => setActiveTab('assets')}
              style={{
                background: 'none',
                border: 'none',
                padding: '1rem',
                cursor: 'pointer',
                borderBottom: activeTab === 'assets' ? '2px solid #007bff' : 'none',
                fontWeight: activeTab === 'assets' ? 'bold' : 'normal'
              }}
            >
              Assets
            </button>
          </li>
          <li>
            <button
              onClick={() => setActiveTab('tickets')}
              style={{
                background: 'none',
                border: 'none',
                padding: '1rem',
                cursor: 'pointer',
                borderBottom: activeTab === 'tickets' ? '2px solid #007bff' : 'none',
                fontWeight: activeTab === 'tickets' ? 'bold' : 'normal'
              }}
            >
              Tickets
            </button>
          </li>
          <li>
            <button
              onClick={() => setActiveTab('chatbot')}
              style={{
                background: 'none',
                border: 'none',
                padding: '1rem',
                cursor: 'pointer',
                borderBottom: activeTab === 'chatbot' ? '2px solid #007bff' : 'none',
                fontWeight: activeTab === 'chatbot' ? 'bold' : 'normal'
              }}
            >
              Chatbot
            </button>
          </li>
        </ul>
      </nav>

      <main style={{ padding: '2rem' }}>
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

        {activeTab === 'assets' && (
          <AssetList
            assets={assets}
            user={user}
            onUpdate={handleAssetUpdate}
          />
        )}

        {activeTab === 'tickets' && (
          <TicketList
            tickets={tickets}
            user={user}
            onUpdate={handleTicketUpdate}
          />
        )}

        {activeTab === 'chatbot' && (
          <Chatbot />
        )}
      </main>
    </div>
  );
};

export default Dashboard;
