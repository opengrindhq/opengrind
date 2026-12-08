from math import isqrt


def closest_divisors(num):
    best = None
    for target in (num + 1, num + 2):
        a = isqrt(target)
        while target % a:
            a -= 1
        pair = [a, target // a]
        if best is None or pair[1] - pair[0] < best[1] - best[0]:
            best = pair
    return best
