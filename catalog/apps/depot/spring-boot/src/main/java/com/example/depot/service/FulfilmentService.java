package com.example.depot.service;

import java.time.Clock;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.dto.OrderDtos.OrderResponse;
import com.example.depot.dto.OrderDtos.Pick;
import com.example.depot.dto.OrderDtos.PickTicket;
import com.example.depot.dto.OrderDtos.ShipRequest;
import com.example.depot.exception.ApiException;
import com.example.depot.model.Order;
import com.example.depot.model.OrderStatus;
import com.example.depot.model.Reservation;
import com.example.depot.repository.OrderRepository;
import com.example.depot.repository.ReservationRepository;
import com.example.depot.repository.UserRepository;
import com.example.depot.security.CurrentUser;

/** The warehouse floor: what to pick, picking it, and sending it off. */
@Service
public class FulfilmentService {

    private final OrderRepository orders;
    private final ReservationRepository reservations;
    private final UserRepository users;
    private final OrderService orderService;
    private final OrderMapper mapper;
    private final CurrentUser currentUser;
    private final Clock clock;

    public FulfilmentService(OrderRepository orders, ReservationRepository reservations, UserRepository users,
            OrderService orderService, OrderMapper mapper, CurrentUser currentUser, Clock clock) {
        this.orders = orders;
        this.reservations = reservations;
        this.users = users;
        this.orderService = orderService;
        this.mapper = mapper;
        this.currentUser = currentUser;
        this.clock = clock;
    }

    /** Paid orders, the longest-waiting first, each with the shelves to pick from. */
    @Transactional(readOnly = true)
    public List<PickTicket> queue() {
        List<Order> paid = orders.findByStatusOrderByPaidAtAscIdAsc(OrderStatus.PAID);
        if (paid.isEmpty()) {
            return List.of();
        }
        Map<Long, List<Reservation>> held = reservations.findActiveForOrders(paid.stream().map(Order::getId).toList())
                .stream().collect(Collectors.groupingBy(r -> r.getOrderLine().getOrder().getId()));
        return paid.stream()
                .map(o -> new PickTicket(o.getId(), o.getNumber(), o.getCustomer().getFullName(), o.getPaidAt(),
                        held.getOrDefault(o.getId(), List.of()).stream()
                                .map(r -> new Pick(r.getOrderLine().getId(), r.getOrderLine().getProduct().getSku(),
                                        r.getOrderLine().getProduct().getName(), r.getStock().getLocation().getCode(),
                                        r.getQuantity()))
                                .toList()))
                .toList();
    }

    /** Takes a paid order's goods off their shelves. */
    @Transactional
    public OrderResponse pick(Long id) {
        Order order = orderService.find(id);
        if (order.getStatus() != OrderStatus.PAID) {
            throw ApiException.conflict("order " + order.getNumber() + " is " + order.getStatus()
                    + "; only a paid order can be picked");
        }
        reservations.findActiveForOrders(List.of(order.getId())).forEach(Reservation::fulfil);
        order.markPicked(clock.instant(), users.getReferenceById(currentUser.userId()));
        return mapper.toResponse(order);
    }

    @Transactional
    public OrderResponse ship(Long id, ShipRequest request) {
        Order order = orderService.find(id);
        if (order.getStatus() != OrderStatus.PICKED) {
            throw ApiException.conflict("order " + order.getNumber() + " is " + order.getStatus()
                    + "; only a picked order can be shipped");
        }
        order.markShipped(clock.instant(), request.carrier().trim(), request.trackingCode().trim());
        return mapper.toResponse(order);
    }
}
