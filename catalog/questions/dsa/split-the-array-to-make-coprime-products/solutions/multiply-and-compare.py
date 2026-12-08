from math import gcd


def find_valid_split(nums: list[int]) -> int:
    total = 1
    for x in nums:
        total *= x
    prefix = 1
    for i in range(len(nums) - 1):
        prefix *= nums[i]
        if gcd(prefix, total // prefix) == 1:
            return i
    return -1
