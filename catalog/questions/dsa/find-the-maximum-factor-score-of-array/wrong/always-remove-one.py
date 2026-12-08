from math import gcd


def max_score(nums):
    # Wrong on purpose: it always drops exactly one number and never keeps them all.
    best = 0
    for i in range(len(nums)):
        g, l = 0, 1
        for j, x in enumerate(nums):
            if j == i:
                continue
            g = gcd(g, x)
            l = l * x // gcd(l, x)
        best = max(best, g * l)
    return best
