package com.example.depot.security;

import com.example.depot.model.Role;

/** Who a valid token belongs to. */
public record DepotPrincipal(Long userId, Role role) {
}
