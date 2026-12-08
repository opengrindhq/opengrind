package com.example.depot.service;

import java.time.Clock;
import java.time.Instant;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.dto.OrderDtos.OrderResponse;
import com.example.depot.dto.OrderDtos.OrderSummary;
import com.example.depot.dto.OrderDtos.PayRequest;
import com.example.depot.dto.PageResponse;
import com.example.depot.exception.ApiException;
import com.example.depot.model.Order;
import com.example.depot.model.OrderLine;
import com.example.depot.model.OrderStatus;
import com.example.depot.model.Refund;
import com.example.depot.repository.OrderLineRepository;
import com.example.depot.repository.OrderRepository;
import com.example.depot.repository.RefundRepository;
import com.example.depot.repository.ReservationRepository;
import com.example.depot.security.CurrentUser;
import com.example.depot.util.Pages;

/** Reading orders, paying for them and cancelling them. */
@Service
public class OrderService {

    private static final Sort NEWEST_FIRST = Sort.by(Sort.Order.desc("placedAt"), Sort.Order.desc("id"));

    private final OrderRepository orders;
    private final OrderLineRepository orderLines;
    private final ReservationRepository reservations;
    private final RefundRepository refunds;
    private final OrderMapper mapper;
    private final CurrentUser currentUser;
    private final Clock clock;

    public OrderService(OrderRepository orders, OrderLineRepository orderLines, ReservationRepository reservations,
            RefundRepository refunds, OrderMapper mapper, CurrentUser currentUser, Clock clock) {
        this.orders = orders;
        this.orderLines = orderLines;
        this.reservations = reservations;
        this.refunds = refunds;
        this.mapper = mapper;
        this.currentUser = currentUser;
        this.clock = clock;
    }

    /** Every order, or those with one status, newest first. For the warehouse. */
    @Transactional(readOnly = true)
    public PageResponse<OrderSummary> list(OrderStatus status, int page, int size) {
        PageRequest request = Pages.of(page, size, NEWEST_FIRST);
        Page<Order> found = status == null ? orders.findAll(request) : orders.findByStatus(status, request);
        return summaries(found);
    }

    /** The signed-in customer's orders, newest first. */
    @Transactional(readOnly = true)
    public PageResponse<OrderSummary> mine(int page, int size) {
        Long customerId = currentUser.customerId();
        return summaries(orders.findByCustomerId(customerId, Pages.of(page, size, NEWEST_FIRST)));
    }

    @Transactional(readOnly = true)
    public OrderResponse get(Long id) {
        return mapper.toResponse(readable(id));
    }

    /** The customer pays while the hold lasts; the stock then stays held until the order is picked. */
    @Transactional
    public OrderResponse pay(Long id, PayRequest request) {
        Order order = find(id);
        if (!currentUser.owns(order)) {
            throw ApiException.forbidden("not your order");
        }
        if (order.getStatus() != OrderStatus.RESERVED) {
            throw ApiException.conflict("order " + order.getNumber() + " is " + order.getStatus()
                    + "; only a reserved order can be paid");
        }
        Instant now = clock.instant();
        if (!now.isBefore(order.getReservedUntil())) {
            throw ApiException.conflict("the hold on order " + order.getNumber() + " ran out at "
                    + order.getReservedUntil());
        }
        order.markPaid(now, request.paymentReference().trim());
        return mapper.toResponse(order);
    }

    /**
     * The customer or a manager cancels an order that hasn't been picked. Its stock goes back on
     * sale, and a paid order is refunded in full.
     */
    @Transactional
    public OrderResponse cancel(Long id) {
        Order order = find(id);
        if (!currentUser.owns(order) && !currentUser.isManager()) {
            throw ApiException.forbidden("not your order");
        }
        if (order.getStatus() != OrderStatus.RESERVED && order.getStatus() != OrderStatus.PAID) {
            throw ApiException.conflict("order " + order.getNumber() + " is " + order.getStatus()
                    + "; only a reserved or paid order can be cancelled");
        }
        Instant now = clock.instant();
        reservations.findActiveForOrders(List.of(order.getId())).forEach(r -> r.release());
        if (order.getStatus() == OrderStatus.PAID) {
            refunds.save(new Refund(order, null, order.getTotalCents(), now));
        }
        order.cancel(now);
        return mapper.toResponse(order);
    }

    Order find(Long id) {
        return orders.findWithCustomer(id).orElseThrow(() -> ApiException.notFound("order", id));
    }

    /** The order, if the signed-in user may read it: its customer, or anyone on the staff. */
    Order readable(Long id) {
        Order order = find(id);
        if (!currentUser.isStaff() && !currentUser.owns(order)) {
            throw ApiException.forbidden("not your order");
        }
        return order;
    }

    private PageResponse<OrderSummary> summaries(Page<Order> found) {
        List<Long> ids = found.getContent().stream().map(Order::getId).toList();
        Map<Long, List<OrderLine>> lines = ids.isEmpty() ? Map.of()
                : orderLines.findWithProductByOrderIds(ids).stream()
                        .collect(Collectors.groupingBy(l -> l.getOrder().getId()));
        return PageResponse.of(found, found.getContent().stream()
                .map(o -> mapper.toSummary(o, lines.getOrDefault(o.getId(), List.of())))
                .toList());
    }
}
