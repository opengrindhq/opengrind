def max_length(ribbons: list[int], k: int) -> int:
    def pieces(x: int) -> int:
        return sum(r // x for r in ribbons)

    # lo is 0 (no length works yet) or a length that works. Search for the largest one that works.
    lo, hi = 0, max(ribbons)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if pieces(mid) >= k:
            lo = mid
        else:
            hi = mid - 1
    return lo
