def max_count(m: int, n: int, ops: list[list[int]]) -> int:
    min_r = m
    min_c = n
    # A cell is in every operation when its row number is less than every a and its column number less than every b.
    for a, b in ops:
        if a < min_r:
            min_r = a
        if b < min_c:
            min_c = b
    return min_r * min_c
