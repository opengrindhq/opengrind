def max_riders(low: list[int], high: list[int]) -> int:
    # Wrong on purpose: assumes that if k riders fit, every smaller k fits too.
    n = len(low)

    def feasible(k: int) -> bool:
        if k == 0:
            return True
        v = k - 1
        return sum(1 for i in range(n) if low[i] <= v <= high[i]) >= k

    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if feasible(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
