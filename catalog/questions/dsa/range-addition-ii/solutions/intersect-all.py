def max_count(m: int, n: int, ops: list[list[int]]) -> int:
    min_r = m
    min_c = n
    for r, c in ops:
        if r < min_r:
            min_r = r
        if c < min_c:
            min_c = c
    return min_r * min_c
