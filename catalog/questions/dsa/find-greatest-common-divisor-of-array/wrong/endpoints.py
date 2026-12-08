from math import gcd


def find_g_c_d(nums: list[int]) -> int:
    # Wrong on purpose: uses the first and last values instead of the smallest and largest.
    return gcd(nums[0], nums[-1])
