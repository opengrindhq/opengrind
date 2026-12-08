def preimage_size_f_z_f(k: int) -> int:
    # Wrong on purpose: counts the zeroes from the multiples of 5 only, ignoring 25, 125 and so on.
    lo, hi = 0, 5 * k
    while lo < hi:
        mid = (lo + hi) // 2
        if mid // 5 < k:
            lo = mid + 1
        else:
            hi = mid
    return 5 if lo // 5 == k else 0
