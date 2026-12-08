def max_length(ribbons: list[int], k: int) -> int:
    # Wrong on purpose: the search starts at one, so when no length works it returns one instead of zero.
    lo, hi = 1, max(ribbons)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if sum(r // mid for r in ribbons) >= k:
            lo = mid
        else:
            hi = mid - 1
    return lo
