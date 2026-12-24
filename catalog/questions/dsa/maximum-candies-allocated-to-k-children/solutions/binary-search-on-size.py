def maximum_candies(candies: list[int], k: int) -> int:
    lo, hi = 0, max(candies)  # lo is 0 (no size works yet) or a size that works
    while lo < hi:
        mid = (lo + hi + 1) // 2  # rounded up, so mid is always above lo
        shares = sum(c // mid for c in candies)
        if shares >= k:
            lo = mid  # mid works; it may still be the largest, but no smaller size is
        else:
            hi = mid - 1  # mid gives too few, so every larger size does too
    return lo
