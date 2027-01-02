def preimage_size_f_z_f(k: int) -> int:
    def trailing_zeroes(x: int) -> int:
        total = 0
        while x > 0:
            x //= 5  # multiples of 5, then of 25, then of 125
            total += x
        return total

    lo, hi = 0, 5 * k
    while lo < hi:
        mid = (lo + hi) // 2
        zeroes = trailing_zeroes(mid)
        if zeroes < k:
            lo = mid + 1
        else:
            hi = mid
    return 5 if trailing_zeroes(lo) == k else 0
