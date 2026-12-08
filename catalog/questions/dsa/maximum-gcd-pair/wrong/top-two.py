import math


def max_gcd_pair(nums: list[int]) -> int:
    # Wrong on purpose: use only the two largest values.
    a, b = sorted(nums)[-2:]
    return math.gcd(a, b)
