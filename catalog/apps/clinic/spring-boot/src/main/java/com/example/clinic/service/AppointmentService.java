package com.example.clinic.service;

import java.time.Clock;
import java.time.LocalDateTime;
import java.util.List;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.config.ClinicProperties;
import com.example.clinic.dto.AppointmentDtos.AppointmentResponse;
import com.example.clinic.dto.AppointmentDtos.BookingRequest;
import com.example.clinic.dto.PageResponse;
import com.example.clinic.exception.ApiException;
import com.example.clinic.model.Appointment;
import com.example.clinic.model.Doctor;
import com.example.clinic.model.Patient;
import com.example.clinic.repository.AppointmentRepository;
import com.example.clinic.repository.PatientRepository;
import com.example.clinic.security.CurrentUser;
import com.example.clinic.util.ClinicTime;
import com.example.clinic.util.TimeRange;

/** Booking, moving and cancelling appointments, and the patient's own list. */
@Service
public class AppointmentService {

    private final AppointmentRepository appointments;
    private final PatientRepository patients;
    private final DoctorService doctorService;
    private final AppointmentMapper mapper;
    private final CurrentUser currentUser;
    private final ClinicTime clinicTime;
    private final Clock clock;
    private final ClinicProperties.Booking rules;

    public AppointmentService(AppointmentRepository appointments, PatientRepository patients,
            DoctorService doctorService, AppointmentMapper mapper, CurrentUser currentUser, ClinicTime clinicTime,
            Clock clock, ClinicProperties properties) {
        this.appointments = appointments;
        this.patients = patients;
        this.doctorService = doctorService;
        this.mapper = mapper;
        this.currentUser = currentUser;
        this.clinicTime = clinicTime;
        this.clock = clock;
        this.rules = properties.booking();
    }

    @Transactional
    public AppointmentResponse book(BookingRequest request) {
        Patient patient = bookingFor(request.patientId());
        Doctor doctor = doctorService.find(request.doctorId());
        TimeRange slot = checkSlot(doctor, request.startsAt());
        if (!appointments.findDoctorOverlaps(doctor.getId(), slot.start(), slot.end()).isEmpty()) {
            throw ApiException.conflict("that time is already taken");
        }
        if (!appointments.findPatientOverlaps(patient.getId(), slot.start(), slot.end()).isEmpty()) {
            throw ApiException.conflict("the patient already has an appointment at that time");
        }
        Appointment appointment = new Appointment(doctor, patient, slot.start(), slot.end(),
                blankToNull(request.reason()), clock.instant());
        return mapper.toResponse(appointments.save(appointment));
    }

    @Transactional(readOnly = true)
    public AppointmentResponse get(Long id) {
        Appointment appointment = find(id);
        if (!currentUser.isAdmin() && !currentUser.isPatient(appointment.getPatient())
                && !currentUser.isDoctor(appointment.getDoctor())) {
            throw ApiException.forbidden("not your appointment");
        }
        return mapper.toResponse(appointment);
    }

    /** The signed-in patient's appointments, earliest first, one page at a time; {@code pageIndex} counts from 0. */
    @Transactional(readOnly = true)
    public PageResponse<AppointmentResponse> mine(int pageIndex, int size) {
        Patient patient = currentUser.patient();
        PageRequest request = PageRequest.of(pageIndex, size, Sort.by("startsAt").ascending().and(Sort.by("id")));
        Page<Appointment> result = appointments.findByPatientId(patient.getId(), request);
        return PageResponse.of(result, mapper::toResponse);
    }

    @Transactional
    public AppointmentResponse reschedule(Long id, LocalDateTime newStart) {
        Appointment appointment = find(id);
        requirePatientOrAdmin(appointment);
        requireBookedAndNotStarted(appointment, "moved");
        TimeRange slot = checkSlot(appointment.getDoctor(), newStart);
        boolean clash = appointments.findDoctorOverlaps(appointment.getDoctor().getId(), slot.start(), slot.end())
                .stream().anyMatch(other -> !other.getId().equals(appointment.getId()));
        if (clash) {
            throw ApiException.conflict("that time is already taken");
        }
        boolean patientClash = appointments
                .findPatientOverlaps(appointment.getPatient().getId(), slot.start(), slot.end())
                .stream().anyMatch(other -> !other.getId().equals(appointment.getId()));
        if (patientClash) {
            throw ApiException.conflict("the patient already has an appointment at that time");
        }
        appointment.moveTo(slot.start(), slot.end());
        return mapper.toResponse(appointment);
    }

    /**
     * Cancels a booked appointment. Cancelling less than the clinic's notice period before the
     * start is allowed but recorded as a late cancellation.
     */
    @Transactional
    public AppointmentResponse cancel(Long id) {
        Appointment appointment = find(id);
        requirePatientOrAdmin(appointment);
        requireBookedAndNotStarted(appointment, "cancelled");
        boolean late = now().plusHours(rules.lateCancelHours()).isAfter(appointment.getStartsAt());
        appointment.cancel(clock.instant(), late);
        return mapper.toResponse(appointment);
    }

    public Appointment find(Long id) {
        return appointments.findById(id).orElseThrow(() -> ApiException.notFound("appointment", id));
    }

    /**
     * Checks that {@code start} is a slot the doctor offers and that it can still be booked,
     * and returns the slot.
     */
    private TimeRange checkSlot(Doctor doctor, LocalDateTime start) {
        if (start.getSecond() != 0 || start.getNano() != 0) {
            throw ApiException.badRequest("startsAt: must be on a whole minute");
        }
        LocalDateTime now = now();
        if (start.isBefore(now)) {
            throw ApiException.badRequest("startsAt: cannot book a time in the past");
        }
        if (start.isAfter(now.plusDays(rules.windowDays()))) {
            throw ApiException.badRequest("startsAt: bookings open " + rules.windowDays() + " days ahead");
        }
        List<TimeRange> slots = doctorService.slotsOf(doctor, start.toLocalDate());
        return slots.stream()
                .filter(s -> s.start().equals(start))
                .findFirst()
                .orElseThrow(() -> ApiException.badRequest("startsAt: not one of the doctor's slots"));
    }

    private LocalDateTime now() {
        return clinicTime.now();
    }

    private Patient bookingFor(Long patientId) {
        if (currentUser.isAdmin()) {
            if (patientId == null) {
                throw ApiException.badRequest("patientId: is required when the desk books");
            }
            return patients.findById(patientId).orElseThrow(() -> ApiException.notFound("patient", patientId));
        }
        Patient self = currentUser.patient();
        if (patientId != null && !patientId.equals(self.getId())) {
            throw ApiException.forbidden("patients can only book for themselves");
        }
        return self;
    }

    private void requirePatientOrAdmin(Appointment appointment) {
        if (!currentUser.isAdmin() && !currentUser.isPatient(appointment.getPatient())) {
            throw ApiException.forbidden("not your appointment");
        }
    }

    private void requireBookedAndNotStarted(Appointment appointment, String verb) {
        if (!appointment.isBooked()) {
            throw ApiException.conflict("only a booked appointment can be " + verb);
        }
        if (!appointment.getStartsAt().isAfter(now())) {
            throw ApiException.conflict("the appointment has already started");
        }
    }

    private static String blankToNull(String text) {
        return text == null || text.isBlank() ? null : text.trim();
    }
}
