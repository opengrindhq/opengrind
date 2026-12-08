package com.example.clinic.util;

import java.time.Clock;
import java.time.Instant;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.ZoneId;

import org.springframework.stereotype.Component;

import com.example.clinic.config.ClinicProperties;

/**
 * The clinic's wall clock. Appointments are stored and shown in the clinic's local time;
 * timestamps (created, cancelled, paid) are stored as instants.
 */
@Component
public class ClinicTime {

    private final Clock clock;
    private final ZoneId zone;

    public ClinicTime(Clock clock, ClinicProperties properties) {
        this.clock = clock;
        this.zone = properties.zoneId();
    }

    public ZoneId zone() {
        return zone;
    }

    public LocalDateTime now() {
        return LocalDateTime.ofInstant(clock.instant(), zone);
    }

    public LocalDate today() {
        return now().toLocalDate();
    }

    public Instant toInstant(LocalDateTime local) {
        return local.atZone(zone).toInstant();
    }

    public LocalDateTime toLocal(Instant instant) {
        return LocalDateTime.ofInstant(instant, zone);
    }

    /** The first instant of a local day in the clinic. */
    public Instant startOfDay(LocalDate date) {
        return date.atStartOfDay(zone).toInstant();
    }
}
