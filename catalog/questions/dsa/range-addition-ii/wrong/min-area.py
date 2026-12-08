def max_count(m: int, n: int, ops: list[list[int]]) -> int:
    if not ops:
        return m * n
    return min(r * c for r, c in ops)
