
import { useState } from 'react';
import { Link } from 'react-router-dom';

export default function ProjectForm({ initialData, onSubmit, submitLabel }) {
  const [formData, setFormData] = useState({
    titel: initialData?.titel || '',
    beschrijving: initialData?.beschrijving || '',
    categorie: initialData?.categorie || '',
    gitHubUrl: initialData?.gitHubUrl || '',
    datum: initialData?.datum
      ? initialData.datum.substring(0, 10)
      : '',
  });

  const [error, setError] = useState('');
  const [validationErrors, setValidationErrors] = useState({});
  const [saving, setSaving] = useState(false);

  function handleChange(event) {
    const { name, value } = event.target;

    setFormData((previous) => ({
      ...previous,
      [name]: value,
    }));

    setValidationErrors((previous) => ({
      ...previous,
      [name]: [],
    }));
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');
    setValidationErrors({});
    setSaving(true);

    try {
      await onSubmit(formData);
    } catch (err) {
      if (err.status === 401) {
        setError('U bent niet ingelogd. Log in om deze actie uit te voeren.');
      } else if (err.status === 403) {
        setError(
          'U bent wel ingelogd, maar uw rol mag geen projecten beheren. Alleen Editor of Admin kan deze actie uitvoeren.'
        );
      } else if (err.status === 400) {
        setError('Controleer de ingevulde gegevens:');

        const errors = err.errors || {};

        if (Array.isArray(errors)) {
          setValidationErrors({ algemeen: errors });
        } else {
          setValidationErrors(errors);
        }
      } else {
        setError(err.message || 'Er is iets misgegaan. Probeer het opnieuw.');
      }
    } finally {
      setSaving(false);
    }
  }

  function getFieldErrors(fieldName) {
    const matchingKey = Object.keys(validationErrors).find(
      (key) => key.toLowerCase() === fieldName.toLowerCase()
    );

    const messages = matchingKey ? validationErrors[matchingKey] : [];

    return Array.isArray(messages) ? messages : [messages];
  }

  function renderFieldErrors(fieldName) {
    const messages = getFieldErrors(fieldName);

    if (messages.length === 0) return null;

    return (
      <ul id={`${fieldName}-error`} className="error-message">
        {messages.map((message, index) => (
          <li key={index}>{message}</li>
        ))}
      </ul>
    );
  }

  return (
    <form onSubmit={handleSubmit} className="content-form">
      {error && (
        <div className="error-message" role="alert">
          <p>{error}</p>

          {error.includes('niet ingelogd') && (
            <Link to="/login">Ga naar de inlogpagina</Link>
          )}

          {validationErrors.algemeen && (
            <ul>
              {validationErrors.algemeen.map((message, index) => (
                <li key={index}>{message}</li>
              ))}
            </ul>
          )}
        </div>
      )}

      <label htmlFor="titel">Titel</label>
      <input
        id="titel"
        name="titel"
        value={formData.titel}
        onChange={handleChange}
        required
        aria-invalid={getFieldErrors('titel').length > 0}
        aria-describedby={getFieldErrors('titel').length > 0 ? 'titel-error' : undefined}
      />
      {renderFieldErrors('titel')}

      <label htmlFor="beschrijving">Beschrijving</label>
      <textarea
        id="beschrijving"
        name="beschrijving"
        value={formData.beschrijving}
        onChange={handleChange}
        required
        rows="5"
        aria-invalid={getFieldErrors('beschrijving').length > 0}
        aria-describedby={getFieldErrors('beschrijving').length > 0 ? 'beschrijving-error' : undefined}
      />
      {renderFieldErrors('beschrijving')}

      <label htmlFor="categorie">Categorie</label>
      <input
        id="categorie"
        name="categorie"
        value={formData.categorie}
        onChange={handleChange}
        aria-invalid={getFieldErrors('categorie').length > 0}
        aria-describedby={getFieldErrors('categorie').length > 0 ? 'categorie-error' : undefined}
      />
      {renderFieldErrors('categorie')}

      <label htmlFor="gitHubUrl">GitHub URL</label>
      <input
        id="gitHubUrl"
        name="gitHubUrl"
        type="url"
        value={formData.gitHubUrl}
        onChange={handleChange}
        aria-invalid={getFieldErrors('gitHubUrl').length > 0}
        aria-describedby={getFieldErrors('gitHubUrl').length > 0 ? 'gitHubUrl-error' : undefined}
      />
      {renderFieldErrors('gitHubUrl')}

      <label htmlFor="datum">Datum</label>
      <input
        id="datum"
        name="datum"
        type="date"
        value={formData.datum}
        onChange={handleChange}
        aria-invalid={getFieldErrors('datum').length > 0}
        aria-describedby={getFieldErrors('datum').length > 0 ? 'datum-error' : undefined}
      />
      {renderFieldErrors('datum')}

      <button type="submit" disabled={saving}>
        {saving ? 'Opslaan...' : submitLabel}
      </button>
    </form>
  );
}
