package com.example.clinic.service;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.dto.PatientDtos.AttendanceResponse;
import com.example.clinic.dto.PatientDtos.InsuranceRequest;
import com.example.clinic.dto.PatientDtos.PatientResponse;
import com.example.clinic.exception.ApiException;
import com.example.clinic.model.AppointmentStatus;
import com.example.clinic.model.Patient;
import com.example.clinic.model.Role;
import com.example.clinic.repository.AppointmentRepository;
import com.example.clinic.repository.PatientRepository;
import com.example.clinic.security.CurrentUser;
import com.example.clinic.util.ClinicTime;

@Service
public class PatientService {

    private final PatientRepository patients;
    private final AppointmentRepository appointments;
    private final CurrentUser currentUser;
    private final ClinicTime clinicTime;

    public PatientService(PatientRepository patients, AppointmentRepository appointments, CurrentUser currentUser,
            ClinicTime clinicTime) {
        this.patients = patients;
        this.appointments = appointments;
        this.currentUser = currentUser;
        this.clinicTime = clinicTime;
    }

    @Transactional(readOnly = true)
    public PatientResponse get(Long id) {
        Patient patient = find(id);
        requireStaffOrSelf(patient);
        return toResponse(patient);
    }

    /** How a patient has kept their appointments: for the doctors, the desk and the patient. */
    @Transactional(readOnly = true)
    public AttendanceResponse attendance(Long id) {
        Patient patient = find(id);
        requireStaffOrSelf(patient);
        long completed = appointments.countByPatientIdAndStatus(id, AppointmentStatus.COMPLETED);
        long noShows = appointments.countByPatientIdAndStatus(id, AppointmentStatus.NO_SHOW);
        long late = appointments.countByPatientIdAndStatusAndLateCancellationTrue(id, AppointmentStatus.CANCELLED);
        long upcoming = appointments.countByPatientIdAndStatusAndStartsAtGreaterThanEqual(id,
                AppointmentStatus.BOOKED, clinicTime.now());
        return new AttendanceResponse(id, completed, noShows, late, upcoming);
    }

    @Transactional
    public PatientResponse setInsurance(Long id, InsuranceRequest request) {
        Patient patient = find(id);
        String insurer = request.insurer() == null || request.insurer().isBlank() ? null : request.insurer().trim();
        patient.setInsurance(insurer, request.coverPercent());
        return toResponse(patient);
    }

    private Patient find(Long id) {
        return patients.findById(id).orElseThrow(() -> ApiException.notFound("patient", id));
    }

    private void requireStaffOrSelf(Patient patient) {
        if (currentUser.isAdmin() || currentUser.role() == Role.DOCTOR
                || currentUser.isPatient(patient)) {
            return;
        }
        throw ApiException.forbidden("not your record");
    }

    private static PatientResponse toResponse(Patient p) {
        return new PatientResponse(p.getId(), p.getFullName(), p.getUser().getEmail(), p.getDateOfBirth(),
                p.getPhone(), p.getInsurer(), p.getInsuranceCoverPercent());
    }
}
