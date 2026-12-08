package com.example.depot.service;

import java.time.Clock;
import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.Map;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.config.DepotProperties;
import com.example.depot.dto.OrderDtos.CheckoutRequest;
import com.example.depot.dto.OrderDtos.LineRequest;
import com.example.depot.dto.OrderDtos.OrderResponse;
import com.example.depot.dto.OrderDtos.ShipTo;
import com.example.depot.exception.ApiException;
import com.example.depot.model.Order;
import com.example.depot.model.OrderLine;
import com.example.depot.model.Product;
import com.example.depot.model.User;
import com.example.depot.repository.OrderRepository;
import com.example.depot.repository.ProductRepository;
import com.example.depot.repository.UserRepository;

/**
 * Placing an order: price it, check there is enough of everything, and hold the stock until the
 * customer pays or the hold runs out.
 */
@Service
public class CheckoutService {

    private final OrderRepository orders;
    private final ProductRepository products;
    private final UserRepository users;
    private final StockService stockService;
    private final OrderMapper mapper;
    private final DepotProperties properties;
    private final Clock clock;

    public CheckoutService(OrderRepository orders, ProductRepository products, UserRepository users,
            StockService stockService, OrderMapper mapper, DepotProperties properties, Clock clock) {
        this.orders = orders;
        this.products = products;
        this.users = users;
        this.stockService = stockService;
        this.mapper = mapper;
        this.properties = properties;
        this.clock = clock;
    }

    @Transactional
    public OrderResponse checkout(Long customerId, CheckoutRequest request) {
        Instant now = clock.instant();
        User customer = users.findById(customerId)
                .orElseThrow(() -> ApiException.unauthorized("authentication required"));
        ShipTo to = request.shipTo();
        Order order = new Order(customer, now, to.name().trim(), to.line1().trim(), to.city().trim(),
                to.postalCode().trim());

        for (Map.Entry<Long, Integer> wanted : merged(request).entrySet()) {
            Product product = products.findById(wanted.getKey())
                    .filter(Product::isActive)
                    .orElseThrow(() -> ApiException.badRequest("product " + wanted.getKey() + " is not for sale"));
            long available = stockService.available(product.getId());
            if (wanted.getValue() > available) {
                throw ApiException.conflict("not enough " + product.getSku() + " in stock: " + available + " left");
            }
            order.addLine(product, wanted.getValue(), product.getPriceCents());
        }

        int subtotal = order.getLines().stream().mapToInt(OrderLine::lineTotalCents).sum();
        order.setTotals(subtotal, shippingFor(subtotal));
        order.holdUntil(now.plus(properties.reservations().hold()));
        orders.saveAndFlush(order);
        order.assignNumber();
        for (OrderLine line : order.getLines()) {
            stockService.reserve(line, now);
        }
        return mapper.toResponse(order);
    }

    /** Shipping is free once the goods come to the threshold. */
    int shippingFor(int subtotalCents) {
        DepotProperties.Shipping shipping = properties.shipping();
        return subtotalCents >= shipping.freeFromCents() ? 0 : shipping.feeCents();
    }

    /** The quantities by product, in the order the products first appear. Two lines of one product add up. */
    private static Map<Long, Integer> merged(CheckoutRequest request) {
        Map<Long, Integer> wanted = new LinkedHashMap<>();
        for (LineRequest line : request.lines()) {
            wanted.merge(line.productId(), line.quantity(), Integer::sum);
        }
        return wanted;
    }
}
