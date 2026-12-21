export interface Session {
  token: string;
  expiresAt: string;
  doctorNameAr: string;
  doctorNameEn: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}
