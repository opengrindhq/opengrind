package com.example.clinic.controller;

import java.time.LocalDate;
import java.util.List;

import org.springframework.format.annotation.DateTimeFormat;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import com.example.clinic.dto.AppointmentDtos.AppointmentResponse;
import com.example.clinic.dto.DoctorDtos.DaySlotsResponse;
import com.example.clinic.dto.DoctorDtos.DoctorResponse;
import com.example.clinic.dto.DoctorDtos.WorkingHoursRequest;
import com.example.clinic.service.DoctorService;

import jakarta.validation.Valid;

@RestController
@RequestMapping("/api/doctors")
public class DoctorController {

    private final DoctorService doctorService;

    public DoctorController(DoctorService doctorService) {
        this.doctorService = doctorService;
    }

    @GetMapping
    public List<DoctorResponse> list(@RequestParam(required = false) String specialty) {
        return doctorService.list(specialty);
    }

    @GetMapping("/{id}")
    public DoctorResponse get(@PathVariable Long id) {
        return doctorService.get(id);
    }

    @GetMapping("/{id}/slots")
    public DaySlotsResponse slots(@PathVariable Long id,
            @RequestParam @DateTimeFormat(iso = DateTimeFormat.ISO.DATE) LocalDate date) {
        return doctorService.freeSlots(id, date);
    }

    @GetMapping("/{id}/appointments")
    public List<AppointmentResponse> dayList(@PathVariable Long id,
            @RequestParam @DateTimeFormat(iso = DateTimeFormat.ISO.DATE) LocalDate date) {
        return doctorService.dayList(id, date);
    }

    @PutMapping("/{id}/hours")
    public DoctorResponse replaceHours(@PathVariable Long id, @Valid @RequestBody WorkingHoursRequest request) {
        return doctorService.replaceHours(id, request);
    }
}
