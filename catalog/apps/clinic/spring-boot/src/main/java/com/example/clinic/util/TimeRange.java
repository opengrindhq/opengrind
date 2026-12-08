package com.example.clinic.util;

import java.time.Duration;
import java.time.LocalDateTime;
import java.util.Objects;

/**
 * A half-open range of local times: it contains its start and not its end, so two ranges
 * that meet at one instant (09:00-09:30 and 09:30-10:00) don't overlap.
 */
public record TimeRange(LocalDateTime start, LocalDateTime end) {

    public TimeRange {
        Objects.requireNonNull(start, "start");
        Objects.requireNonNull(end, "end");
        if (!end.isAfter(start)) {
            throw new IllegalArgumentException("a range must end after it starts: " + start + " - " + end);
        }
    }

    public static TimeRange of(LocalDateTime start, int minutes) {
        return new TimeRange(start, start.plusMinutes(minutes));
    }

    public boolean overlaps(TimeRange other) {
        return start.isBefore(other.end) && other.start.isBefore(end);
    }

    public boolean contains(TimeRange other) {
        return !other.start.isBefore(start) && !other.end.isAfter(end);
    }

    public Duration length() {
        return Duration.between(start, end);
    }
}
