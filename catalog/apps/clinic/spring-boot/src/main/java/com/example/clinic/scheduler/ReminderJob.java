package com.example.clinic.scheduler;

import java.time.Clock;
import java.time.Instant;
import java.time.LocalDateTime;
import java.util.List;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.annotation.Scheduled;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.config.ClinicProperties;
import com.example.clinic.model.Appointment;
import com.example.clinic.model.AppointmentStatus;
import com.example.clinic.repository.AppointmentRepository;
import com.example.clinic.util.ClinicTime;

/**
 * Reminds patients of their visit a day ahead. "Sending" is a log line for now; the record of
 * it ({@code reminderSentAt}) is what keeps a patient from getting two.
 */
@Component
public class ReminderJob {

    private static final Logger log = LoggerFactory.getLogger(ReminderJob.class);

    private final AppointmentRepository appointments;
    private final ClinicTime clinicTime;
    private final Clock clock;
    private final ClinicProperties.Reminders settings;

    public ReminderJob(AppointmentRepository appointments, ClinicTime clinicTime, Clock clock,
            ClinicProperties properties) {
        this.appointments = appointments;
        this.clinicTime = clinicTime;
        this.clock = clock;
        this.settings = properties.reminders();
    }

    @Scheduled(fixedDelayString = "${clinic.reminders.interval:PT15M}", initialDelayString = "PT1M")
    public void run() {
        int sent = sendDueReminders();
        if (sent > 0) {
            log.info("sent {} appointment reminders", sent);
        }
    }

    /** Sends a reminder for every booked visit that starts within the lead time and has none yet. */
    @Transactional
    public int sendDueReminders() {
        LocalDateTime now = clinicTime.now();
        LocalDateTime horizon = now.plus(settings.leadTime());
        Instant sentAt = clock.instant();
        List<Appointment> booked = appointments.findByStatus(AppointmentStatus.BOOKED);
        int sent = 0;
        for (Appointment appointment : booked) {
            if (appointment.getReminderSentAt() != null) {
                continue;
            }
            if (appointment.getStartsAt().isBefore(now) || appointment.getStartsAt().isAfter(horizon)) {
                continue;
            }
            log.info("reminder: appointment {} with {} at {}", appointment.getId(),
                    appointment.getDoctor().getFullName(), appointment.getStartsAt());
            appointment.markReminderSent(sentAt);
            sent++;
        }
        return sent;
    }
}
