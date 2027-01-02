def line_intersection(a: list[int], b: list[int], p: list[int], q: list[int]) -> list[float]:
    abx, aby = b[0] - a[0], b[1] - a[1]
    if p[0] == q[0]:
        # PQ goes straight up, so it has no single height at an x. Read AB's height there.
        if abx == 0:
            return [-1.0, -1.0]
        return [float(p[0]), a[1] + aby * (p[0] - a[0]) / abx]
    gap_a = pq_above(a[0], a[1], p, q)
    gap_b = pq_above(b[0], b[1], p, q)
    closes = gap_a - gap_b
    if closes == 0:
        return [-1.0, -1.0]
    steps = gap_a / closes
    x, y = a[0] + steps * abx, a[1] + steps * aby
    return [x, y]


def pq_above(x: int, y: int, p: list[int], q: list[int]) -> float:
    """How far line PQ is above the point (x, y). Below zero when PQ is under it."""
    return ((p[1] - y) * (q[0] - p[0]) + (q[1] - p[1]) * (x - p[0])) / (q[0] - p[0])
