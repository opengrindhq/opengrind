package com.example.clinic.security;

import com.example.clinic.model.Role;

/** Who a valid token belongs to. */
public record ClinicPrincipal(Long userId, Role role) {

    public boolean is(Role other) {
        return role == other;
    }
}
