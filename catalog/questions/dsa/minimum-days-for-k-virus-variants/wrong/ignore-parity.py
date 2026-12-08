def min_days(points: list[list[int]], k: int) -> int:
    # Wrong on purpose: rotated corners are accepted even when they are not whole-number cells.
    us = [x + y for x, y in points]
    vs = [x - y for x, y in points]

    def reachable(days: int) -> bool:
        for lu in us:
            for lv in vs:
                count = sum(1 for u, v in zip(us, vs) if lu <= u <= lu + 2 * days and lv <= v <= lv + 2 * days)
                if count >= k:
                    return True
        return False

    lo, hi = 0, 80000
    while lo < hi:
        mid = (lo + hi) // 2
        if reachable(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
