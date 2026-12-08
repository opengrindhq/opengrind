def min_increments(modulus: int, values: list[int]) -> int:
    def feasible(k: int) -> bool:
        prev = 0
        for a in values:
            if (prev - a) % modulus <= k:
                continue
            if a > prev:
                prev = a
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
