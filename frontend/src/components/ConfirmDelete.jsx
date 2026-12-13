
export default function ConfirmDelete({ onConfirm, onCancel }) {
  return (
    <div className="confirm-delete">
      <p>Weet je zeker dat je dit item wilt verwijderen?</p>

      <button onClick={onConfirm} className="danger-button">
        Ja, verwijderen
      </button>

      <button onClick={onCancel}>
        Annuleren
      </button>
    </div>
  );
}
