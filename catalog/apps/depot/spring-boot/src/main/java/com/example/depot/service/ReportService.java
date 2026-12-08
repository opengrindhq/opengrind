package com.example.depot.service;

import java.time.Instant;
import java.time.LocalDate;
import java.time.ZoneOffset;
import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.dto.ReportDtos.LowStockItem;
import com.example.depot.dto.ReportDtos.SalesReport;
import com.example.depot.exception.ApiException;
import com.example.depot.repository.OrderRepository;
import com.example.depot.repository.OrderRepository.Sales;
import com.example.depot.repository.RefundRepository;
import com.example.depot.repository.StockRepository;

/** Figures for the managers. */
@Service
public class ReportService {

    private final OrderRepository orders;
    private final RefundRepository refunds;
    private final StockRepository stock;

    public ReportService(OrderRepository orders, RefundRepository refunds, StockRepository stock) {
        this.orders = orders;
        this.refunds = refunds;
        this.stock = stock;
    }

    /**
     * Orders paid between two days (both included) and what they came to, less what was refunded
     * in those days, whichever orders the refunds were for.
     */
    @Transactional(readOnly = true)
    public SalesReport sales(LocalDate from, LocalDate to) {
        if (to.isBefore(from)) {
            throw ApiException.badRequest("to: must not be before from");
        }
        // Report days are UTC days: from the start of the first to the start of the day after the last.
        Instant[] range = {from.atStartOfDay(ZoneOffset.UTC).toInstant(),
            to.plusDays(1).atStartOfDay(ZoneOffset.UTC).toInstant()};
        Sales sales = orders.salesBetween(range[0], range[1]);
        long revenue = sales.getRevenueCents() == null ? 0 : sales.getRevenueCents();
        long refunded = refunds.totalBetween(range[0], range[1]);
        return new SalesReport(from, to, sales.getOrders(), revenue, refunded, revenue - refunded);
    }

    /** Products with no more than {@code threshold} left to sell, by SKU. */
    @Transactional(readOnly = true)
    public List<LowStockItem> lowStock(int threshold) {
        if (threshold < 0) {
            throw ApiException.badRequest("threshold: must be greater than or equal to 0");
        }
        return stock.findLowStock(threshold).stream()
                .map(row -> new LowStockItem(row.getProductId(), row.getSku(), row.getName(), row.getAvailable()))
                .toList();
    }
}
