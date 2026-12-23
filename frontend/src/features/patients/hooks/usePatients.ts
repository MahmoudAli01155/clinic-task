import { useCallback, useEffect, useState } from 'react';
import { ApiError } from '../../../shared/api/ApiError';
import { patientsApi } from '../api/patientsApi';
import type { Patient, RegisterPatientRequest } from '../types';

export function usePatients() {
  const [patients, setPatients] = useState<Patient[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    patientsApi
      .getAll()
      .then((result) => !cancelled && setPatients(result))
      .catch((error) => {
        if (!cancelled) {
          setLoadError(error instanceof ApiError ? error.message : 'Unable to load patients.');
        }
      })
      .finally(() => !cancelled && setIsLoading(false));

    return () => {
      cancelled = true;
    };
  }, []);

  const registerPatient = useCallback(async (request: RegisterPatientRequest) => {
    const created = await patientsApi.register(request);
    setPatients((current) => [created, ...current]);
  }, []);

  const removePatient = useCallback(async (id: string) => {
    await patientsApi.remove(id);
    setPatients((current) => current.filter((patient) => patient.id !== id));
  }, []);

  return { patients, isLoading, loadError, registerPatient, removePatient };
}
