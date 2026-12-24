def max_length(ribbons: list[int], k: int) -> int:
    lo, hi = 0, max(ribbons)  # lo is 0 (no length works yet) or a length that works
    while lo < hi:
        mid = (lo + hi + 1) // 2  # rounded up, so mid is always above lo
        total = sum(r // mid for r in ribbons)
        if total >= k:
            lo = mid  # mid works, so every shorter length does too; mid may still be the longest
        else:
            hi = mid - 1  # mid gives too few, so every longer length does too
    return lo
