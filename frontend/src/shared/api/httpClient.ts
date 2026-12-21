import { sessionStorageService } from '../lib/sessionStorage';
import { ApiError } from './ApiError';

const BASE_URL = import.meta.env.VITE_API_URL ?? '/api';

let unauthorizedHandler: (() => void) | null = null;

export function setUnauthorizedHandler(handler: (() => void) | null): void {
  unauthorizedHandler = handler;
}

interface ProblemResponse {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

async function toApiError(response: Response): Promise<ApiError> {
  const problem = (await response.json().catch(() => ({}))) as ProblemResponse;
  const message = problem.detail ?? problem.title ?? 'Something went wrong. Please try again.';

  return new ApiError(message, response.status, problem.errors);
}

async function request<T>(method: string, path: string, body?: unknown): Promise<T> {
  const session = sessionStorageService.load();
  const headers: Record<string, string> = {};

  if (body !== undefined) {
    headers['Content-Type'] = 'application/json';
  }
  if (session) {
    headers.Authorization = `Bearer ${session.token}`;
  }

  const response = await fetch(`${BASE_URL}${path}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  });

  if (response.status === 401 && session) {
    unauthorizedHandler?.();
  }

  if (!response.ok) {
    throw await toApiError(response);
  }

  return response.status === 204 ? (undefined as T) : ((await response.json()) as T);
}

export const httpClient = {
  get: <T>(path: string) => request<T>('GET', path),
  post: <T>(path: string, body: unknown) => request<T>('POST', path, body),
  delete: (path: string) => request<void>('DELETE', path),
};
