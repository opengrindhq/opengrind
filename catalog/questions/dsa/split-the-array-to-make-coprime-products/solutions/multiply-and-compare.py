from math import gcd


def find_valid_split(nums: list[int]) -> int:
    total = 1
    for x in nums:
        total *= x
    left = 1
    for i in range(len(nums) - 1):
        left *= nums[i]
        right = total // left
        shared = gcd(left, right)
        if shared == 1:
            return i
    return -1
