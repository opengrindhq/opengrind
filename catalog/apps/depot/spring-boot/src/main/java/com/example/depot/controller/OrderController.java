package com.example.depot.controller;

import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;

import com.example.depot.dto.OrderDtos.CheckoutRequest;
import com.example.depot.dto.OrderDtos.OrderResponse;
import com.example.depot.dto.OrderDtos.OrderSummary;
import com.example.depot.dto.OrderDtos.PayRequest;
import com.example.depot.dto.PageResponse;
import com.example.depot.model.OrderStatus;
import com.example.depot.security.CurrentUser;
import com.example.depot.service.CheckoutService;
import com.example.depot.service.OrderService;

import jakarta.validation.Valid;

@RestController
@RequestMapping("/api/orders")
public class OrderController {

    private final CheckoutService checkoutService;
    private final OrderService orderService;
    private final CurrentUser currentUser;

    public OrderController(CheckoutService checkoutService, OrderService orderService, CurrentUser currentUser) {
        this.checkoutService = checkoutService;
        this.orderService = orderService;
        this.currentUser = currentUser;
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    public OrderResponse checkout(@Valid @RequestBody CheckoutRequest request) {
        return checkoutService.checkout(currentUser.customerId(), request);
    }

    @GetMapping
    public PageResponse<OrderSummary> list(@RequestParam(required = false) OrderStatus status,
            @RequestParam(defaultValue = "1") int page, @RequestParam(defaultValue = "20") int size) {
        return orderService.list(status, page, size);
    }

    @GetMapping("/mine")
    public PageResponse<OrderSummary> mine(@RequestParam(defaultValue = "1") int page,
            @RequestParam(defaultValue = "10") int size) {
        return orderService.mine(page, size);
    }

    @GetMapping("/{id}")
    public OrderResponse get(@PathVariable Long id) {
        return orderService.get(id);
    }

    @PostMapping("/{id}/pay")
    public OrderResponse pay(@PathVariable Long id, @Valid @RequestBody PayRequest request) {
        return orderService.pay(id, request);
    }

    @PostMapping("/{id}/cancel")
    public OrderResponse cancel(@PathVariable Long id) {
        return orderService.cancel(id);
    }
}
