package com.example.depot.config;

import java.time.Duration;
import java.time.Instant;

import org.springframework.boot.context.properties.ConfigurationProperties;

/**
 * Everything under {@code depot.*} in application.properties.
 */
@ConfigurationProperties(prefix = "depot")
public record DepotProperties(
        ClockSettings clock,
        Token token,
        Reservations reservations,
        Shipping shipping,
        Returns returns) {

    public DepotProperties {
        if (clock == null) {
            clock = new ClockSettings(null);
        }
        if (reservations == null) {
            reservations = new Reservations(Duration.ofMinutes(30), true, Duration.ofMinutes(1));
        }
        if (shipping == null) {
            shipping = new Shipping(495, 5000);
        }
        if (returns == null) {
            returns = new Returns(30);
        }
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
     * @param hold            how long an unpaid order keeps its stock
     * @param releaseEnabled  runs the job that releases expired holds
     * @param releaseInterval how often that job runs
     */
    public record Reservations(Duration hold, boolean releaseEnabled, Duration releaseInterval) {
    }

    /** Shipping costs {@code feeCents}, and nothing once the goods come to {@code freeFromCents}. */
    public record Shipping(int feeCents, int freeFromCents) {
    }

    /** @param windowDays how long after shipping a customer may send goods back */
    public record Returns(int windowDays) {
    }
}
