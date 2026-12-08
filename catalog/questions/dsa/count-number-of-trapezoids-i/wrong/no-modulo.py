def count_trapezoids(points: list[list[int]]) -> int:
    # Wrong on purpose: the modulus is never applied.
    rows = {}
    for _, y in points:
        rows[y] = rows.get(y, 0) + 1
    total = 0
    seen = 0
    for c in rows.values():
        pairs = c * (c - 1) // 2
        total += pairs * seen
        seen += pairs
    return total
