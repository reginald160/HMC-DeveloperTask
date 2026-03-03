import React, { useEffect, useMemo, useState } from 'react'
import { api } from './api'

const statusOptions = [
  { value: 0, label: 'Todo' },
  { value: 1, label: 'InProgress' },
  { value: 2, label: 'Done' }
]

function toLocalInputValue(dateUtcString) {
  if (!dateUtcString) return ''
  const d = new Date(dateUtcString)
  const pad = (n) => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth()+1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`
}

function toUtcIso(localDateTime) {
  return new Date(localDateTime).toISOString()
}

function StatusBadge({ status }) {
  const s = Number(status)
  const label = statusOptions.find(x => x.value === s)?.label ?? 'Unknown'
  const dotClass = s === 0 ? 'dotTodo' : s === 1 ? 'dotProg' : 'dotDone'

  return (
    <span className="badge">
      <span className={`dot ${dotClass}`} />
      {label}
    </span>
  )
}

export default function App() {
  const [tasks, setTasks] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [editingId, setEditingId] = useState(null)

  const [form, setForm] = useState({
    title: '',
    description: '',
    status: 0,
    dueAtLocal: ''
  })

  const isEditing = useMemo(() => Boolean(editingId), [editingId])

  const kpis = useMemo(() => {
    return {
      total: tasks.length,
      todo: tasks.filter(t => t.status === 0).length,
      prog: tasks.filter(t => t.status === 1).length,
      done: tasks.filter(t => t.status === 2).length
    }
  }, [tasks])

  async function loadTasks() {
    setLoading(true)
    setError('')
    try {
      const res = await api.get('/tasks')
      setTasks(res.data)
    } catch (e) {
      setError(e?.response?.data?.title || e.message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { loadTasks() }, [])

  function resetForm() {
    setEditingId(null)
    setForm({ title: '', description: '', status: 0, dueAtLocal: '' })
  }

  async function submit(e) {
    e.preventDefault()
    setError('')

    if (!form.title.trim()) return setError('Title is required')
    if (!form.dueAtLocal) return setError('Due date/time is required')

    const payload = {
      title: form.title,
      description: form.description || null,
      status: Number(form.status),
      dueAtUtc: toUtcIso(form.dueAtLocal)
    }

    try {
      if (isEditing) await api.put(`/tasks/${editingId}`, payload)
      else await api.post('/tasks', payload)
      await loadTasks()
      resetForm()
    } catch (e) {
      const details = e?.response?.data
      if (details?.errors) {
        const firstKey = Object.keys(details.errors)[0]
        setError(details.errors[firstKey][0])
      } else {
        setError(details?.title || e.message)
      }
    }
  }

  function startEdit(t) {
    setEditingId(t.id)
    setForm({
      title: t.title,
      description: t.description || '',
      status: t.status,
      dueAtLocal: toLocalInputValue(t.dueAtUtc)
    })
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  async function remove(id) {
    await api.delete(`/tasks/${id}`)
    await loadTasks()
  }

  async function updateStatus(id, status) {
    await api.patch(`/tasks/${id}/status`, { status: Number(status) })
    await loadTasks()
  }

  const apiBase = import.meta.env.VITE_API_BASE_URL || 'https://localhost:5000'

  return (
    <>
      <style>{`
        body {
          margin:0;
          font-family:system-ui,-apple-system,Segoe UI,Roboto,Arial;
          background:linear-gradient(135deg,#0f172a,#1e293b);
          color:#f1f5f9;
        }
        .container { max-width:1100px;margin:auto;padding:30px; }
        h1 { margin:0 0 10px 0; }
        .card {
          background:rgba(255,255,255,0.05);
          border:1px solid rgba(255,255,255,0.1);
          border-radius:14px;
          padding:20px;
          margin-bottom:20px;
          backdrop-filter: blur(8px);
        }
        .grid { display:grid;grid-template-columns:1fr 2fr;gap:20px; }
        @media(max-width:900px){ .grid{grid-template-columns:1fr;} }

        input,select,textarea {
          width:100%;
          padding:10px;
          border-radius:8px;
          border:1px solid rgba(255,255,255,0.2);
          background:#1e293b;
          color:white;
        }

        button {
          padding:8px 14px;
          border-radius:8px;
          border:none;
          cursor:pointer;
          font-weight:600;
        }
        .primary { background:#6366f1;color:white; }
        .danger { background:#ef4444;color:white; }
        .ghost { background:#334155;color:white; }

        table { width:100%;border-collapse:collapse;margin-top:10px; }
        th,td { padding:10px;border-bottom:1px solid rgba(255,255,255,0.1); }
        th { text-align:left;color:#94a3b8;font-size:12px;text-transform:uppercase; }

        .badge {
          padding:5px 10px;
          border-radius:20px;
          font-size:12px;
          display:inline-flex;
          align-items:center;
          gap:6px;
          background:#334155;
        }
        .dot { width:8px;height:8px;border-radius:50%; }
        .dotTodo { background:#f59e0b; }
        .dotProg { background:#6366f1; }
        .dotDone { background:#22c55e; }

        .kpi { display:flex;gap:10px;margin-top:10px;flex-wrap:wrap; }
        .kpi div {
          background:#1e293b;
          padding:6px 12px;
          border-radius:10px;
          font-size:13px;
        }

        .error {
          margin-top:10px;
          padding:10px;
          background:#7f1d1d;
          border-radius:8px;
        }
      `}</style>

      <div className="container">
        <h1>HMCTS Task Manager</h1>

        <div className="kpi">
          <div>Total: {kpis.total}</div>
          <div>Todo: {kpis.todo}</div>
          <div>InProgress: {kpis.prog}</div>
          <div>Done: {kpis.done}</div>
        </div>

        <div className="grid">

          {/* Form */}
          <div className="card">
            <h2>{isEditing ? 'Edit Task' : 'Create Task'}</h2>

            <form onSubmit={submit}>
              <div style={{marginBottom:10}}>
                <label>Title</label>
                <input value={form.title}
                  onChange={e=>setForm({...form,title:e.target.value})}/>
              </div>

              <div style={{marginBottom:10}}>
                <label>Description</label>
                <textarea value={form.description}
                  onChange={e=>setForm({...form,description:e.target.value})}/>
              </div>

              <div style={{display:'grid',gridTemplateColumns:'1fr 1fr',gap:10}}>
                <div>
                  <label>Status</label>
                  <select value={form.status}
                    onChange={e=>setForm({...form,status:e.target.value})}>
                    {statusOptions.map(s=>(
                      <option key={s.value} value={s.value}>{s.label}</option>
                    ))}
                  </select>
                </div>

                <div>
                  <label>Due</label>
                  <input type="datetime-local"
                    value={form.dueAtLocal}
                    onChange={e=>setForm({...form,dueAtLocal:e.target.value})}/>
                </div>
              </div>

              <div style={{marginTop:12,display:'flex',gap:10}}>
                <button className="primary" type="submit">
                  {isEditing?'Save':'Create'}
                </button>
                <button type="button" className="ghost" onClick={resetForm}>
                  Clear
                </button>
              </div>

              {error && <div className="error">{error}</div>}
            </form>
          </div>

          {/* Tasks */}
          <div className="card">
            <h2>Tasks</h2>

            {loading ? <p>Loading...</p> : (
              <table>
                <thead>
                  <tr>
                    <th>Title</th>
                    <th>Description</th>
                    <th>Status</th>
                    <th>Due</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {tasks.map(t=>(
                    <tr key={t.id}>
                      <td>{t.title}</td>
                      <td>{t.description}</td>
                      <td>
                        <StatusBadge status={t.status}/>
                      </td>
                      <td>{new Date(t.dueAtUtc).toLocaleString()}</td>
                      <td>
                        <button className="ghost" onClick={()=>startEdit(t)}>Edit</button>{' '}
                        <button className="danger" onClick={()=>remove(t.id)}>Delete</button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>
        </div>

        <p style={{opacity:.6,fontSize:12}}>API: {apiBase}</p>
      </div>
    </>
  )
}