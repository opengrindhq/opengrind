package com.example.depot.service;

import java.util.List;

import org.springframework.stereotype.Component;

import com.example.depot.dto.OrderDtos.LineResponse;
import com.example.depot.dto.OrderDtos.OrderResponse;
import com.example.depot.dto.OrderDtos.OrderSummary;
import com.example.depot.dto.OrderDtos.ShipTo;
import com.example.depot.dto.OrderDtos.SummaryLine;
import com.example.depot.model.Order;
import com.example.depot.model.OrderLine;

/** Orders as the API shows them. */
@Component
public class OrderMapper {

    public OrderResponse toResponse(Order order) {
        List<LineResponse> lines = order.getLines().stream()
                .map(l -> new LineResponse(l.getId(), l.getProduct().getId(), l.getProduct().getSku(),
                        l.getProduct().getName(), l.getQuantity(), l.getUnitPriceCents(), l.lineTotalCents()))
                .toList();
        return new OrderResponse(order.getId(), order.getNumber(), order.getStatus(), order.getCustomer().getId(),
                order.getCustomer().getFullName(), order.getPlacedAt(), order.getReservedUntil(), order.getPaidAt(),
                order.getCancelledAt(), order.getPickedAt(), order.getShippedAt(), order.getCarrier(),
                order.getTrackingCode(),
                new ShipTo(order.getShipName(), order.getShipLine1(), order.getShipCity(), order.getShipPostalCode()),
                lines, order.getSubtotalCents(), order.getShippingCents(), order.getTotalCents());
    }

    /** An order in a list, built from the order and its lines. */
    public OrderSummary toSummary(Order order, List<OrderLine> lines) {
        int itemCount = lines.stream().mapToInt(OrderLine::getQuantity).sum();
        List<SummaryLine> summaryLines = lines.stream()
                .map(l -> new SummaryLine(l.getProduct().getSku(), l.getQuantity()))
                .toList();
        return new OrderSummary(order.getId(), order.getNumber(), order.getStatus(),
                order.getCustomer().getFullName(), order.getPlacedAt(), itemCount, order.getTotalCents(),
                summaryLines);
    }
}
