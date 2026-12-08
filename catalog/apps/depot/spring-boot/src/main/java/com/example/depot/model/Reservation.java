package com.example.depot.model;

import java.time.Instant;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * Part of an order line held on one shelf. A line that one shelf can't cover has a reservation
 * on each shelf it takes from. While it is ACTIVE its quantity is counted in the shelf's
 * {@code reserved}; picking makes it FULFILLED, and a cancelled or expired order RELEASED.
 */
@Entity
@Table(name = "reservations")
public class Reservation {

    public enum Status {
        ACTIVE, FULFILLED, RELEASED
    }

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "order_line_id")
    private OrderLine orderLine;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "stock_id")
    private Stock stock;

    @Column(nullable = false)
    private int quantity;

    @Enumerated(EnumType.STRING)
    @Column(nullable = false, length = 16)
    private Status status = Status.ACTIVE;

    @Column(nullable = false)
    private Instant createdAt;

    protected Reservation() {
    }

    public Reservation(OrderLine orderLine, Stock stock, int quantity, Instant createdAt) {
        this.orderLine = orderLine;
        this.stock = stock;
        this.quantity = quantity;
        this.createdAt = createdAt;
    }

    public void release() {
        if (status == Status.ACTIVE) {
            stock.release(quantity);
            status = Status.RELEASED;
        }
    }

    public void fulfil() {
        if (status == Status.ACTIVE) {
            stock.pick(quantity);
            status = Status.FULFILLED;
        }
    }

    public Long getId() {
        return id;
    }

    public OrderLine getOrderLine() {
        return orderLine;
    }

    public Stock getStock() {
        return stock;
    }

    public int getQuantity() {
        return quantity;
    }

    public Status getStatus() {
        return status;
    }

    public Instant getCreatedAt() {
        return createdAt;
    }
}
