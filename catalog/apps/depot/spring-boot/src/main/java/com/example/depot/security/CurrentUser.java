package com.example.depot.security;

import org.springframework.security.core.Authentication;
import org.springframework.security.core.context.SecurityContextHolder;
import org.springframework.stereotype.Component;

import com.example.depot.exception.ApiException;
import com.example.depot.model.Order;
import com.example.depot.model.Role;

/** The signed-in user of the current request. */
@Component
public class CurrentUser {

    public DepotPrincipal principal() {
        Authentication authentication = SecurityContextHolder.getContext().getAuthentication();
        if (authentication == null || !(authentication.getPrincipal() instanceof DepotPrincipal principal)) {
            throw ApiException.unauthorized("authentication required");
        }
        return principal;
    }

    public Long userId() {
        return principal().userId();
    }

    public Role role() {
        return principal().role();
    }

    public boolean isStaff() {
        return role().isStaff();
    }

    /** A manager or an admin. */
    public boolean isManager() {
        return role() == Role.MANAGER || role() == Role.ADMIN;
    }

    public boolean owns(Order order) {
        return role() == Role.CUSTOMER && order.getCustomer().getId().equals(userId());
    }

    /** 403 unless the signed-in user is a customer. */
    public Long customerId() {
        if (role() != Role.CUSTOMER) {
            throw ApiException.forbidden("only customers can do this");
        }
        return userId();
    }
}
