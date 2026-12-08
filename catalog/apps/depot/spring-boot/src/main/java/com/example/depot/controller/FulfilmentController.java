package com.example.depot.controller;

import java.util.List;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import com.example.depot.dto.OrderDtos.OrderResponse;
import com.example.depot.dto.OrderDtos.PickTicket;
import com.example.depot.dto.OrderDtos.ShipRequest;
import com.example.depot.service.FulfilmentService;

import jakarta.validation.Valid;

/** The warehouse floor. Every path here is for pickers, managers and admins (see SecurityConfig). */
@RestController
@RequestMapping("/api")
public class FulfilmentController {

    private final FulfilmentService fulfilmentService;

    public FulfilmentController(FulfilmentService fulfilmentService) {
        this.fulfilmentService = fulfilmentService;
    }

    @GetMapping("/picking/queue")
    public List<PickTicket> queue() {
        return fulfilmentService.queue();
    }

    @PostMapping("/orders/{id}/pick")
    public OrderResponse pick(@PathVariable Long id) {
        return fulfilmentService.pick(id);
    }

    @PostMapping("/orders/{id}/ship")
    public OrderResponse ship(@PathVariable Long id, @Valid @RequestBody ShipRequest request) {
        return fulfilmentService.ship(id, request);
    }
}
