from math import gcd


def max_score(nums: list[int]) -> int:
    # Wrong on purpose: each turn takes the pair with the biggest gcd still left, as if the early turns should get it.
    left = list(nums)
    total = 0
    turn = 1
    while left:
        best = (-1, 0, 0)
        for i in range(len(left)):
            for j in range(i + 1, len(left)):
                g = gcd(left[i], left[j])
                if g > best[0]:
                    best = (g, i, j)
        g, i, j = best
        total += turn * g
        left = [v for k, v in enumerate(left) if k != i and k != j]
        turn += 1
    return total
