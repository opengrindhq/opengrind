package com.example.depot.model;

import java.time.Instant;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.CascadeType;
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
import jakarta.persistence.OneToMany;
import jakarta.persistence.OrderBy;
import jakarta.persistence.Table;

/**
 * A customer sending goods back. REQUESTED until the parcel reaches the warehouse; a manager then
 * receives it, which restocks what can be sold again and refunds it (REFUNDED), or rejects it
 * (REJECTED).
 */
@Entity
@Table(name = "returns")
public class ReturnRequest {

    public enum Status {
        REQUESTED, REFUNDED, REJECTED
    }

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "order_id")
    private Order order;

    @Enumerated(EnumType.STRING)
    @Column(nullable = false, length = 16)
    private Status status = Status.REQUESTED;

    @Column(nullable = false, length = 200)
    private String reason;

    @OneToMany(mappedBy = "returnRequest", cascade = CascadeType.ALL)
    @OrderBy("id")
    private List<ReturnLine> lines = new ArrayList<>();

    @Column(nullable = false)
    private Instant requestedAt;

    private Instant closedAt;

    @Column(length = 200)
    private String note;

    private Integer refundCents;

    protected ReturnRequest() {
    }

    public ReturnRequest(Order order, String reason, Instant requestedAt) {
        this.order = order;
        this.reason = reason;
        this.requestedAt = requestedAt;
    }

    public ReturnLine addLine(OrderLine orderLine, int quantity) {
        ReturnLine line = new ReturnLine(this, orderLine, quantity);
        lines.add(line);
        return line;
    }

    public void refunded(Instant at, int amountCents) {
        this.status = Status.REFUNDED;
        this.closedAt = at;
        this.refundCents = amountCents;
    }

    public void reject(Instant at, String note) {
        this.status = Status.REJECTED;
        this.closedAt = at;
        this.note = note;
    }

    public Long getId() {
        return id;
    }

    public Order getOrder() {
        return order;
    }

    public Status getStatus() {
        return status;
    }

    public String getReason() {
        return reason;
    }

    public List<ReturnLine> getLines() {
        return lines;
    }

    public Instant getRequestedAt() {
        return requestedAt;
    }

    public Instant getClosedAt() {
        return closedAt;
    }

    public String getNote() {
        return note;
    }

    public Integer getRefundCents() {
        return refundCents;
    }
}
