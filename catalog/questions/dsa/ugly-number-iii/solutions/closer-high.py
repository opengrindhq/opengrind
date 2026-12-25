from math import gcd


def nth_ugly_number(n: int, a: int, b: int, c: int) -> int:
    def lcm(x: int, y: int) -> int:
        return x // gcd(x, y) * y

    ab, ac, bc = lcm(a, b), lcm(a, c), lcm(b, c)
    abc = lcm(ab, c)

    # The first n multiples of the smallest number are all ugly, so the answer is never above the nth.
    lo, hi = 1, n * min(a, b, c)
    while lo < hi:
        mid = (lo + hi) // 2
        singles = mid // a + mid // b + mid // c
        pairs = mid // ab + mid // ac + mid // bc
        triple = mid // abc
        count = singles - pairs + triple  # each ugly number up to mid, exactly once
        if count >= n:
            hi = mid  # enough: the answer is mid or below
        else:
            lo = mid + 1  # too few: the answer is above mid
    return lo
