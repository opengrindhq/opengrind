from math import gcd


def count_subarrays_with_lcm(nums, k):
    count = 0
    for i in range(len(nums)):
        for j in range(i, len(nums)):
            value = 1
            for x in nums[i:j + 1]:
                value = value * x // gcd(value, x)
            if value == k:
                count += 1
    return count
