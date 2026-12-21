import { httpClient } from '../../../shared/api/httpClient';
import type { LoginRequest, Session } from '../types';

interface LoginResponse {
  token: string;
  expiresAt: string;
  doctorNameAr: string;
  doctorNameEn: string;
}

export async function login(request: LoginRequest): Promise<Session> {
  return httpClient.post<LoginResponse>('/auth/login', request);
}
