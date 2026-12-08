from math import isqrt


def min_operations(nums):
    top = max(nums)
    # spf[x] is the smallest prime factor of x; primes and 1 map to themselves.
    spf = list(range(top + 1))
    for p in range(isqrt(top), 1, -1):
        spf[p * p::p] = [p] * len(range(p * p, top + 1, p))
    ops = 0
    nxt = top
    for x in reversed(nums):
        if x <= nxt:
            nxt = x
        elif spf[x] <= nxt:
            ops += 1
            nxt = spf[x]
        else:
            return -1
    return ops
