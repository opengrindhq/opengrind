def nth_magical_number(n: int, a: int, b: int) -> int:
    # Wrong on purpose: common multiples of a and b are counted twice.
    lo, hi = 1, n * min(a, b)
    while lo < hi:
        mid = (lo + hi) // 2
        if mid // a + mid // b >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo % (10**9 + 7)
