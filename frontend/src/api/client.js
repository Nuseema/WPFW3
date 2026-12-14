
const API_BASE_URL = '';

export async function apiRequest(path, options = {}) {
  const method = (options.method || 'GET').toUpperCase();

  const headers = {
    ...(options.body ? { 'Content-Type': 'application/json' } : {}),
    ...options.headers,
  };

  if (method !== 'GET' && method !== 'HEAD' && method !== 'OPTIONS') {
    const csrfResponse = await fetch(`${API_BASE_URL}/api/auth/csrf`, {
      method: 'GET',
      credentials: 'include',
    });

    if (!csrfResponse.ok) {
      throw new Error(
        'Beveiligingscontrole mislukt. Ververs de pagina en probeer opnieuw.'
      );
    }

    const csrfData = await csrfResponse.json();

    if (!csrfData.token) {
      throw new Error(
        'Beveiligingscontrole mislukt. Ververs de pagina en probeer opnieuw.'
      );
    }

    headers['X-XSRF-TOKEN'] = csrfData.token;
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    method,
    credentials: 'include',
    headers,
  });

  if (response.status === 204) {
    return null;
  }

  const contentType = response.headers.get('content-type');
  const data = contentType?.includes('application/json')
    ? await response.json()
    : null;

  if (!response.ok) {
    const hasFieldErrors = Array.isArray(data?.errors)
      ? data.errors.length > 0
      : data?.errors && Object.keys(data.errors).length > 0;

    const message =
      response.status === 400 && !hasFieldErrors
        ? 'Beveiligingscontrole mislukt. Ververs de pagina en probeer opnieuw.'
        : data?.message || `Er is iets misgegaan (${response.status}).`;

    const error = new Error(message);

    error.status = response.status;
    error.errors = data?.errors || [];

    throw error;
  }

  return data;
}
