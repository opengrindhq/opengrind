def max_median(lows: list[int], highs: list[int], budget: int) -> int:
    n = len(lows)
    need = (n + 1) // 2
    base = sum(lows)

    def feasible(v: int) -> bool:
        # Students who can reach v, with the largest lows (cheapest to raise) first.
        eligible = sorted((lows[i] for i in range(n) if highs[i] >= v), reverse=True)
        if len(eligible) < need:
            return False
        extra = sum(max(0, v - low) for low in eligible[:need])
        return base + extra <= budget

    lo, hi = 1, max(highs)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if feasible(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
