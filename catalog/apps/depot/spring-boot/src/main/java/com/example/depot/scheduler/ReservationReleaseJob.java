package com.example.depot.scheduler;

import java.time.Clock;
import java.time.Instant;
import java.util.List;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.annotation.Scheduled;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.config.DepotProperties;
import com.example.depot.model.Order;
import com.example.depot.model.OrderStatus;
import com.example.depot.repository.OrderRepository;
import com.example.depot.repository.ReservationRepository;

/**
 * Expires unpaid orders whose hold has run out and puts their stock back on sale. Runs every
 * {@code depot.reservations.release-interval}; an admin can also run it at once. Tests switch the
 * timer off with {@code depot.reservations.release-enabled=false}.
 */
@Component
public class ReservationReleaseJob {

    private static final Logger log = LoggerFactory.getLogger(ReservationReleaseJob.class);

    private final OrderRepository orders;
    private final ReservationRepository reservations;
    private final DepotProperties properties;
    private final Clock clock;

    public ReservationReleaseJob(OrderRepository orders, ReservationRepository reservations,
            DepotProperties properties, Clock clock) {
        this.orders = orders;
        this.reservations = reservations;
        this.properties = properties;
        this.clock = clock;
    }

    @Scheduled(fixedDelayString = "${depot.reservations.release-interval:PT1M}")
    public void onTimer() {
        if (properties.reservations().releaseEnabled()) {
            releaseExpired();
        }
    }

    /** How many orders expired. */
    @Transactional
    public int releaseExpired() {
        Instant now = clock.instant();
        List<Order> expired = orders.findByStatus(OrderStatus.RESERVED).stream()
                .filter(o -> o.getReservedUntil() != null && !o.getReservedUntil().isAfter(now))
                .toList();
        for (Order order : expired) {
            reservations.findActiveForOrders(List.of(order.getId())).forEach(r -> r.release());
            order.expire();
        }
        if (!expired.isEmpty()) {
            log.info("released the stock of {} unpaid orders", expired.size());
        }
        return expired.size();
    }
}
