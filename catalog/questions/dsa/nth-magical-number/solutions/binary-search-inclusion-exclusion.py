from math import gcd


def nth_magical_number(n: int, a: int, b: int) -> int:
    both = a // gcd(a, b) * b
    lo, hi = 1, n * min(a, b)
    while lo < hi:
        mid = (lo + hi) // 2
        # Multiples of a, plus multiples of b, minus the common multiples counted twice.
        if mid // a + mid // b - mid // both >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo % (10**9 + 7)
