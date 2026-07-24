import { useEffect, useState } from 'react';
import {
  getClubs,
  createClub,
  updateClub,
  deleteClub,
  getCountries,
  getUsers,
} from '../api/endpoints';
import { useAuth } from '../context/AuthContext';

const emptyForm = {
  name: '',
  fanbaseName: '',
  stadiumName: '',
  stadiumCapacity: '',
  foundedYear: '',
  countryId: '',
  managerId: '',
};

export default function ClubsPage() {
  const { isSuperManager } = useAuth();
  const [clubs, setClubs] = useState([]);
  const [countries, setCountries] = useState([]);
  const [managers, setManagers] = useState([]);
  const [form, setForm] = useState(emptyForm);
  const [editingId, setEditingId] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  const loadData = async () => {
    setLoading(true);
    try {
      const [clubsData, countriesData] = await Promise.all([getClubs(), getCountries()]);
      setClubs(clubsData);
      setCountries(countriesData);
      if (isSuperManager) {
        const usersData = await getUsers();
        setManagers(usersData);
      }
    } catch (err) {
      setError('Failed to load data.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const resetForm = () => {
    setForm(emptyForm);
    setEditingId(null);
    setShowForm(false);
  };

  const handleEdit = (club) => {
    setForm({
      name: club.name,
      fanbaseName: club.fanbaseName || '',
      stadiumName: club.stadiumName || '',
      stadiumCapacity: club.stadiumCapacity || '',
      foundedYear: club.foundedYear || '',
      countryId: club.countryId,
      managerId: club.managerId,
    });
    setEditingId(club.id);
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    const payload = {
      name: form.name,
      fanbaseName: form.fanbaseName || null,
      stadiumName: form.stadiumName || null,
      stadiumCapacity: form.stadiumCapacity ? parseInt(form.stadiumCapacity, 10) : null,
      foundedYear: form.foundedYear ? parseInt(form.foundedYear, 10) : null,
      countryId: parseInt(form.countryId, 10),
      managerId: form.managerId ? parseInt(form.managerId, 10) : null,
    };

    try {
      if (editingId) {
        await updateClub(editingId, payload);
      } else {
        await createClub(payload);
      }
      resetForm();
      loadData();
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to save club.');
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this club? Its players will become free agents.')) return;
    try {
      await deleteClub(id);
      loadData();
    } catch (err) {
      setError('Failed to delete club.');
    }
  };

  if (loading) return <div className="page">Loading...</div>;

  return (
    <div className="page">
      <div className="page-header">
        <h1>Clubs</h1>
        <button onClick={() => (showForm ? resetForm() : setShowForm(true))}>
          {showForm ? 'Cancel' : '+ New Club'}
        </button>
      </div>

      {error && <div className="error-banner">{error}</div>}

      {showForm && (
        <form className="card form-grid" onSubmit={handleSubmit}>
          <h2>{editingId ? 'Edit Club' : 'New Club'}</h2>

          <label>
            Club Name *
            <input
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
            />
          </label>

          <label>
            Fanbase Name
            <input
              value={form.fanbaseName}
              onChange={(e) => setForm({ ...form, fanbaseName: e.target.value })}
              placeholder='e.g. "The Kop"'
            />
          </label>

          <label>
            Stadium Name
            <input
              value={form.stadiumName}
              onChange={(e) => setForm({ ...form, stadiumName: e.target.value })}
            />
          </label>

          <label>
            Stadium Capacity
            <input
              type="number"
              value={form.stadiumCapacity}
              onChange={(e) => setForm({ ...form, stadiumCapacity: e.target.value })}
            />
          </label>

          <label>
            Founded Year
            <input
              type="number"
              value={form.foundedYear}
              onChange={(e) => setForm({ ...form, foundedYear: e.target.value })}
            />
          </label>

          <label>
            Country *
            <select
              value={form.countryId}
              onChange={(e) => setForm({ ...form, countryId: e.target.value })}
              required
            >
              <option value="">Select a country</option>
              {countries.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>
          </label>

          {isSuperManager && (
            <label>
              Manager (SuperManager only)
              <select
                value={form.managerId}
                onChange={(e) => setForm({ ...form, managerId: e.target.value })}
              >
                <option value="">-- Assign to myself --</option>
                {managers.map((m) => (
                  <option key={m.id} value={m.id}>
                    {m.firstName} {m.lastName} ({m.username})
                  </option>
                ))}
              </select>
            </label>
          )}

          <button type="submit">{editingId ? 'Save Changes' : 'Create Club'}</button>
        </form>
      )}

      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Country</th>
              <th>Stadium</th>
              <th>Capacity</th>
              <th>Fanbase</th>
              <th>Players</th>
              {isSuperManager && <th>Manager</th>}
              <th></th>
            </tr>
          </thead>
          <tbody>
            {clubs.map((club) => (
              <tr key={club.id}>
                <td>{club.name}</td>
                <td>{club.countryName}</td>
                <td>{club.stadiumName || '-'}</td>
                <td>{club.stadiumCapacity?.toLocaleString() || '-'}</td>
                <td>{club.fanbaseName || '-'}</td>
                <td>{club.playerCount}</td>
                {isSuperManager && <td>{club.managerUsername}</td>}
                <td className="actions">
                  <button onClick={() => handleEdit(club)}>Edit</button>
                  <button className="danger" onClick={() => handleDelete(club.id)}>
                    Delete
                  </button>
                </td>
              </tr>
            ))}
            {clubs.length === 0 && (
              <tr>
                <td colSpan={isSuperManager ? 8 : 7} className="empty-state">
                  No clubs yet. Create your first one above.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
