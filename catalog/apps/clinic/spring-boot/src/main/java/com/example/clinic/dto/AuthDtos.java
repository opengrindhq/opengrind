package com.example.clinic.dto;

import java.time.Instant;
import java.time.LocalDate;

import com.example.clinic.model.Role;

import jakarta.validation.constraints.Email;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Past;
import jakarta.validation.constraints.Pattern;
import jakarta.validation.constraints.Size;

/** Requests and responses of /api/auth and /api/me. */
public final class AuthDtos {

    private AuthDtos() {
    }

    /** Self sign-up; it always makes a patient. Doctors and admins are created by the clinic. */
    public record RegisterRequest(
            @NotBlank @Email @Size(max = 120) String email,
            @NotBlank @Size(min = 8, max = 72) String password,
            @NotBlank @Size(max = 120) String fullName,
            @Past LocalDate dateOfBirth,
            @Pattern(regexp = "^[0-9 +()-]{6,32}$", message = "must be a phone number") String phone) {
    }

    public record LoginRequest(@NotBlank String email, @NotBlank String password) {
    }

    public record TokenResponse(String token, Instant expiresAt, Long userId, Role role) {
    }

    /**
     * Who is signed in. {@code patientId} and {@code doctorId} are set for those roles only:
     * they are the ids the rest of the API uses.
     */
    public record ProfileResponse(Long userId, String email, String fullName, Role role, Long patientId,
            Long doctorId) {
    }
}
