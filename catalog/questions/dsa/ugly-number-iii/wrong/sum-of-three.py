def nth_ugly_number(n: int, a: int, b: int, c: int) -> int:
    # Wrong on purpose: numbers divisible by two of the divisors are counted twice.
    def count(x: int) -> int:
        return x // a + x // b + x // c

    lo, hi = 1, 2 * 10**9
    while lo < hi:
        mid = (lo + hi) // 2
        if count(mid) >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
