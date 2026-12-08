package com.example.depot.service;

import java.time.Instant;
import java.util.List;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.dto.CatalogDtos.AdjustmentRequest;
import com.example.depot.dto.CatalogDtos.LocationResponse;
import com.example.depot.dto.CatalogDtos.StockResponse;
import com.example.depot.exception.ApiException;
import com.example.depot.model.Location;
import com.example.depot.model.OrderLine;
import com.example.depot.model.Product;
import com.example.depot.model.Reservation;
import com.example.depot.model.Stock;
import com.example.depot.repository.LocationRepository;
import com.example.depot.repository.ProductRepository;
import com.example.depot.repository.ReservationRepository;
import com.example.depot.repository.StockRepository;

/** The shelves: what is on them, what is held for orders, and corrections to the counts. */
@Service
public class StockService {

    private static final Logger log = LoggerFactory.getLogger(StockService.class);

    private final StockRepository stock;
    private final LocationRepository locations;
    private final ProductRepository products;
    private final ReservationRepository reservations;

    public StockService(StockRepository stock, LocationRepository locations, ProductRepository products,
            ReservationRepository reservations) {
        this.stock = stock;
        this.locations = locations;
        this.products = products;
        this.reservations = reservations;
    }

    @Transactional(readOnly = true)
    public List<LocationResponse> locations() {
        return locations.findAllByOrderByCode().stream()
                .map(l -> new LocationResponse(l.getId(), l.getCode(), l.getDescription()))
                .toList();
    }

    @Transactional(readOnly = true)
    public List<StockResponse> listing(Long productId) {
        return stock.findListing(productId).stream().map(StockService::toResponse).toList();
    }

    /** How many of a product can still be ordered. */
    public long available(Long productId) {
        return stock.availableFor(productId);
    }

    /**
     * Holds an order line's quantity on the product's shelves, in pick order: as much as each
     * shelf can spare, then the next shelf. The caller has checked that there is enough.
     */
    public void reserve(OrderLine line, Instant now) {
        int remaining = line.getQuantity();
        for (Stock shelf : stock.findShelves(line.getProduct().getId())) {
            if (remaining == 0) {
                break;
            }
            int take = Math.min(shelf.available(), remaining);
            if (take <= 0) {
                continue;
            }
            shelf.reserve(take);
            reservations.save(new Reservation(line, shelf, take, now));
            remaining -= take;
        }
        if (remaining > 0) {
            log.warn("order line {} is {} short on the shelves", line.getId(), remaining);
        }
    }

    /** Goods coming back in a state to be sold again go onto the product's first shelf. */
    public void restock(Product product, int quantity) {
        List<Stock> shelves = stock.findShelves(product.getId());
        Stock shelf = shelves.isEmpty()
                ? stock.save(new Stock(product, locations.findAllByOrderByCode().get(0), 0))
                : shelves.get(0);
        shelf.adjust(quantity);
    }

    @Transactional
    public StockResponse adjust(AdjustmentRequest request) {
        if (request.delta() == 0) {
            throw ApiException.badRequest("delta: must not be 0");
        }
        Product product = products.findById(request.productId())
                .orElseThrow(() -> ApiException.badRequest("productId: no product " + request.productId()));
        Location location = locations.findById(request.locationId())
                .orElseThrow(() -> ApiException.badRequest("locationId: no location " + request.locationId()));
        Stock shelf = stock.findByProductIdAndLocationId(product.getId(), location.getId())
                .orElseGet(() -> stock.save(new Stock(product, location, 0)));
        if (shelf.getOnHand() + request.delta() < shelf.getReserved()) {
            throw ApiException.conflict("only " + shelf.available() + " of " + product.getSku() + " on "
                    + location.getCode() + " are not held for orders");
        }
        shelf.adjust(request.delta());
        log.info("stock of {} on {} changed by {}: {}", product.getSku(), location.getCode(), request.delta(),
                request.reason());
        return toResponse(shelf);
    }

    private static StockResponse toResponse(Stock s) {
        return new StockResponse(s.getId(), s.getProduct().getId(), s.getProduct().getSku(),
                s.getLocation().getId(), s.getLocation().getCode(), s.getOnHand(), s.getReserved(), s.available());
    }
}
