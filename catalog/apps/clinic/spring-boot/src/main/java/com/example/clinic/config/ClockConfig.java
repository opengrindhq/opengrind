package com.example.clinic.config;

import java.time.Clock;
import java.time.Instant;
import java.time.ZoneOffset;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * The one clock the application reads. It is always in UTC: code that needs the clinic's
 * local date or time goes through {@link com.example.clinic.util.ClinicTime}.
 */
@Configuration
public class ClockConfig {

    @Bean
    public Clock clock(ClinicProperties properties) {
        Instant fixed = properties.clock().fixedInstantOrNull();
        return fixed != null ? Clock.fixed(fixed, ZoneOffset.UTC) : Clock.systemUTC();
    }
}
