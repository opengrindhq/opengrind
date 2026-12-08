package com.example.depot.config;

import java.time.Clock;
import java.time.Instant;
import java.time.ZoneOffset;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * The one clock the application reads, always in UTC. The depot works in UTC throughout: every
 * timestamp in the API is a UTC instant and every report day is a UTC day.
 */
@Configuration
public class ClockConfig {

    @Bean
    public Clock clock(DepotProperties properties) {
        Instant fixed = properties.clock().fixedInstantOrNull();
        return fixed != null ? Clock.fixed(fixed, ZoneOffset.UTC) : Clock.systemUTC();
    }
}
