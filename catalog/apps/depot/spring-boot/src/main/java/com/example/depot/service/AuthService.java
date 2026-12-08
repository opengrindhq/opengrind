package com.example.depot.service;

import java.time.Clock;
import java.util.Locale;

import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.dto.AuthDtos.LoginRequest;
import com.example.depot.dto.AuthDtos.LoginResponse;
import com.example.depot.dto.AuthDtos.ProfileResponse;
import com.example.depot.dto.AuthDtos.RegisterRequest;
import com.example.depot.dto.AuthDtos.StaffRequest;
import com.example.depot.exception.ApiException;
import com.example.depot.model.Role;
import com.example.depot.model.User;
import com.example.depot.repository.UserRepository;
import com.example.depot.security.CurrentUser;
import com.example.depot.security.TokenService;
import com.example.depot.security.TokenService.IssuedToken;

/** Sign-up, sign-in and accounts. */
@Service
public class AuthService {

    private final UserRepository users;
    private final PasswordEncoder passwordEncoder;
    private final TokenService tokens;
    private final CurrentUser currentUser;
    private final Clock clock;

    public AuthService(UserRepository users, PasswordEncoder passwordEncoder, TokenService tokens,
            CurrentUser currentUser, Clock clock) {
        this.users = users;
        this.passwordEncoder = passwordEncoder;
        this.tokens = tokens;
        this.currentUser = currentUser;
        this.clock = clock;
    }

    /** A customer signing up. Staff accounts are made by an admin. */
    @Transactional
    public ProfileResponse register(RegisterRequest request) {
        return profile(create(request.email(), request.password(), request.fullName(), Role.CUSTOMER));
    }

    @Transactional
    public ProfileResponse createStaff(StaffRequest request) {
        if (request.role() == Role.CUSTOMER) {
            throw ApiException.badRequest("role: customers sign up for themselves");
        }
        return profile(create(request.email(), request.password(), request.fullName(), request.role()));
    }

    @Transactional(readOnly = true)
    public LoginResponse login(LoginRequest request) {
        User user = users.findByEmail(normalise(request.email()))
                .filter(found -> passwordEncoder.matches(request.password(), found.getPasswordHash()))
                .orElseThrow(() -> ApiException.unauthorized("invalid email or password"));
        IssuedToken token = tokens.issue(user.getId(), user.getRole());
        return new LoginResponse(token.token(), token.expiresAt(), user.getId(), user.getRole());
    }

    @Transactional(readOnly = true)
    public ProfileResponse me() {
        return profile(users.findById(currentUser.userId())
                .orElseThrow(() -> ApiException.unauthorized("authentication required")));
    }

    private User create(String email, String password, String fullName, Role role) {
        String normalised = normalise(email);
        if (users.existsByEmail(normalised)) {
            throw ApiException.conflict("an account with this email already exists");
        }
        return users.save(new User(normalised, passwordEncoder.encode(password), fullName.trim(), role,
                clock.instant()));
    }

    private static String normalise(String email) {
        return email.trim().toLowerCase(Locale.ROOT);
    }

    private static ProfileResponse profile(User user) {
        return new ProfileResponse(user.getId(), user.getEmail(), user.getFullName(), user.getRole());
    }
}
