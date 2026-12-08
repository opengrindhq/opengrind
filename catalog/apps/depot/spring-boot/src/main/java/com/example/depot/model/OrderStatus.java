package com.example.depot.model;

/**
 * RESERVED: placed, stock held, waiting for payment until the hold runs out. PAID: waiting to be
 * picked. PICKED: on the packing bench. SHIPPED: gone. CANCELLED by the customer or the warehouse
 * before picking; EXPIRED when the hold ran out unpaid.
 */
public enum OrderStatus {
    RESERVED, PAID, PICKED, SHIPPED, CANCELLED, EXPIRED
}
