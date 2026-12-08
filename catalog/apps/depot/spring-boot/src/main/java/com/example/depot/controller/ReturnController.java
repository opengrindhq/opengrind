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

import com.example.depot.dto.PageResponse;
import com.example.depot.dto.ReturnDtos.NewReturnRequest;
import com.example.depot.dto.ReturnDtos.ReceiveRequest;
import com.example.depot.dto.ReturnDtos.RejectRequest;
import com.example.depot.dto.ReturnDtos.ReturnResponse;
import com.example.depot.dto.ReturnDtos.ReturnSummary;
import com.example.depot.model.ReturnRequest;
import com.example.depot.service.ReturnService;

import jakarta.validation.Valid;

@RestController
@RequestMapping("/api/returns")
public class ReturnController {

    private final ReturnService returnService;

    public ReturnController(ReturnService returnService) {
        this.returnService = returnService;
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    public ReturnResponse request(@Valid @RequestBody NewReturnRequest request) {
        return returnService.request(request);
    }

    @GetMapping
    public PageResponse<ReturnSummary> list(@RequestParam(required = false) ReturnRequest.Status status,
            @RequestParam(defaultValue = "1") int page, @RequestParam(defaultValue = "20") int size) {
        return returnService.list(status, page, size);
    }

    @GetMapping("/{id}")
    public ReturnResponse get(@PathVariable Long id) {
        return returnService.get(id);
    }

    @PostMapping("/{id}/receive")
    public ReturnResponse receive(@PathVariable Long id, @Valid @RequestBody(required = false) ReceiveRequest request) {
        return returnService.receive(id, request);
    }

    @PostMapping("/{id}/reject")
    public ReturnResponse reject(@PathVariable Long id, @Valid @RequestBody RejectRequest request) {
        return returnService.reject(id, request);
    }
}
