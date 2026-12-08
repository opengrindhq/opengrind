package com.example.clinic.service;

import java.time.Clock;
import java.util.Locale;

import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.dto.AuthDtos.LoginRequest;
import com.example.clinic.dto.AuthDtos.ProfileResponse;
import com.example.clinic.dto.AuthDtos.RegisterRequest;
import com.example.clinic.dto.AuthDtos.TokenResponse;
import com.example.clinic.exception.ApiException;
import com.example.clinic.model.Doctor;
import com.example.clinic.model.Patient;
import com.example.clinic.model.Role;
import com.example.clinic.model.User;
import com.example.clinic.repository.DoctorRepository;
import com.example.clinic.repository.PatientRepository;
import com.example.clinic.repository.UserRepository;
import com.example.clinic.security.TokenService;
import com.example.clinic.security.TokenService.IssuedToken;

@Service
public class AuthService {

    private static final String BAD_LOGIN = "invalid email or password";

    private final UserRepository users;
    private final PatientRepository patients;
    private final DoctorRepository doctors;
    private final PasswordEncoder passwordEncoder;
    private final TokenService tokenService;
    private final Clock clock;

    public AuthService(UserRepository users, PatientRepository patients, DoctorRepository doctors,
            PasswordEncoder passwordEncoder, TokenService tokenService, Clock clock) {
        this.users = users;
        this.patients = patients;
        this.doctors = doctors;
        this.passwordEncoder = passwordEncoder;
        this.tokenService = tokenService;
        this.clock = clock;
    }

    @Transactional
    public ProfileResponse register(RegisterRequest request) {
        String email = request.email().trim().toLowerCase(Locale.ROOT);
        if (users.existsByEmail(email)) {
            throw ApiException.conflict("an account with this email already exists");
        }
        User user = users.save(new User(email, passwordEncoder.encode(request.password()),
                request.fullName().trim(), Role.PATIENT, clock.instant()));
        Patient patient = patients.save(new Patient(user, request.dateOfBirth(), request.phone()));
        return new ProfileResponse(user.getId(), user.getEmail(), user.getFullName(), user.getRole(),
                patient.getId(), null);
    }

    @Transactional(readOnly = true)
    public TokenResponse login(LoginRequest request) {
        User user = users.findByEmail(request.email().trim())
                .orElseThrow(() -> ApiException.unauthorized(BAD_LOGIN));
        if (!passwordEncoder.matches(request.password(), user.getPasswordHash())) {
            throw ApiException.unauthorized(BAD_LOGIN);
        }
        IssuedToken token = tokenService.issue(user.getId(), user.getRole());
        return new TokenResponse(token.token(), token.expiresAt(), user.getId(), user.getRole());
    }

    @Transactional(readOnly = true)
    public ProfileResponse profile(Long userId) {
        User user = users.findById(userId).orElseThrow(() -> ApiException.unauthorized("account no longer exists"));
        Long patientId = user.getRole() == Role.PATIENT
                ? patients.findByUserId(userId).map(Patient::getId).orElse(null)
                : null;
        Long doctorId = user.getRole() == Role.DOCTOR
                ? doctors.findByUserId(userId).map(Doctor::getId).orElse(null)
                : null;
        return new ProfileResponse(user.getId(), user.getEmail(), user.getFullName(), user.getRole(), patientId,
                doctorId);
    }
}
