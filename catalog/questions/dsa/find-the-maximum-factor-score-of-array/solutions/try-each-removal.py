from math import gcd


def factor_score(values):
    g, l = 0, 1
    for x in values:
        g = gcd(g, x)
        l = l * x // gcd(l, x)
    return g * l


def max_score(nums):
    best = factor_score(nums)
    for i in range(len(nums)):
        best = max(best, factor_score(nums[:i] + nums[i + 1:]))
    return best
