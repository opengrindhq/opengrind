package com.example.clinic.controller;

import java.util.Map;

import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import com.example.clinic.dto.PatientDtos.InsuranceRequest;
import com.example.clinic.dto.PatientDtos.PatientResponse;
import com.example.clinic.scheduler.ReminderJob;
import com.example.clinic.service.PatientService;

import jakarta.validation.Valid;

/** The front desk's tools. Every path here is for admins only (see SecurityConfig). */
@RestController
@RequestMapping("/api/admin")
public class AdminController {

    private final PatientService patientService;
    private final ReminderJob reminderJob;

    public AdminController(PatientService patientService, ReminderJob reminderJob) {
        this.patientService = patientService;
        this.reminderJob = reminderJob;
    }

    @PutMapping("/patients/{id}/insurance")
    public PatientResponse setInsurance(@PathVariable Long id, @Valid @RequestBody InsuranceRequest request) {
        return patientService.setInsurance(id, request);
    }

    @PostMapping("/reminders/run")
    public Map<String, Integer> runReminders() {
        return Map.of("sent", reminderJob.sendDueReminders());
    }
}
