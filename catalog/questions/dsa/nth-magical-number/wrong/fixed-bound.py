from math import gcd


def nth_magical_number(n: int, a: int, b: int) -> int:
    # Wrong on purpose: the search never looks above a billion.
    both = a // gcd(a, b) * b
    lo, hi = 1, 10**9
    while lo < hi:
        mid = (lo + hi) // 2
        if mid // a + mid // b - mid // both >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo % (10**9 + 7)
