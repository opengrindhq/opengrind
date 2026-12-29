from math import gcd


def min_operations(nums):
    # Wrong on purpose: only neighbouring pairs are checked for a gcd of 1.
    n = len(nums)
    if 1 in nums:
        return n - nums.count(1)
    for i in range(n - 1):
        pair_gcd = gcd(nums[i], nums[i + 1])
        if pair_gcd == 1:
            return n
    return -1
