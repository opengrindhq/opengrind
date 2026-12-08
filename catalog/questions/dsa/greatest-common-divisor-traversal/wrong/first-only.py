from math import gcd


def can_traverse_all_pairs(nums):
    # Wrong on purpose: every value must share a factor with the first one directly.
    return all(gcd(nums[0], x) > 1 for x in nums[1:])
