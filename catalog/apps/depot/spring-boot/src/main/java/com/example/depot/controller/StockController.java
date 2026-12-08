package com.example.depot.controller;

import java.util.List;

import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;

import com.example.depot.dto.CatalogDtos.AdjustmentRequest;
import com.example.depot.dto.CatalogDtos.LocationResponse;
import com.example.depot.dto.CatalogDtos.StockResponse;
import com.example.depot.service.StockService;

import jakarta.validation.Valid;

@RestController
@RequestMapping("/api")
public class StockController {

    private final StockService stockService;

    public StockController(StockService stockService) {
        this.stockService = stockService;
    }

    @GetMapping("/locations")
    public List<LocationResponse> locations() {
        return stockService.locations();
    }

    @GetMapping("/stock")
    public List<StockResponse> stock(@RequestParam(required = false) Long productId) {
        return stockService.listing(productId);
    }

    @PostMapping("/stock/adjustments")
    @ResponseStatus(HttpStatus.CREATED)
    public StockResponse adjust(@Valid @RequestBody AdjustmentRequest request) {
        return stockService.adjust(request);
    }
}
