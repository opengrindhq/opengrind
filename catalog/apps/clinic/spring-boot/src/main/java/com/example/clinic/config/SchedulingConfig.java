package com.example.clinic.config;

import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.context.annotation.Configuration;
import org.springframework.scheduling.annotation.EnableScheduling;

/**
 * Turns on the scheduled jobs. Tests switch it off with {@code clinic.reminders.enabled=false}
 * so that nothing writes to the database behind their back.
 */
@Configuration
@EnableScheduling
@ConditionalOnProperty(name = "clinic.reminders.enabled", havingValue = "true", matchIfMissing = true)
public class SchedulingConfig {
}
