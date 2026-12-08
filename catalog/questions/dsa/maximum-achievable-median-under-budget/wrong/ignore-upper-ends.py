def max_median(lows: list[int], highs: list[int], budget: int) -> int:
    # Wrong on purpose: the upper ends are never checked.
    n = len(lows)
    need = (n + 1) // 2
    base = sum(lows)

    def feasible(v: int) -> bool:
        extra = sum(max(0, v - low) for low in sorted(lows, reverse=True)[:need])
        return base + extra <= budget

    lo, hi = 1, max(highs)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if feasible(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
