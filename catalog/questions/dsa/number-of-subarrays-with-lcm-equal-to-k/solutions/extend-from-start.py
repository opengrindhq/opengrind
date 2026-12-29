from math import gcd


def count_subarrays_with_lcm(nums, k):
    count = 0
    for start in range(len(nums)):
        value = 1
        for end in range(start, len(nums)):
            value = value * nums[end] // gcd(value, nums[end])  # the LCM of nums[start..end]
            remainder = k % value
            # Every longer subarray from this start has an LCM that is a multiple of value.
            if remainder != 0:
                break
            if value == k:
                count += 1
    return count
