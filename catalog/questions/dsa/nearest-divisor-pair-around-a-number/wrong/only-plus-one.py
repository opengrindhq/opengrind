from math import isqrt


def closest_divisors(num):
    # Wrong on purpose: only num + 1 is checked.
    target = num + 1
    a = isqrt(target)
    while target % a:
        a -= 1
    return [a, target // a]
