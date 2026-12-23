import { useAuth } from '../../auth/hooks/useAuth';
import { PatientForm } from '../components/PatientForm';
import { PatientsTable } from '../components/PatientsTable';
import { usePatients } from '../hooks/usePatients';
import type { Patient } from '../types';
import './PatientsPage.css';

export function PatientsPage() {
  const { session, signOut } = useAuth();
  const { patients, isLoading, loadError, registerPatient, removePatient } = usePatients();

  const handleDelete = async (patient: Patient) => {
    if (window.confirm(`Delete patient ${patient.nameEn}?`)) {
      await removePatient(patient.id);
    }
  };

  return (
    <div className="patients-page">
      <header className="patients-page__header">
        <div>
          <h1>Patient Registration</h1>
          <p>
            <span dir="rtl" lang="ar">{session?.doctorNameAr}</span> · {session?.doctorNameEn}
          </p>
        </div>
        <button className="button button--ghost" type="button" onClick={signOut}>
          Sign out
        </button>
      </header>

      <section className="card">
        <h2>New patient</h2>
        <PatientForm onSubmit={registerPatient} />
      </section>

      <section className="card">
        <h2>My patients</h2>
        {loadError && <div className="alert alert--error">{loadError}</div>}
        {isLoading ? <p>Loading...</p> : <PatientsTable patients={patients} onDelete={handleDelete} />}
      </section>
    </div>
  );
}
