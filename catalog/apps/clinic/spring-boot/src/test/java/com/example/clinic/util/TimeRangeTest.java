package com.example.clinic.util;

import static org.assertj.core.api.Assertions.assertThat;
import static org.assertj.core.api.Assertions.assertThatThrownBy;

import java.time.LocalDateTime;

import org.junit.jupiter.api.Test;

class TimeRangeTest {

    private static TimeRange at(String start, int minutes) {
        return TimeRange.of(LocalDateTime.parse(start), minutes);
    }

    @Test
    void rangesThatMeetDoNotOverlap() {
        assertThat(at("2027-03-16T09:00", 30).overlaps(at("2027-03-16T09:30", 30))).isFalse();
        assertThat(at("2027-03-16T09:30", 30).overlaps(at("2027-03-16T09:00", 30))).isFalse();
    }

    @Test
    void rangesThatShareAMinuteOverlap() {
        assertThat(at("2027-03-16T09:00", 30).overlaps(at("2027-03-16T09:29", 30))).isTrue();
        assertThat(at("2027-03-16T09:00", 60).overlaps(at("2027-03-16T09:15", 15))).isTrue();
    }

    @Test
    void containsIncludesBothEnds() {
        assertThat(at("2027-03-16T09:00", 60).contains(at("2027-03-16T09:30", 30))).isTrue();
        assertThat(at("2027-03-16T09:00", 60).contains(at("2027-03-16T09:45", 30))).isFalse();
    }

    @Test
    void anEmptyRangeIsRefused() {
        assertThatThrownBy(() -> at("2027-03-16T09:00", 0)).isInstanceOf(IllegalArgumentException.class);
    }
}
