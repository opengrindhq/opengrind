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
import jakarta.persistence.Index;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OrderBy;
import jakarta.persistence.Table;

/**
 * A customer's order. Amounts are in cents and are fixed when the order is placed. The ship-to
 * address is copied onto the order, so a customer's later moves don't change where it went.
 */
@Entity
@Table(name = "orders", indexes = {
        @Index(name = "idx_order_customer", columnList = "customer_id, placedAt"),
        @Index(name = "idx_order_status", columnList = "status, placedAt")})
public class Order {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @Column(unique = true, length = 16)
    private String number;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "customer_id")
    private User customer;

    @Enumerated(EnumType.STRING)
    @Column(nullable = false, length = 16)
    private OrderStatus status = OrderStatus.RESERVED;

    @OneToMany(mappedBy = "order", cascade = CascadeType.ALL)
    @OrderBy("id")
    private List<OrderLine> lines = new ArrayList<>();

    @Column(nullable = false)
    private Instant placedAt;

    /** Until when the stock is held for an unpaid order; null once it is paid. */
    private Instant reservedUntil;

    private Instant paidAt;

    @Column(length = 64)
    private String paymentReference;

    private Instant cancelledAt;

    private Instant pickedAt;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "picked_by")
    private User pickedBy;

    private Instant shippedAt;

    @Column(length = 40)
    private String carrier;

    @Column(length = 64)
    private String trackingCode;

    @Column(nullable = false, length = 100)
    private String shipName;

    @Column(nullable = false, length = 120)
    private String shipLine1;

    @Column(nullable = false, length = 80)
    private String shipCity;

    @Column(nullable = false, length = 16)
    private String shipPostalCode;

    @Column(nullable = false)
    private int subtotalCents;

    @Column(nullable = false)
    private int shippingCents;

    @Column(nullable = false)
    private int totalCents;

    protected Order() {
    }

    public Order(User customer, Instant placedAt, String shipName, String shipLine1, String shipCity,
            String shipPostalCode) {
        this.customer = customer;
        this.placedAt = placedAt;
        this.shipName = shipName;
        this.shipLine1 = shipLine1;
        this.shipCity = shipCity;
        this.shipPostalCode = shipPostalCode;
    }

    public OrderLine addLine(Product product, int quantity, int unitPriceCents) {
        OrderLine line = new OrderLine(this, product, quantity, unitPriceCents);
        lines.add(line);
        return line;
    }

    public void setTotals(int subtotalCents, int shippingCents) {
        this.subtotalCents = subtotalCents;
        this.shippingCents = shippingCents;
        this.totalCents = subtotalCents + shippingCents;
    }

    public void assignNumber() {
        this.number = "D-" + (1000 + id);
    }

    public void holdUntil(Instant until) {
        this.reservedUntil = until;
    }

    public void markPaid(Instant at, String reference) {
        this.status = OrderStatus.PAID;
        this.paidAt = at;
        this.paymentReference = reference;
        this.reservedUntil = null;
    }

    public void cancel(Instant at) {
        this.status = OrderStatus.CANCELLED;
        this.cancelledAt = at;
        this.reservedUntil = null;
    }

    public void expire() {
        this.status = OrderStatus.EXPIRED;
        this.reservedUntil = null;
    }

    public void markPicked(Instant at, User picker) {
        this.status = OrderStatus.PICKED;
        this.pickedAt = at;
        this.pickedBy = picker;
    }

    public void markShipped(Instant at, String carrier, String trackingCode) {
        this.status = OrderStatus.SHIPPED;
        this.shippedAt = at;
        this.carrier = carrier;
        this.trackingCode = trackingCode;
    }

    public int itemCount() {
        return lines.stream().mapToInt(OrderLine::getQuantity).sum();
    }

    public Long getId() {
        return id;
    }

    public String getNumber() {
        return number;
    }

    public User getCustomer() {
        return customer;
    }

    public OrderStatus getStatus() {
        return status;
    }

    public List<OrderLine> getLines() {
        return lines;
    }

    public Instant getPlacedAt() {
        return placedAt;
    }

    public Instant getReservedUntil() {
        return reservedUntil;
    }

    public Instant getPaidAt() {
        return paidAt;
    }

    public String getPaymentReference() {
        return paymentReference;
    }

    public Instant getCancelledAt() {
        return cancelledAt;
    }

    public Instant getPickedAt() {
        return pickedAt;
    }

    public User getPickedBy() {
        return pickedBy;
    }

    public Instant getShippedAt() {
        return shippedAt;
    }

    public String getCarrier() {
        return carrier;
    }

    public String getTrackingCode() {
        return trackingCode;
    }

    public String getShipName() {
        return shipName;
    }

    public String getShipLine1() {
        return shipLine1;
    }

    public String getShipCity() {
        return shipCity;
    }

    public String getShipPostalCode() {
        return shipPostalCode;
    }

    public int getSubtotalCents() {
        return subtotalCents;
    }

    public int getShippingCents() {
        return shippingCents;
    }

    public int getTotalCents() {
        return totalCents;
    }
}
