package com.example.depot.repository;

import java.time.Instant;
import java.util.List;
import java.util.Optional;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.jpa.repository.EntityGraph;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.Order;
import com.example.depot.model.OrderStatus;

public interface OrderRepository extends JpaRepository<Order, Long> {

    @EntityGraph(attributePaths = "customer")
    @Query("select o from Order o where o.id = :id")
    Optional<Order> findWithCustomer(Long id);

    @Override
    @EntityGraph(attributePaths = "customer")
    Page<Order> findAll(Pageable pageable);

    @EntityGraph(attributePaths = "customer")
    Page<Order> findByStatus(OrderStatus status, Pageable pageable);

    @EntityGraph(attributePaths = "customer")
    Page<Order> findByCustomerId(Long customerId, Pageable pageable);

    /** Paid orders waiting to be picked, the longest-waiting first. */
    @EntityGraph(attributePaths = "customer")
    List<Order> findByStatusOrderByPaidAtAscIdAsc(OrderStatus status);

    List<Order> findByStatus(OrderStatus status);

    interface Sales {
        long getOrders();

        Long getRevenueCents();
    }

    /** Orders paid in [from, to), whatever happened to them since, and what they came to. */
    @Query("select count(o) as orders, sum(o.totalCents) as revenueCents from Order o "
            + "where o.paidAt >= :from and o.paidAt < :to")
    Sales salesBetween(Instant from, Instant to);
}
