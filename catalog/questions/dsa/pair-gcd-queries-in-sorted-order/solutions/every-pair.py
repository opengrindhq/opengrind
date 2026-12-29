from math import gcd


def gcd_values(nums: list[int], queries: list[int]) -> list[int]:
    values = []
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            g = gcd(nums[i], nums[j])
            values.append(g)
    ordered = sorted(values)
    return [ordered[q] for q in queries]
