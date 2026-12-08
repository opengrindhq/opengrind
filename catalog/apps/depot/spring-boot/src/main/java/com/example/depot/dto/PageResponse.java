package com.example.depot.dto;

import java.util.List;
import java.util.function.Function;

import org.springframework.data.domain.Page;

/** One page of a list. {@code page} counts from 1, as the request does. */
public record PageResponse<T>(int page, int size, long total, List<T> items) {

    public static <E, T> PageResponse<T> of(Page<E> page, Function<E, T> mapper) {
        return of(page, page.getContent().stream().map(mapper).toList());
    }

    public static <T> PageResponse<T> of(Page<?> page, List<T> items) {
        return new PageResponse<>(page.getNumber() + 1, page.getSize(), page.getTotalElements(), items);
    }
}
