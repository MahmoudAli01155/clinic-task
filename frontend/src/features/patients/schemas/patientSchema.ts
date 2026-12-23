import { z } from 'zod';

const ARABIC_NAME = /^[\u0621-\u064A]+(?: [\u0621-\u064A]+)*$/;
const ENGLISH_NAME = /^[A-Za-z]+(?:[ '.-][A-Za-z]+)*$/;

const isPastOrToday = (value: string) => new Date(value) <= new Date();

export const patientSchema = z.object({
  nameAr: z
    .string()
    .trim()
    .min(1, 'Arabic name is required')
    .max(100)
    .regex(ARABIC_NAME, 'Arabic name must contain Arabic letters only'),
  nameEn: z
    .string()
    .trim()
    .min(1, 'English name is required')
    .max(100)
    .regex(ENGLISH_NAME, 'English name must contain English letters only'),
  gender: z.enum(['Male', 'Female'], { error: 'Gender is required' }),
  dateOfBirth: z
    .string()
    .min(1, 'Date of birth is required')
    .refine(isPastOrToday, 'Date of birth cannot be in the future'),
  phoneNumber: z
    .string()
    .trim()
    .regex(/^\+?\d{8,15}$/, 'Phone number must contain 8 to 15 digits'),
  nationalId: z
    .string()
    .trim()
    .regex(/^\d{14}$/, 'National id must be exactly 14 digits'),
  address: z.string().trim().max(250).optional(),
});

export type PatientFormValues = z.infer<typeof patientSchema>;
