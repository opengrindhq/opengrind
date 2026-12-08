def max_marker(counts: list[int], target: int) -> int:
    lo, hi = 0, max(counts)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        taken = sum(c - mid for c in counts if c > mid)
        if taken >= target:
            lo = mid
        else:
            hi = mid - 1
    return lo
