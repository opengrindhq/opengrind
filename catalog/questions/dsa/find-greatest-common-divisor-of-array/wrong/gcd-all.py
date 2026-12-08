from functools import reduce
from math import gcd


def find_g_c_d(nums: list[int]) -> int:
    # Wrong on purpose: takes the gcd of every value, not only the smallest and largest.
    return reduce(gcd, nums)
