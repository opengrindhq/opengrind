package com.example.depot.util;

import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;

import com.example.depot.exception.ApiException;

/** Reading {@code page} and {@code size} from a request. The API counts pages from 1. */
public final class Pages {

    public static final int MAX_SIZE = 50;

    private Pages() {
    }

    public static PageRequest of(int page, int size, Sort sort) {
        if (page < 1) {
            throw ApiException.badRequest("page: must be greater than or equal to 1");
        }
        if (size < 1 || size > MAX_SIZE) {
            throw ApiException.badRequest("size: must be between 1 and " + MAX_SIZE);
        }
        return PageRequest.of(page - 1, size, sort);
    }
}
