def trailing_zeros(m: int) -> int:
    count = 0
    p = 5
    while p <= m:
        count += m // p
        p *= 5
    return count


def smallest_factorial(n: int) -> int:
    lo, hi = 1, 5 * n + 5
    while lo < hi:
        mid = (lo + hi) // 2
        if trailing_zeros(mid) >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
