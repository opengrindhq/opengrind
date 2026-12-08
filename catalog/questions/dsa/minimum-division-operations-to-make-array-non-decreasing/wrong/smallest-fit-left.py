from math import isqrt


def min_operations(nums):
    top = max(nums)
    spf = list(range(top + 1))
    for p in range(isqrt(top), 1, -1):
        spf[p * p::p] = [p] * len(range(p * p, top + 1, p))
    ops = 0
    prev = 0
    for x in nums:
        # Wrong on purpose: drops to the smallest value that still fits, even when the element already fits.
        if spf[x] >= prev:
            if spf[x] < x:
                ops += 1
            prev = spf[x]
        elif x >= prev:
            prev = x
        else:
            return -1
    return ops
