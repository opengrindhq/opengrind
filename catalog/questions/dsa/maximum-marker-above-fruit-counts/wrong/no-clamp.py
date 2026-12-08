def max_marker(counts: list[int], target: int) -> int:
    # Wrong on purpose: buckets at or below the marker subtract instead of adding nothing.
    lo, hi = 0, max(counts)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if sum(c - mid for c in counts) >= target:
            lo = mid
        else:
            hi = mid - 1
    return lo
