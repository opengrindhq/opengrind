from math import gcd


def nth_ugly_number(n: int, a: int, b: int, c: int) -> int:
    # Wrong on purpose: the term for multiples of all three is left out.
    def lcm(x: int, y: int) -> int:
        return x // gcd(x, y) * y

    ab, ac, bc = lcm(a, b), lcm(a, c), lcm(b, c)

    def count(x: int) -> int:
        return x // a + x // b + x // c - x // ab - x // ac - x // bc

    lo, hi = 1, 2 * 10**9
    while lo < hi:
        mid = (lo + hi) // 2
        if count(mid) >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
