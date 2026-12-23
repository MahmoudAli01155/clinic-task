import { httpClient } from '../../../shared/api/httpClient';
import type { Patient, RegisterPatientRequest } from '../types';

export const patientsApi = {
  getAll: () => httpClient.get<Patient[]>('/patients'),
  register: (request: RegisterPatientRequest) => httpClient.post<Patient>('/patients', request),
  remove: (id: string) => httpClient.delete(`/patients/${id}`),
};
