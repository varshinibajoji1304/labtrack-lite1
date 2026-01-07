import { useState } from 'react';
import { deleteTicket } from '../services/ticketService';
import TicketForm from './TicketForm';

const TicketList = ({ tickets, user, onUpdate }) => {
  const [showForm, setShowForm] = useState(false);
  const [editingTicket, setEditingTicket] = useState(null);
  const [deletingTicket, setDeletingTicket] = useState(null);

  const handleEdit = (ticket) => {
    setEditingTicket(ticket);
    setShowForm(true);
  };

  const handleDelete = async (ticket) => {
    if (window.confirm(`Are you sure you want to delete "${ticket.title}"?`)) {
      setDeletingTicket(ticket.id);
      const result = await deleteTicket(ticket.id);
      if (result.success) {
        onUpdate();
      } else {
        alert('Failed to delete ticket: ' + result.message);
      }
      setDeletingTicket(null);
    }
  };

  const handleFormClose = () => {
    setShowForm(false);
    setEditingTicket(null);
  };

  const handleFormSubmit = () => {
    setShowForm(false);
    setEditingTicket(null);
    onUpdate();
  };

  const canCreate = ['Admin', 'Engineer'].includes(user.role);
  const canEdit = ['Admin', 'Engineer'].includes(user.role);
  const canDelete = user.role === 'Admin';

  const getStatusBadgeClass = (status) => {
    switch (status) {
      case 'Open': return 'badge badge-open';
      case 'In Progress': return 'badge badge-in-progress';
      case 'Resolved': return 'badge badge-resolved';
      case 'Closed': return 'badge badge-closed';
      default: return 'badge';
    }
  };

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1rem' }}>
        <h2>Tickets</h2>
        {canCreate && (
          <button
            onClick={() => setShowForm(true)}
            className="btn btn-primary"
          >
            Create Ticket
          </button>
        )}
      </div>

      <div className="card">
        <table className="table">
          <thead>
            <tr>
              <th>Title</th>
              <th>Status</th>
              <th>Created By</th>
              <th>Created</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {tickets.map(ticket => (
              <tr key={ticket.id}>
                <td>{ticket.title}</td>
                <td>
                  <span className={getStatusBadgeClass(ticket.status)}>
                    {ticket.status}
                  </span>
                </td>
                <td>{ticket.createdByUser?.username || 'Unknown'}</td>
                <td>{new Date(ticket.createdAt).toLocaleDateString()}</td>
                <td>
                  {canEdit && (
                    <button
                      onClick={() => handleEdit(ticket)}
                      className="btn btn-secondary"
                      style={{ marginRight: '0.5rem', padding: '0.25rem 0.5rem', fontSize: '0.875rem' }}
                    >
                      Edit
                    </button>
                  )}
                  {canDelete && (
                    <button
                      onClick={() => handleDelete(ticket)}
                      className="btn btn-danger"
                      disabled={deletingTicket === ticket.id}
                      style={{ padding: '0.25rem 0.5rem', fontSize: '0.875rem' }}
                    >
                      {deletingTicket === ticket.id ? 'Deleting...' : 'Delete'}
                    </button>
                  )}
                </td>
              </tr>
            ))}
            {tickets.length === 0 && (
              <tr>
                <td colSpan="5" style={{ textAlign: 'center', padding: '2rem' }}>
                  No tickets found.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {showForm && (
        <TicketForm
          ticket={editingTicket}
          user={user}
          onClose={handleFormClose}
          onSubmit={handleFormSubmit}
        />
      )}
    </div>
  );
};

export default TicketList;
