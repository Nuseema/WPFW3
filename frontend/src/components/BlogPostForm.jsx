
import { useState } from 'react';
import { Link } from 'react-router-dom';

export default function BlogPostForm({
  initialData,
  onSubmit,
  submitLabel,
}) {
  const [formData, setFormData] = useState({
    titel: initialData?.titel || '',
    inhoud: initialData?.inhoud || '',
    publicatiedatum: initialData?.publicatiedatum
      ? initialData.publicatiedatum.substring(0, 10)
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
          'U bent wel ingelogd, maar uw rol mag geen blogposts beheren. Alleen Editor of Admin kan deze actie uitvoeren.'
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
        aria-describedby={
          getFieldErrors('titel').length > 0 ? 'titel-error' : undefined
        }
      />
      {renderFieldErrors('titel')}

      <label htmlFor="inhoud">Inhoud</label>
      <textarea
        id="inhoud"
        name="inhoud"
        value={formData.inhoud}
        onChange={handleChange}
        required
        rows="8"
        aria-invalid={getFieldErrors('inhoud').length > 0}
        aria-describedby={
          getFieldErrors('inhoud').length > 0 ? 'inhoud-error' : undefined
        }
      />
      {renderFieldErrors('inhoud')}

      <label htmlFor="publicatiedatum">Publicatiedatum</label>
      <input
        id="publicatiedatum"
        name="publicatiedatum"
        type="date"
        value={formData.publicatiedatum}
        onChange={handleChange}
        aria-invalid={getFieldErrors('publicatiedatum').length > 0}
        aria-describedby={
          getFieldErrors('publicatiedatum').length > 0
            ? 'publicatiedatum-error'
            : undefined
        }
      />
      {renderFieldErrors('publicatiedatum')}

      <button type="submit" disabled={saving}>
        {saving ? 'Opslaan...' : submitLabel}
      </button>
    </form>
  );
}
