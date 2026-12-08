from math import gcd


def factor_score(values):
    g, l = 0, 1
    for x in values:
        g = gcd(g, x)
        l = l * x // gcd(l, x)
    return g * l


def max_score(nums):
    # Wrong on purpose: only the first and the last number are ever considered for dropping.
    return max(factor_score(nums), factor_score(nums[1:]), factor_score(nums[:-1]))
