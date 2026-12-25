from math import gcd


def nth_magical_number(n: int, a: int, b: int) -> int:
    both = a // gcd(a, b) * b  # the smallest number both divide
    # The first n multiples of the smaller number are all magical, so the answer is never above the nth.
    lo, hi = 1, n * min(a, b)
    while lo < hi:
        mid = (lo + hi) // 2
        in_a, in_b, in_both = mid // a, mid // b, mid // both
        count = in_a + in_b - in_both  # each magical number up to mid, exactly once
        if count >= n:
            hi = mid  # enough: the answer is mid or below
        else:
            lo = mid + 1  # too few: the answer is above mid
    return lo % (10**9 + 7)
