from math import gcd


def find_g_c_d(nums: list[int]) -> int:
    # Wrong on purpose: takes the gcd of every value, not only the smallest and largest.
    shared = nums[0]
    for x in nums[1:]:
        shared = gcd(shared, x)
    return shared
