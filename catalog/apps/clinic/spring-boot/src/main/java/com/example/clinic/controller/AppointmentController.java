package com.example.clinic.controller;

import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;

import com.example.clinic.dto.AppointmentDtos.AppointmentResponse;
import com.example.clinic.dto.AppointmentDtos.BookingRequest;
import com.example.clinic.dto.AppointmentDtos.CompleteRequest;
import com.example.clinic.dto.AppointmentDtos.NoShowRequest;
import com.example.clinic.dto.AppointmentDtos.RescheduleRequest;
import com.example.clinic.dto.PageResponse;
import com.example.clinic.service.AppointmentService;
import com.example.clinic.service.VisitOutcomeService;

import jakarta.validation.Valid;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;

@RestController
@RequestMapping("/api/appointments")
public class AppointmentController {

    private final AppointmentService appointmentService;
    private final VisitOutcomeService outcomeService;

    public AppointmentController(AppointmentService appointmentService, VisitOutcomeService outcomeService) {
        this.appointmentService = appointmentService;
        this.outcomeService = outcomeService;
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    public AppointmentResponse book(@Valid @RequestBody BookingRequest request) {
        return appointmentService.book(request);
    }

    @GetMapping("/mine")
    public PageResponse<AppointmentResponse> mine(
            @RequestParam(defaultValue = "1") @Min(1) int page,
            @RequestParam(defaultValue = "10") @Min(1) @Max(50) int size) {
        // The API counts pages from 1; Spring Data counts them from 0.
        return appointmentService.mine(page - 1, size);
    }

    @GetMapping("/{id}")
    public AppointmentResponse get(@PathVariable Long id) {
        return appointmentService.get(id);
    }

    @PostMapping("/{id}/reschedule")
    public AppointmentResponse reschedule(@PathVariable Long id, @Valid @RequestBody RescheduleRequest request) {
        return appointmentService.reschedule(id, request.startsAt());
    }

    @PostMapping("/{id}/cancel")
    public AppointmentResponse cancel(@PathVariable Long id) {
        return appointmentService.cancel(id);
    }

    @PostMapping("/{id}/complete")
    public AppointmentResponse complete(@PathVariable Long id,
            @Valid @RequestBody(required = false) CompleteRequest request) {
        return outcomeService.complete(id, request == null ? null : request.note());
    }

    @PostMapping("/{id}/no-show")
    public AppointmentResponse noShow(@PathVariable Long id,
            @Valid @RequestBody(required = false) NoShowRequest request) {
        NoShowRequest body = request == null ? new NoShowRequest() : request;
        return outcomeService.markNoShow(id, body.getNote(), body.isChargeFee());
    }
}
