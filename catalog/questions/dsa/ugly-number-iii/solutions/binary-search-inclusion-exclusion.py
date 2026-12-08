from math import gcd


def nth_ugly_number(n: int, a: int, b: int, c: int) -> int:
    def lcm(x: int, y: int) -> int:
        return x // gcd(x, y) * y

    ab, ac, bc = lcm(a, b), lcm(a, c), lcm(b, c)
    abc = lcm(ab, c)

    def count(x: int) -> int:
        # Single multiples, minus the pairs, plus the overlap of all three.
        return x // a + x // b + x // c - x // ab - x // ac - x // bc + x // abc

    lo, hi = 1, 2 * 10**9
    while lo < hi:
        mid = (lo + hi) // 2
        if count(mid) >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
