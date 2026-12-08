package com.example.depot.controller;

import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;

import com.example.depot.dto.AuthDtos.ProfileResponse;
import com.example.depot.dto.AuthDtos.StaffRequest;
import com.example.depot.dto.ReportDtos.ReleaseResult;
import com.example.depot.scheduler.ReservationReleaseJob;
import com.example.depot.service.AuthService;

import jakarta.validation.Valid;

/** Admins only (see SecurityConfig). */
@RestController
@RequestMapping("/api/admin")
public class AdminController {

    private final AuthService authService;
    private final ReservationReleaseJob releaseJob;

    public AdminController(AuthService authService, ReservationReleaseJob releaseJob) {
        this.authService = authService;
        this.releaseJob = releaseJob;
    }

    @PostMapping("/users")
    @ResponseStatus(HttpStatus.CREATED)
    public ProfileResponse createStaff(@Valid @RequestBody StaffRequest request) {
        return authService.createStaff(request);
    }

    /** Runs the reservation release job now instead of waiting for its timer. */
    @PostMapping("/reservations/release")
    public ReleaseResult releaseExpired() {
        return new ReleaseResult(releaseJob.releaseExpired());
    }
}
