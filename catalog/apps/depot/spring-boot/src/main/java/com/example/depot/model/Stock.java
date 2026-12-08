package com.example.depot.model;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

/**
 * How many of one product sit on one shelf. {@code onHand} is what is physically there;
 * {@code reserved} is the part of it held for orders that haven't been picked yet. What can still
 * be sold is the difference.
 */
@Entity
@Table(name = "stock", uniqueConstraints = @UniqueConstraint(columnNames = {"product_id", "location_id"}))
public class Stock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "product_id")
    private Product product;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "location_id")
    private Location location;

    @Column(nullable = false)
    private int onHand;

    @Column(nullable = false)
    private int reserved;

    protected Stock() {
    }

    public Stock(Product product, Location location, int onHand) {
        this.product = product;
        this.location = location;
        this.onHand = onHand;
    }

    public Long getId() {
        return id;
    }

    public Product getProduct() {
        return product;
    }

    public Location getLocation() {
        return location;
    }

    public int getOnHand() {
        return onHand;
    }

    public int getReserved() {
        return reserved;
    }

    public int available() {
        return onHand - reserved;
    }

    public void reserve(int quantity) {
        reserved += quantity;
    }

    public void release(int quantity) {
        reserved = Math.max(0, reserved - quantity);
    }

    /** The goods leave the shelf: they were reserved, and now they are gone. */
    public void pick(int quantity) {
        onHand -= quantity;
        reserved -= quantity;
    }

    public void adjust(int delta) {
        onHand += delta;
    }
}
