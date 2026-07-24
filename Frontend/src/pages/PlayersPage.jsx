import { useEffect, useState } from 'react';
import {
  getPlayers,
  createPlayer,
  updatePlayer,
  deletePlayer,
  getCountries,
  getPositions,
  getClubs,
} from '../api/endpoints';

const emptyForm = {
  firstName: '',
  lastName: '',
  dateOfBirth: '',
  nationalityId: '',
  positionId: '',
  heightCm: '',
  weightKg: '',
  jerseyNumber: '',
  clubId: '',
  marketValue: '',
  contractStartDate: '',
  contractEndDate: '',
  goals: 0,
  assists: 0,
  appearances: 0,
  yellowCards: 0,
  redCards: 0,
};

export default function PlayersPage() {
  const [players, setPlayers] = useState([]);
  const [countries, setCountries] = useState([]);
  const [positions, setPositions] = useState([]);
  const [clubs, setClubs] = useState([]);
  const [form, setForm] = useState(emptyForm);
  const [editingId, setEditingId] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [clubFilter, setClubFilter] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  const loadData = async (filterClubId) => {
    setLoading(true);
    try {
      const [playersData, countriesData, positionsData, clubsData] = await Promise.all([
        getPlayers(filterClubId || undefined),
        getCountries(),
        getPositions(),
        getClubs(),
      ]);
      setPlayers(playersData);
      setCountries(countriesData);
      setPositions(positionsData);
      setClubs(clubsData);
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

  const handleEdit = (player) => {
    setForm({
      firstName: player.firstName,
      lastName: player.lastName,
      dateOfBirth: player.dateOfBirth?.split('T')[0] || '',
      nationalityId: player.nationalityId,
      positionId: player.positionId,
      heightCm: player.heightCm || '',
      weightKg: player.weightKg || '',
      jerseyNumber: player.jerseyNumber || '',
      clubId: player.clubId || '',
      marketValue: player.marketValue || '',
      contractStartDate: player.contractStartDate?.split('T')[0] || '',
      contractEndDate: player.contractEndDate?.split('T')[0] || '',
      goals: player.goals,
      assists: player.assists,
      appearances: player.appearances,
      yellowCards: player.yellowCards,
      redCards: player.redCards,
    });
    setEditingId(player.id);
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    const payload = {
      firstName: form.firstName,
      lastName: form.lastName,
      dateOfBirth: form.dateOfBirth,
      nationalityId: parseInt(form.nationalityId, 10),
      positionId: parseInt(form.positionId, 10),
      heightCm: form.heightCm ? parseInt(form.heightCm, 10) : null,
      weightKg: form.weightKg ? parseInt(form.weightKg, 10) : null,
      jerseyNumber: form.jerseyNumber ? parseInt(form.jerseyNumber, 10) : null,
      clubId: form.clubId ? parseInt(form.clubId, 10) : null,
      marketValue: form.marketValue ? parseFloat(form.marketValue) : null,
      contractStartDate: form.contractStartDate || null,
      contractEndDate: form.contractEndDate || null,
      goals: parseInt(form.goals, 10) || 0,
      assists: parseInt(form.assists, 10) || 0,
      appearances: parseInt(form.appearances, 10) || 0,
      yellowCards: parseInt(form.yellowCards, 10) || 0,
      redCards: parseInt(form.redCards, 10) || 0,
    };

    try {
      if (editingId) {
        await updatePlayer(editingId, payload);
      } else {
        await createPlayer(payload);
      }
      resetForm();
      loadData(clubFilter);
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to save player.');
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this player?')) return;
    try {
      await deletePlayer(id);
      loadData(clubFilter);
    } catch (err) {
      setError('Failed to delete player.');
    }
  };

  const handleFilterChange = (value) => {
    setClubFilter(value);
    loadData(value);
  };

  if (loading) return <div className="page">Loading...</div>;

  return (
    <div className="page">
      <div className="page-header">
        <h1>Players</h1>
        <div className="header-actions">
          <select value={clubFilter} onChange={(e) => handleFilterChange(e.target.value)}>
            <option value="">All clubs</option>
            {clubs.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
          <button onClick={() => (showForm ? resetForm() : setShowForm(true))}>
            {showForm ? 'Cancel' : '+ New Player'}
          </button>
        </div>
      </div>

      {error && <div className="error-banner">{error}</div>}

      {showForm && (
        <form className="card form-grid" onSubmit={handleSubmit}>
          <h2>{editingId ? 'Edit Player' : 'New Player'}</h2>

          <label>
            First Name *
            <input
              value={form.firstName}
              onChange={(e) => setForm({ ...form, firstName: e.target.value })}
              required
            />
          </label>

          <label>
            Last Name *
            <input
              value={form.lastName}
              onChange={(e) => setForm({ ...form, lastName: e.target.value })}
              required
            />
          </label>

          <label>
            Date of Birth *
            <input
              type="date"
              value={form.dateOfBirth}
              onChange={(e) => setForm({ ...form, dateOfBirth: e.target.value })}
              required
            />
          </label>

          <label>
            Nationality *
            <select
              value={form.nationalityId}
              onChange={(e) => setForm({ ...form, nationalityId: e.target.value })}
              required
            >
              <option value="">Select nationality</option>
              {countries.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>
          </label>

          <label>
            Position *
            <select
              value={form.positionId}
              onChange={(e) => setForm({ ...form, positionId: e.target.value })}
              required
            >
              <option value="">Select position</option>
              {positions.map((p) => (
                <option key={p.id} value={p.id}>
                  {p.name} ({p.positionGroupName})
                </option>
              ))}
            </select>
          </label>

          <label>
            Club
            <select
              value={form.clubId}
              onChange={(e) => setForm({ ...form, clubId: e.target.value })}
            >
              <option value="">Free agent</option>
              {clubs.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>
          </label>

          <label>
            Jersey Number
            <input
              type="number"
              value={form.jerseyNumber}
              onChange={(e) => setForm({ ...form, jerseyNumber: e.target.value })}
            />
          </label>

          <label>
            Height (cm)
            <input
              type="number"
              value={form.heightCm}
              onChange={(e) => setForm({ ...form, heightCm: e.target.value })}
            />
          </label>

          <label>
            Weight (kg)
            <input
              type="number"
              value={form.weightKg}
              onChange={(e) => setForm({ ...form, weightKg: e.target.value })}
            />
          </label>

          <label>
            Market Value (€)
            <input
              type="number"
              step="0.01"
              value={form.marketValue}
              onChange={(e) => setForm({ ...form, marketValue: e.target.value })}
            />
          </label>

          <label>
            Contract Start
            <input
              type="date"
              value={form.contractStartDate}
              onChange={(e) => setForm({ ...form, contractStartDate: e.target.value })}
            />
          </label>

          <label>
            Contract End
            <input
              type="date"
              value={form.contractEndDate}
              onChange={(e) => setForm({ ...form, contractEndDate: e.target.value })}
            />
          </label>

          <fieldset className="stats-fieldset">
            <legend>Performance Stats</legend>
            <label>
              Goals
              <input
                type="number"
                value={form.goals}
                onChange={(e) => setForm({ ...form, goals: e.target.value })}
              />
            </label>
            <label>
              Assists
              <input
                type="number"
                value={form.assists}
                onChange={(e) => setForm({ ...form, assists: e.target.value })}
              />
            </label>
            <label>
              Appearances
              <input
                type="number"
                value={form.appearances}
                onChange={(e) => setForm({ ...form, appearances: e.target.value })}
              />
            </label>
            <label>
              Yellow Cards
              <input
                type="number"
                value={form.yellowCards}
                onChange={(e) => setForm({ ...form, yellowCards: e.target.value })}
              />
            </label>
            <label>
              Red Cards
              <input
                type="number"
                value={form.redCards}
                onChange={(e) => setForm({ ...form, redCards: e.target.value })}
              />
            </label>
          </fieldset>

          <button type="submit">{editingId ? 'Save Changes' : 'Create Player'}</button>
        </form>
      )}

      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Position</th>
              <th>Nationality</th>
              <th>Club</th>
              <th>Age</th>
              <th>Goals</th>
              <th>Assists</th>
              <th>Apps</th>
              <th>Market Value</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {players.map((p) => (
              <tr key={p.id}>
                <td>
                  {p.firstName} {p.lastName}
                  {p.jerseyNumber ? ` (#${p.jerseyNumber})` : ''}
                </td>
                <td>{p.positionName}</td>
                <td>{p.nationalityName}</td>
                <td>{p.clubName || <em>Free agent</em>}</td>
                <td>{calculateAge(p.dateOfBirth)}</td>
                <td>{p.goals}</td>
                <td>{p.assists}</td>
                <td>{p.appearances}</td>
                <td>{p.marketValue ? `€${Number(p.marketValue).toLocaleString()}` : '-'}</td>
                <td className="actions">
                  <button onClick={() => handleEdit(p)}>Edit</button>
                  <button className="danger" onClick={() => handleDelete(p.id)}>
                    Delete
                  </button>
                </td>
              </tr>
            ))}
            {players.length === 0 && (
              <tr>
                <td colSpan={10} className="empty-state">
                  No players yet. Create your first one above.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}

function calculateAge(dob) {
  if (!dob) return '-';
  const birth = new Date(dob);
  const diff = Date.now() - birth.getTime();
  return Math.floor(diff / (365.25 * 24 * 60 * 60 * 1000));
}
