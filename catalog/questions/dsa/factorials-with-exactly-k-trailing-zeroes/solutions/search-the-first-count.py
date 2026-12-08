def preimage_size_f_z_f(k: int) -> int:
    def trailing_zeroes(x: int) -> int:
        total = 0
        while x:
            x //= 5
            total += x
        return total

    lo, hi = 0, 5 * k
    while lo < hi:
        mid = (lo + hi) // 2
        if trailing_zeroes(mid) < k:
            lo = mid + 1
        else:
            hi = mid
    return 5 if trailing_zeroes(lo) == k else 0
