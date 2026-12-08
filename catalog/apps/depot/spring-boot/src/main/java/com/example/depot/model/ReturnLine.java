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

/** Some units of one order line coming back. {@code resellable} is set when the parcel is received. */
@Entity
@Table(name = "return_lines")
public class ReturnLine {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "return_id")
    private ReturnRequest returnRequest;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "order_line_id")
    private OrderLine orderLine;

    @Column(nullable = false)
    private int quantity;

    private Boolean resellable;

    protected ReturnLine() {
    }

    ReturnLine(ReturnRequest returnRequest, OrderLine orderLine, int quantity) {
        this.returnRequest = returnRequest;
        this.orderLine = orderLine;
        this.quantity = quantity;
    }

    public void inspected(boolean resellable) {
        this.resellable = resellable;
    }

    public Long getId() {
        return id;
    }

    public ReturnRequest getReturnRequest() {
        return returnRequest;
    }

    public OrderLine getOrderLine() {
        return orderLine;
    }

    public int getQuantity() {
        return quantity;
    }

    public Boolean getResellable() {
        return resellable;
    }
}
