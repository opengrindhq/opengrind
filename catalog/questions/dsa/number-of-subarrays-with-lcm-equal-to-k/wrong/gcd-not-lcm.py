from math import gcd


def count_subarrays_with_lcm(nums, k):
    count = 0
    for start in range(len(nums)):
        g = 0
        for x in nums[start:]:
            g = gcd(g, x)
            if g == k:
                count += 1
    return count
