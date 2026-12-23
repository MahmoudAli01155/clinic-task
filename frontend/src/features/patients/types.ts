export type Gender = 'Male' | 'Female';

export interface Patient {
  id: string;
  nameAr: string;
  nameEn: string;
  gender: Gender;
  dateOfBirth: string;
  phoneNumber: string;
  nationalId: string;
  address: string | null;
  createdAt: string;
}

export interface RegisterPatientRequest {
  nameAr: string;
  nameEn: string;
  gender: Gender;
  dateOfBirth: string;
  phoneNumber: string;
  nationalId: string;
  address?: string;
}
