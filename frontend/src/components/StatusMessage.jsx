
export default function StatusMessage({ type, message }) {
  const role = type === 'error' ? 'alert' : 'status';

  return (
    <div className={`status-message ${type || ''}`} role={role}>
      {message}
    </div>
  );
}
