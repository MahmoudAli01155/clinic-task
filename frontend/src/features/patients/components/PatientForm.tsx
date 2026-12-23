import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { ApiError } from '../../../shared/api/ApiError';
import { patientSchema, type PatientFormValues } from '../schemas/patientSchema';
import type { RegisterPatientRequest } from '../types';

interface PatientFormProps {
  onSubmit: (request: RegisterPatientRequest) => Promise<void>;
}

const FIELD_NAMES: ReadonlyArray<keyof PatientFormValues> = [
  'nameAr',
  'nameEn',
  'gender',
  'dateOfBirth',
  'phoneNumber',
  'nationalId',
  'address',
];

const toFieldName = (key: string) => key.charAt(0).toLowerCase() + key.slice(1);

export function PatientForm({ onSubmit }: PatientFormProps) {
  const [serverError, setServerError] = useState<string | null>(null);
  const [saved, setSaved] = useState(false);

  const {
    register,
    handleSubmit,
    reset,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<PatientFormValues>({
    resolver: zodResolver(patientSchema),
    defaultValues: {
      nameAr: '',
      nameEn: '',
      dateOfBirth: '',
      phoneNumber: '',
      nationalId: '',
      address: '',
    },
  });

  const submit = handleSubmit(async (values) => {
    setServerError(null);
    setSaved(false);

    try {
      await onSubmit({ ...values, address: values.address || undefined });
      reset();
      setSaved(true);
    } catch (error) {
      if (!(error instanceof ApiError)) {
        setServerError('Unable to reach the server.');
        return;
      }

      setServerError(error.message);
      Object.entries(error.fieldErrors).forEach(([key, messages]) => {
        const field = toFieldName(key) as keyof PatientFormValues;
        if (FIELD_NAMES.includes(field)) {
          setError(field, { message: messages[0] });
        }
      });
    }
  });

  const fieldClass = (name: keyof PatientFormValues) => `field ${errors[name] ? 'field--invalid' : ''}`;

  return (
    <form className="patient-form" onSubmit={submit} noValidate>
      {serverError && <div className="alert alert--error patient-form__wide">{serverError}</div>}
      {saved && <div className="alert alert--success patient-form__wide">Patient registered successfully.</div>}

      <div className={fieldClass('nameAr')}>
        <label htmlFor="nameAr">Name (Arabic)</label>
        <input id="nameAr" dir="rtl" lang="ar" {...register('nameAr')} />
        {errors.nameAr && <span className="field__error">{errors.nameAr.message}</span>}
      </div>

      <div className={fieldClass('nameEn')}>
        <label htmlFor="nameEn">Name (English)</label>
        <input id="nameEn" dir="ltr" lang="en" {...register('nameEn')} />
        {errors.nameEn && <span className="field__error">{errors.nameEn.message}</span>}
      </div>

      <div className={fieldClass('gender')}>
        <label htmlFor="gender">Gender</label>
        <select id="gender" defaultValue="" {...register('gender')}>
          <option value="" disabled>
            Select gender
          </option>
          <option value="Male">Male</option>
          <option value="Female">Female</option>
        </select>
        {errors.gender && <span className="field__error">{errors.gender.message}</span>}
      </div>

      <div className={fieldClass('dateOfBirth')}>
        <label htmlFor="dateOfBirth">Date of birth</label>
        <input id="dateOfBirth" type="date" {...register('dateOfBirth')} />
        {errors.dateOfBirth && <span className="field__error">{errors.dateOfBirth.message}</span>}
      </div>

      <div className={fieldClass('phoneNumber')}>
        <label htmlFor="phoneNumber">Phone number</label>
        <input id="phoneNumber" type="tel" inputMode="tel" {...register('phoneNumber')} />
        {errors.phoneNumber && <span className="field__error">{errors.phoneNumber.message}</span>}
      </div>

      <div className={fieldClass('nationalId')}>
        <label htmlFor="nationalId">National id</label>
        <input id="nationalId" inputMode="numeric" maxLength={14} {...register('nationalId')} />
        {errors.nationalId && <span className="field__error">{errors.nationalId.message}</span>}
      </div>

      <div className={`${fieldClass('address')} patient-form__wide`}>
        <label htmlFor="address">Address (optional)</label>
        <input id="address" {...register('address')} />
        {errors.address && <span className="field__error">{errors.address.message}</span>}
      </div>

      <div className="patient-form__wide">
        <button className="button" type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Saving...' : 'Register patient'}
        </button>
      </div>
    </form>
  );
}
