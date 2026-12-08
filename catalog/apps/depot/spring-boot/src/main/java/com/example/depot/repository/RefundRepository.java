package com.example.depot.repository;

import java.time.Instant;
import java.util.List;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.Refund;

public interface RefundRepository extends JpaRepository<Refund, Long> {

    List<Refund> findByOrderIdOrderById(Long orderId);

    @Query("select coalesce(sum(r.amountCents), 0) from Refund r where r.createdAt >= :from and r.createdAt < :to")
    long totalBetween(Instant from, Instant to);
}
