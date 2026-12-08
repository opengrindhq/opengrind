def max_count(m: int, n: int, ops: list[list[int]]) -> int:
    min_r = ops[0][0]
    min_c = ops[0][1]
    for r, c in ops:
        if r < min_r:
            min_r = r
        if c < min_c:
            min_c = c
    return min_r * min_c
