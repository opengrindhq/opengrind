package com.example.clinic.service;

import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.dto.AppointmentDtos.AppointmentResponse;
import com.example.clinic.dto.DoctorDtos.DaySlotsResponse;
import com.example.clinic.dto.DoctorDtos.DoctorResponse;
import com.example.clinic.dto.DoctorDtos.HoursBlock;
import com.example.clinic.dto.DoctorDtos.Slot;
import com.example.clinic.dto.DoctorDtos.WorkingHoursRequest;
import com.example.clinic.exception.ApiException;
import com.example.clinic.model.Appointment;
import com.example.clinic.model.AppointmentStatus;
import com.example.clinic.model.Doctor;
import com.example.clinic.model.WorkingHours;
import com.example.clinic.repository.AppointmentRepository;
import com.example.clinic.repository.DoctorRepository;
import com.example.clinic.repository.WorkingHoursRepository;
import com.example.clinic.security.CurrentUser;
import com.example.clinic.util.ClinicTime;
import com.example.clinic.util.TimeRange;

/** Doctors, their weekly hours, their free slots and their day's list. */
@Service
public class DoctorService {

    private final DoctorRepository doctors;
    private final WorkingHoursRepository workingHours;
    private final AppointmentRepository appointments;
    private final AppointmentMapper mapper;
    private final CurrentUser currentUser;
    private final ClinicTime clinicTime;

    public DoctorService(DoctorRepository doctors, WorkingHoursRepository workingHours,
            AppointmentRepository appointments, AppointmentMapper mapper, CurrentUser currentUser,
            ClinicTime clinicTime) {
        this.doctors = doctors;
        this.workingHours = workingHours;
        this.appointments = appointments;
        this.mapper = mapper;
        this.currentUser = currentUser;
        this.clinicTime = clinicTime;
    }

    @Transactional(readOnly = true)
    public List<DoctorResponse> list(String specialty) {
        String filter = specialty == null || specialty.isBlank() ? null : specialty.trim();
        return doctors.search(filter).stream().map(DoctorService::toResponse).toList();
    }

    @Transactional(readOnly = true)
    public DoctorResponse get(Long id) {
        return toResponse(find(id));
    }

    @Transactional
    public DoctorResponse replaceHours(Long doctorId, WorkingHoursRequest request) {
        Doctor doctor = find(doctorId);
        requireSelfOrAdmin(doctor);
        List<HoursBlock> blocks = new ArrayList<>(request.blocks());
        blocks.sort(Comparator.comparing(HoursBlock::dayOfWeek).thenComparing(HoursBlock::start));
        for (int i = 0; i < blocks.size(); i++) {
            HoursBlock block = blocks.get(i);
            if (!block.end().isAfter(block.start())) {
                throw ApiException.badRequest("blocks: each block must end after it starts");
            }
            if (i > 0 && blocks.get(i - 1).dayOfWeek() == block.dayOfWeek()
                    && blocks.get(i - 1).end().isAfter(block.start())) {
                throw ApiException.badRequest("blocks: two blocks on " + block.dayOfWeek() + " overlap");
            }
        }
        doctor.replaceWorkingHours(blocks.stream()
                .map(b -> new WorkingHours(b.dayOfWeek(), b.start(), b.end()))
                .toList());
        return toResponse(doctors.save(doctor));
    }

    /**
     * The doctor's free slots on a day: every slot of their hours that day that hasn't started
     * yet and that no appointment (other than a cancelled one) takes up.
     */
    @Transactional(readOnly = true)
    public DaySlotsResponse freeSlots(Long doctorId, LocalDate date) {
        Doctor doctor = find(doctorId);
        LocalDateTime now = clinicTime.now();
        List<TimeRange> taken = appointments
                .findByDoctorIdAndStartsAtGreaterThanEqualAndStartsAtLessThanOrderByStartsAt(
                        doctorId, date.atStartOfDay(), date.plusDays(1).atStartOfDay())
                .stream()
                .filter(a -> a.getStatus() != AppointmentStatus.CANCELLED)
                .map(a -> new TimeRange(a.getStartsAt(), a.getEndsAt()))
                .toList();
        List<Slot> free = new ArrayList<>();
        for (TimeRange slot : slotsOf(doctor, date)) {
            if (slot.start().isBefore(now)) {
                continue;
            }
            if (taken.stream().noneMatch(slot::overlaps)) {
                free.add(new Slot(slot.start(), slot.end()));
            }
        }
        return new DaySlotsResponse(doctorId, date, free);
    }

    /** Every slot of the doctor's timetable on a day, taken or not. */
    public List<TimeRange> slotsOf(Doctor doctor, LocalDate date) {
        DayOfWeek day = date.getDayOfWeek();
        List<TimeRange> slots = new ArrayList<>();
        for (WorkingHours block : workingHours.findByDoctorIdAndDayOfWeekOrderByStartTime(doctor.getId(), day)) {
            LocalDateTime start = date.atTime(block.getStartTime());
            LocalDateTime blockEnd = date.atTime(block.getEndTime());
            while (!start.plusMinutes(doctor.getSlotMinutes()).isAfter(blockEnd)) {
                slots.add(TimeRange.of(start, doctor.getSlotMinutes()));
                start = start.plusMinutes(doctor.getSlotMinutes());
            }
        }
        return slots;
    }

    /** The doctor's appointments on a day, cancelled ones included, in time order. */
    @Transactional(readOnly = true)
    public List<AppointmentResponse> dayList(Long doctorId, LocalDate date) {
        Doctor doctor = find(doctorId);
        requireSelfOrAdmin(doctor);
        List<Appointment> day = appointments.findByDoctorIdAndStartsAtGreaterThanEqualAndStartsAtLessThanOrderByStartsAt(
                doctorId, date.atStartOfDay(), date.plusDays(1).atStartOfDay());
        return day.stream().map(mapper::toResponse).toList();
    }

    public Doctor find(Long id) {
        return doctors.findById(id).orElseThrow(() -> ApiException.notFound("doctor", id));
    }

    private void requireSelfOrAdmin(Doctor doctor) {
        if (!currentUser.isAdmin() && !currentUser.isDoctor(doctor)) {
            throw ApiException.forbidden("only this doctor or an admin can do this");
        }
    }

    static DoctorResponse toResponse(Doctor doctor) {
        List<HoursBlock> hours = doctor.getWorkingHours().stream()
                .map(h -> new HoursBlock(h.getDayOfWeek(), h.getStartTime(), h.getEndTime()))
                .toList();
        return new DoctorResponse(doctor.getId(), doctor.getFullName(), doctor.getSpecialty(), doctor.getRoom(),
                doctor.getSlotMinutes(), doctor.getConsultationFee(), hours);
    }
}
