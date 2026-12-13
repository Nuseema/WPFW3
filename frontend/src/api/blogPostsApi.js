
import { apiRequest } from './client';

const BASE_URL = '/api/blogposts';

export function getBlogPosts(signal) {
  return apiRequest(BASE_URL, { signal });
}

export function getBlogPost(id, signal) {
  return apiRequest(`${BASE_URL}/${id}`, { signal });
}

export function createBlogPost(blogPost) {
  return apiRequest(BASE_URL, {
    method: 'POST',
    body: JSON.stringify(blogPost),
  });
}

export function updateBlogPost(id, blogPost) {
  return apiRequest(`${BASE_URL}/${id}`, {
    method: 'PUT',
    body: JSON.stringify(blogPost),
  });
}

export function deleteBlogPost(id) {
  return apiRequest(`${BASE_URL}/${id}`, {
    method: 'DELETE',
  });
}
