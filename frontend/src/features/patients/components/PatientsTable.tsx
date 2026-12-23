import type { Patient } from '../types';

interface PatientsTableProps {
  patients: Patient[];
  onDelete: (patient: Patient) => void;
}

const formatDate = (value: string) => new Date(value).toLocaleDateString('en-GB');

export function PatientsTable({ patients, onDelete }: PatientsTableProps) {
  if (patients.length === 0) {
    return <p className="patients-table__empty">No patients registered yet.</p>;
  }

  return (
    <div className="patients-table__wrapper">
      <table className="patients-table">
        <thead>
          <tr>
            <th>Name (Arabic)</th>
            <th>Name (English)</th>
            <th>Gender</th>
            <th>Date of birth</th>
            <th>Phone</th>
            <th>National id</th>
            <th aria-label="Actions" />
          </tr>
        </thead>
        <tbody>
          {patients.map((patient) => (
            <tr key={patient.id}>
              <td dir="rtl">{patient.nameAr}</td>
              <td>{patient.nameEn}</td>
              <td>{patient.gender}</td>
              <td>{formatDate(patient.dateOfBirth)}</td>
              <td>{patient.phoneNumber}</td>
              <td>{patient.nationalId}</td>
              <td>
                <button className="button button--danger" type="button" onClick={() => onDelete(patient)}>
                  Delete
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
