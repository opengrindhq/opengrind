package com.example.clinic.config;

import java.math.BigDecimal;
import java.time.Duration;
import java.time.Instant;
import java.time.ZoneId;

import org.springframework.boot.context.properties.ConfigurationProperties;

/**
 * Everything under {@code clinic.*} in application.properties.
 */
@ConfigurationProperties(prefix = "clinic")
public record ClinicProperties(
        String zone,
        ClockSettings clock,
        Token token,
        Booking booking,
        BigDecimal noShowFee,
        Reminders reminders) {

    public ClinicProperties {
        if (zone == null || zone.isBlank()) {
            zone = "UTC";
        }
        if (clock == null) {
            clock = new ClockSettings(null);
        }
        if (booking == null) {
            booking = new Booking(60, 24);
        }
        if (noShowFee == null) {
            noShowFee = BigDecimal.ZERO;
        }
        if (reminders == null) {
            reminders = new Reminders(true, Duration.ofHours(24), Duration.ofMinutes(15));
        }
    }

    public ZoneId zoneId() {
        return ZoneId.of(zone);
    }

    /** A fixed instant for demos and tests; blank means the real clock. */
    public record ClockSettings(String fixedInstant) {

        public Instant fixedInstantOrNull() {
            return fixedInstant == null || fixedInstant.isBlank() ? null : Instant.parse(fixedInstant.trim());
        }
    }

    public record Token(String secret, Duration ttl) {
    }

    /**
     * @param windowDays      how far ahead a patient may book
     * @param lateCancelHours a cancellation closer than this to the start counts as late
     */
    public record Booking(int windowDays, int lateCancelHours) {
    }

    public record Reminders(boolean enabled, Duration leadTime, Duration interval) {
    }
}
