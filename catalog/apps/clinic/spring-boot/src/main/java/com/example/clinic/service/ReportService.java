package com.example.clinic.service;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.EnumMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.dto.ReportDtos.DailyReport;
import com.example.clinic.dto.ReportDtos.DoctorMissed;
import com.example.clinic.dto.ReportDtos.MissedReport;
import com.example.clinic.dto.ReportDtos.RevenueReport;
import com.example.clinic.exception.ApiException;
import com.example.clinic.model.Appointment;
import com.example.clinic.model.AppointmentStatus;
import com.example.clinic.model.Doctor;
import com.example.clinic.model.InvoiceStatus;
import com.example.clinic.repository.AppointmentRepository;
import com.example.clinic.repository.AppointmentRepository.StatusCount;
import com.example.clinic.repository.InvoiceRepository;
import com.example.clinic.repository.InvoiceRepository.RevenueRow;
import com.example.clinic.util.ClinicTime;
import com.example.clinic.util.Money;

/** The front desk's reports. Date ranges are clinic days, both ends included. */
@Service
public class ReportService {

    private static final int MAX_RANGE_DAYS = 92;

    private final AppointmentRepository appointments;
    private final InvoiceRepository invoices;
    private final ClinicTime clinicTime;

    public ReportService(AppointmentRepository appointments, InvoiceRepository invoices, ClinicTime clinicTime) {
        this.appointments = appointments;
        this.invoices = invoices;
        this.clinicTime = clinicTime;
    }

    @Transactional(readOnly = true)
    public DailyReport daily(LocalDate date) {
        Map<AppointmentStatus, Long> counts = new EnumMap<>(AppointmentStatus.class);
        for (StatusCount row : appointments.countByStatusBetween(date.atStartOfDay(), date.plusDays(1).atStartOfDay())) {
            counts.put(row.getStatus(), row.getTotal());
        }
        return new DailyReport(date,
                counts.getOrDefault(AppointmentStatus.BOOKED, 0L),
                counts.getOrDefault(AppointmentStatus.COMPLETED, 0L),
                counts.getOrDefault(AppointmentStatus.NO_SHOW, 0L),
                counts.getOrDefault(AppointmentStatus.CANCELLED, 0L));
    }

    /**
     * No-shows and late cancellations per doctor, for visits that were due in the range. Doctors
     * with none are left out; the most missed come first, then by name.
     */
    @Transactional(readOnly = true)
    public MissedReport missed(LocalDate from, LocalDate to) {
        checkRange(from, to);
        Map<Long, long[]> perDoctor = new LinkedHashMap<>();
        Map<Long, String> names = new LinkedHashMap<>();
        for (Appointment a : appointments.findMissed(from.atStartOfDay(), to.plusDays(1).atStartOfDay())) {
            Doctor doctor = a.getDoctor();
            long[] counts = perDoctor.computeIfAbsent(doctor.getId(), id -> new long[2]);
            names.putIfAbsent(doctor.getId(), doctor.getFullName());
            if (a.getStatus() == AppointmentStatus.NO_SHOW) {
                counts[0]++;
            } else {
                counts[1]++;
            }
        }
        List<DoctorMissed> rows = new ArrayList<>();
        perDoctor.forEach((id, counts) -> rows.add(
                new DoctorMissed(id, names.get(id), counts[0], counts[1], counts[0] + counts[1])));
        rows.sort(Comparator.comparingLong(DoctorMissed::missed).reversed().thenComparing(DoctorMissed::doctorName));
        return new MissedReport(from, to, rows);
    }

    /** What was billed on invoices issued in the range and not voided. */
    @Transactional(readOnly = true)
    public RevenueReport revenue(LocalDate from, LocalDate to) {
        checkRange(from, to);
        RevenueRow row = invoices.revenue(List.of(InvoiceStatus.ISSUED, InvoiceStatus.PAID),
                clinicTime.startOfDay(from), clinicTime.startOfDay(to.plusDays(1)));
        return new RevenueReport(from, to, row.getInvoices(), money(row.getSubtotal()), money(row.getDiscounts()),
                money(row.getInsurance()), money(row.getPatientDue()));
    }

    private static BigDecimal money(BigDecimal amount) {
        return Money.of(amount);
    }

    private static void checkRange(LocalDate from, LocalDate to) {
        if (to.isBefore(from)) {
            throw ApiException.badRequest("to: must not be before from");
        }
        if (ChronoUnit.DAYS.between(from, to) >= MAX_RANGE_DAYS) {
            throw ApiException.badRequest("to: a report covers at most " + MAX_RANGE_DAYS + " days");
        }
    }
}
