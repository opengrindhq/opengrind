def min_days(points: list[list[int]], k: int) -> int:
    # Rotate: u = x + y and v = x - y turn each reach of radius days into a square.
    us = [x + y for x, y in points]
    vs = [x - y for x, y in points]

    def reachable(days: int) -> bool:
        # Where a group's squares overlap, the first corner is one start's u - days and one start's v - days.
        spots = ((pu - days + du, qv - days + dv) for pu in us for qv in vs for du, dv in ((0, 0), (1, 0), (0, 1)))
        # A spot is a whole-number cell only when u and v are both even or both odd.
        cells = (((cu + cv) // 2, (cu - cv) // 2) for cu, cv in spots if (cu - cv) % 2 == 0)
        return any(sum(1 for a, b in points if abs(x - a) + abs(y - b) <= days) >= k for x, y in cells)

    lo, hi = 0, 80000  # any two starts are at most 40000 steps apart
    while lo < hi:
        mid = (lo + hi) // 2
        if reachable(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
