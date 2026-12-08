package com.example.clinic.controller;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import com.example.clinic.dto.PatientDtos.AttendanceResponse;
import com.example.clinic.dto.PatientDtos.PatientResponse;
import com.example.clinic.service.PatientService;

@RestController
@RequestMapping("/api/patients")
public class PatientController {

    private final PatientService patientService;

    public PatientController(PatientService patientService) {
        this.patientService = patientService;
    }

    @GetMapping("/{id}")
    public PatientResponse get(@PathVariable Long id) {
        return patientService.get(id);
    }

    @GetMapping("/{id}/attendance")
    public AttendanceResponse attendance(@PathVariable Long id) {
        return patientService.attendance(id);
    }
}
