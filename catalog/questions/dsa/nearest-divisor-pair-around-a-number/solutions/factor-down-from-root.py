from math import isqrt


def closest_divisors(num):
    best = None
    best_gap = None
    for target in (num + 1, num + 2):
        a = isqrt(target)
        remainder = target % a
        while remainder > 0:
            a -= 1
            remainder = target % a
        b = target // a
        gap = b - a
        if best is None or gap < best_gap:
            best = [a, b]
            best_gap = gap
    return best
