def find_circle_num(is_connected: list[list[int]]) -> int:
    # Wrong on purpose: counts distinct rows, as if cities with the same links were the only provinces.
    return len({tuple(row) for row in is_connected})
