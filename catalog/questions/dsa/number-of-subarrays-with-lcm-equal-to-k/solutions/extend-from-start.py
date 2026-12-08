from math import gcd


def count_subarrays_with_lcm(nums, k):
    count = 0
    for start in range(len(nums)):
        value = 1
        for x in nums[start:]:
            value = value * x // gcd(value, x)
            # Longer subarrays from this start have a least common multiple that is a multiple of value.
            if k % value != 0:
                break
            if value == k:
                count += 1
    return count
