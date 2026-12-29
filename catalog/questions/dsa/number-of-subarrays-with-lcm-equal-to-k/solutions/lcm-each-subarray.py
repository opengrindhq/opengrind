from math import gcd


def count_subarrays_with_lcm(nums, k):
    count = 0
    for start in range(len(nums)):
        for end in range(start, len(nums)):
            value = 1  # start again from nothing for every subarray
            for x in nums[start:end + 1]:
                value = value * x // gcd(value, x)
            if value == k:
                count += 1
    return count
