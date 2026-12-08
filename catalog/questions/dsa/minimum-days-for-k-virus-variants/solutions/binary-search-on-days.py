def min_days(points: list[list[int]], k: int) -> int:
    # Rotate: u = x + y and v = x - y turn each reach of radius days into a square.
    us = [x + y for x, y in points]
    vs = [x - y for x, y in points]

    def reachable(days: int) -> bool:
        # The best cell for a group of starts is at or near the lowest corner of their overlap.
        for pu in us:
            for qv in vs:
                low_u, low_v = pu - days, qv - days
                for cu, cv in ((low_u, low_v), (low_u + 1, low_v), (low_u, low_v + 1)):
                    if (cu - cv) % 2:
                        continue  # not a whole-number cell
                    x, y = (cu + cv) // 2, (cu - cv) // 2
                    count = sum(1 for a, b in points if abs(x - a) + abs(y - b) <= days)
                    if count >= k:
                        return True
        return False

    lo, hi = 0, 80000  # any two starts are at most 40000 steps apart
    while lo < hi:
        mid = (lo + hi) // 2
        if reachable(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
