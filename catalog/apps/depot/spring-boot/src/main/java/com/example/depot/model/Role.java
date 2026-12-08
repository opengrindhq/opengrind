package com.example.depot.model;

/**
 * CUSTOMER shops; PICKER works the warehouse floor; MANAGER runs the warehouse (stock, returns,
 * reports); ADMIN manages accounts and can do everything a manager can.
 */
public enum Role {
    CUSTOMER, PICKER, MANAGER, ADMIN;

    public String authority() {
        return "ROLE_" + name();
    }

    public boolean isStaff() {
        return this != CUSTOMER;
    }
}
