def count_trapezoids(points: list[list[int]]) -> int:
    MOD = 1_000_000_007
    rows: dict[int, int] = {}
    for _, y in points:
        rows[y] = rows.get(y, 0) + 1
    total = 0
    seen = 0  # pairs of points on the rows already passed
    for c in rows.values():
        pairs = c * (c - 1) // 2
        total = (total + pairs * seen) % MOD
        seen += pairs
    return total
