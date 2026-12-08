package com.example.depot.service;

import java.time.Clock;
import java.time.Instant;
import java.time.ZoneOffset;
import java.time.temporal.ChronoUnit;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.function.Function;
import java.util.stream.Collectors;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.config.DepotProperties;
import com.example.depot.dto.PageResponse;
import com.example.depot.dto.ReturnDtos.Inspection;
import com.example.depot.dto.ReturnDtos.NewReturnRequest;
import com.example.depot.dto.ReturnDtos.ReceiveRequest;
import com.example.depot.dto.ReturnDtos.RejectRequest;
import com.example.depot.dto.ReturnDtos.ReturnLineRequest;
import com.example.depot.dto.ReturnDtos.ReturnLineResponse;
import com.example.depot.dto.ReturnDtos.ReturnResponse;
import com.example.depot.dto.ReturnDtos.ReturnSummary;
import com.example.depot.exception.ApiException;
import com.example.depot.model.Order;
import com.example.depot.model.OrderLine;
import com.example.depot.model.OrderStatus;
import com.example.depot.model.Refund;
import com.example.depot.model.ReturnLine;
import com.example.depot.model.ReturnRequest;
import com.example.depot.repository.RefundRepository;
import com.example.depot.repository.ReturnRequestRepository;
import com.example.depot.security.CurrentUser;
import com.example.depot.util.Pages;

/**
 * Customers sending goods back, and the warehouse receiving them: what can be sold again goes
 * back on a shelf, and the customer gets back what they paid for what they returned.
 */
@Service
public class ReturnService {

    private final ReturnRequestRepository returns;
    private final RefundRepository refunds;
    private final OrderService orderService;
    private final StockService stockService;
    private final CurrentUser currentUser;
    private final DepotProperties properties;
    private final Clock clock;

    public ReturnService(ReturnRequestRepository returns, RefundRepository refunds, OrderService orderService,
            StockService stockService, CurrentUser currentUser, DepotProperties properties, Clock clock) {
        this.returns = returns;
        this.refunds = refunds;
        this.orderService = orderService;
        this.stockService = stockService;
        this.currentUser = currentUser;
        this.properties = properties;
        this.clock = clock;
    }

    /**
     * A customer asks to send back some units of a shipped order, within the return window. A unit
     * already on its way back or refunded can't be returned again.
     */
    @Transactional
    public ReturnResponse request(NewReturnRequest request) {
        Order order = orderService.find(request.orderId());
        if (!currentUser.owns(order)) {
            throw ApiException.forbidden("not your order");
        }
        if (order.getStatus() != OrderStatus.SHIPPED) {
            throw ApiException.conflict("order " + order.getNumber() + " is " + order.getStatus()
                    + "; only a shipped order can be returned");
        }
        Instant now = clock.instant();
        Instant windowEnds = order.getShippedAt().plus(properties.returns().windowDays(), ChronoUnit.DAYS);
        if (now.isAfter(windowEnds)) {
            throw ApiException.conflict("the return window for order " + order.getNumber() + " closed on "
                    + windowEnds.atZone(ZoneOffset.UTC).toLocalDate());
        }
        Map<Long, OrderLine> onOrder = order.getLines().stream()
                .collect(Collectors.toMap(OrderLine::getId, Function.identity()));
        Map<Long, Integer> wanted = new LinkedHashMap<>();
        for (int i = 0; i < request.lines().size(); i++) {
            ReturnLineRequest line = request.lines().get(i);
            if (!onOrder.containsKey(line.lineId())) {
                throw ApiException.badRequest("lines[" + i + "].lineId: line " + line.lineId() + " is not on order "
                        + order.getNumber());
            }
            wanted.merge(line.lineId(), line.quantity(), Integer::sum);
        }
        ReturnRequest created = new ReturnRequest(order, request.reason().trim(), now);
        for (Map.Entry<Long, Integer> entry : wanted.entrySet()) {
            OrderLine line = onOrder.get(entry.getKey());
            long left = line.getQuantity() - returns.alreadyReturned(line.getId());
            if (entry.getValue() > left) {
                throw ApiException.conflict("only " + left + " of " + line.getProduct().getSku()
                        + " on order " + order.getNumber() + " can still be returned");
            }
            created.addLine(line, entry.getValue());
        }
        return toResponse(returns.save(created));
    }

    /** Returns for the managers, newest first, optionally only those with one status. */
    @Transactional(readOnly = true)
    public PageResponse<ReturnSummary> list(ReturnRequest.Status status, int page, int size) {
        PageRequest request = Pages.of(page, size, Sort.by(Sort.Order.desc("requestedAt"), Sort.Order.desc("id")));
        Page<ReturnRequest> found = status == null ? returns.findAll(request) : returns.findByStatus(status, request);
        return PageResponse.of(found, r -> new ReturnSummary(r.getId(), r.getOrder().getId(),
                r.getOrder().getNumber(), r.getStatus(), r.getReason(), r.getRequestedAt(), r.getRefundCents()));
    }

    @Transactional(readOnly = true)
    public ReturnResponse get(Long id) {
        ReturnRequest found = find(id);
        if (!currentUser.isManager() && !currentUser.owns(found.getOrder())) {
            throw ApiException.forbidden("not your return");
        }
        return toResponse(found);
    }

    /**
     * The parcel has arrived. Each line is restocked unless it was found unfit to sell, and the
     * customer is refunded for every unit, fit or not. Shipping is refunded too once every unit of
     * the order has come back.
     */
    @Transactional
    public ReturnResponse receive(Long id, ReceiveRequest request) {
        ReturnRequest found = find(id);
        requireRequested(found);
        Map<Long, Boolean> resellable = new HashMap<>();
        List<Inspection> inspections = request == null || request.lines() == null ? List.of() : request.lines();
        for (int i = 0; i < inspections.size(); i++) {
            Inspection inspection = inspections.get(i);
            boolean onReturn = found.getLines().stream()
                    .anyMatch(l -> l.getOrderLine().getId().equals(inspection.lineId()));
            if (!onReturn) {
                throw ApiException.badRequest("lines[" + i + "].lineId: line " + inspection.lineId()
                        + " is not on return " + found.getId());
            }
            resellable.put(inspection.lineId(), inspection.resellable());
        }

        int refund = 0;
        for (ReturnLine line : found.getLines()) {
            OrderLine ordered = line.getOrderLine();
            boolean fit = resellable.getOrDefault(ordered.getId(), true);
            line.inspected(fit);
            if (fit) {
                stockService.restock(ordered.getProduct(), line.getQuantity());
            }
            refund += line.getQuantity() * ordered.getUnitPriceCents();
        }
        Order order = found.getOrder();
        if (everyUnitBack(order, found)) {
            refund += order.getShippingCents();
        }
        Instant now = clock.instant();
        refunds.save(new Refund(order, found, refund, now));
        found.refunded(now, refund);
        return toResponse(found);
    }

    /** A manager turns a return down; its units may then be returned again. */
    @Transactional
    public ReturnResponse reject(Long id, RejectRequest request) {
        ReturnRequest found = find(id);
        requireRequested(found);
        found.reject(clock.instant(), request.note().trim());
        return toResponse(found);
    }

    /** Whether, with this return, every unit of the order has been refunded. */
    private boolean everyUnitBack(Order order, ReturnRequest receiving) {
        Map<Long, Integer> back = new HashMap<>();
        for (ReturnRequest r : returns.findByOrderId(order.getId())) {
            if (r.getStatus() == ReturnRequest.Status.REFUNDED || r.getId().equals(receiving.getId())) {
                for (ReturnLine l : r.getLines()) {
                    back.merge(l.getOrderLine().getId(), l.getQuantity(), Integer::sum);
                }
            }
        }
        return order.getLines().stream().allMatch(l -> back.getOrDefault(l.getId(), 0) >= l.getQuantity());
    }

    private ReturnRequest find(Long id) {
        return returns.findById(id).orElseThrow(() -> ApiException.notFound("return", id));
    }

    private static void requireRequested(ReturnRequest found) {
        if (found.getStatus() != ReturnRequest.Status.REQUESTED) {
            throw ApiException.conflict("return " + found.getId() + " is already " + found.getStatus());
        }
    }

    private static ReturnResponse toResponse(ReturnRequest r) {
        List<ReturnLineResponse> lines = r.getLines().stream()
                .map(l -> new ReturnLineResponse(l.getOrderLine().getId(), l.getOrderLine().getProduct().getSku(),
                        l.getQuantity(), l.getOrderLine().getUnitPriceCents(), l.getResellable()))
                .toList();
        return new ReturnResponse(r.getId(), r.getOrder().getId(), r.getOrder().getNumber(), r.getStatus(),
                r.getReason(), r.getRequestedAt(), r.getClosedAt(), r.getNote(), r.getRefundCents(), lines);
    }
}
