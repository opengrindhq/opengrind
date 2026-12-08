def maximum_candies(candies, k):
    lo, hi = 0, max(candies)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if sum(1 for c in candies if c >= mid) >= k:
            lo = mid
        else:
            hi = mid - 1
    return lo
