from math import isqrt


def min_operations(nums):
    top = max(nums)
    root = isqrt(top)
    # spf[v] is the smallest prime factor of v; primes and 1 map to themselves.
    spf = list(range(top + 1))
    # Largest p first, so the smallest factor is written last and stays.
    for p in range(root, 1, -1):
        square = p * p
        spf[square::p] = [p] * len(range(square, top + 1, p))
    ops = 0
    limit = top
    for i in range(len(nums) - 1, -1, -1):
        x = nums[i]
        small = spf[x]
        if x <= limit:
            limit = x
        elif small <= limit:
            ops += 1
            limit = small
        else:
            return -1
    return ops
