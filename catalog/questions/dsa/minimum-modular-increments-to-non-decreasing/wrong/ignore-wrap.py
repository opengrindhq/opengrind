def min_increments(modulus: int, values: list[int]) -> int:
    # Wrong on purpose: a value above the previous one is taken as is, and never wraps back down.
    def feasible(k: int) -> bool:
        prev = 0
        for a in values:
            if a >= prev:
                prev = a
            elif prev - a <= k:
                pass
            else:
                return False
        return True

    lo, hi = 0, modulus - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if feasible(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
