package com.example.clinic.model;

public enum Role {
    PATIENT,
    DOCTOR,
    ADMIN;

    /** The authority Spring Security checks with hasRole(...). */
    public String authority() {
        return "ROLE_" + name();
    }
}
