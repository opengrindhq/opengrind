package com.example.clinic.security;

import org.springframework.security.core.Authentication;
import org.springframework.security.core.context.SecurityContextHolder;
import org.springframework.stereotype.Component;

import com.example.clinic.exception.ApiException;
import com.example.clinic.model.Doctor;
import com.example.clinic.model.Patient;
import com.example.clinic.model.Role;
import com.example.clinic.repository.DoctorRepository;
import com.example.clinic.repository.PatientRepository;

/** The signed-in user of the current request, and the patient or doctor record behind them. */
@Component
public class CurrentUser {

    private final PatientRepository patients;
    private final DoctorRepository doctors;

    public CurrentUser(PatientRepository patients, DoctorRepository doctors) {
        this.patients = patients;
        this.doctors = doctors;
    }

    public ClinicPrincipal principal() {
        Authentication authentication = SecurityContextHolder.getContext().getAuthentication();
        if (authentication == null || !(authentication.getPrincipal() instanceof ClinicPrincipal principal)) {
            throw ApiException.unauthorized("authentication required");
        }
        return principal;
    }

    public Long userId() {
        return principal().userId();
    }

    public Role role() {
        return principal().role();
    }

    public boolean isAdmin() {
        return role() == Role.ADMIN;
    }

    /** The signed-in patient's record; 403 for anyone who isn't a patient. */
    public Patient patient() {
        if (role() != Role.PATIENT) {
            throw ApiException.forbidden("only patients can do this");
        }
        return patients.findByUserId(userId())
                .orElseThrow(() -> ApiException.forbidden("no patient record for this account"));
    }

    /** The signed-in doctor's record; 403 for anyone who isn't a doctor. */
    public Doctor doctor() {
        if (role() != Role.DOCTOR) {
            throw ApiException.forbidden("only doctors can do this");
        }
        return doctors.findByUserId(userId())
                .orElseThrow(() -> ApiException.forbidden("no doctor record for this account"));
    }

    public boolean isPatient(Patient patient) {
        return role() == Role.PATIENT && patient.getUser().getId().equals(userId());
    }

    public boolean isDoctor(Doctor doctor) {
        return role() == Role.DOCTOR && doctor.getUser().getId().equals(userId());
    }
}
