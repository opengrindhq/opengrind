from math import gcd


def max_score(nums: list[int]) -> int:
    best = 0
    for skip in range(-1, len(nums)):  # -1 drops nothing
        g, l = 0, 1
        for i, x in enumerate(nums):
            if i == skip:
                continue
            g = gcd(g, x)
            l = l // gcd(l, x) * x
        score = g * l
        best = max(best, score)
    return best
