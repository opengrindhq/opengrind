from functools import reduce
from math import gcd


def is_good_array(nums: list[int]) -> bool:
    return reduce(gcd, nums) == 1
