
import { apiRequest } from './client';

const BASE_URL = '/api/projects';

export function getProjects(signal) {
  return apiRequest(BASE_URL, { signal });
}

export function getProject(id, signal) {
  return apiRequest(`${BASE_URL}/${id}`, { signal });
}

export function createProject(project) {
  return apiRequest(BASE_URL, {
    method: 'POST',
    body: JSON.stringify(project),
  });
}

export function updateProject(id, project) {
  return apiRequest(`${BASE_URL}/${id}`, {
    method: 'PUT',
    body: JSON.stringify(project),
  });
}

export function deleteProject(id) {
  return apiRequest(`${BASE_URL}/${id}`, {
    method: 'DELETE',
  });
}
