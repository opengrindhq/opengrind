from math import gcd


def count_subarrays_with_gcd(nums, k):
    total = 0
    for i in range(len(nums)):
        g = 0
        for j in range(i, len(nums)):
            g = gcd(g, nums[j])
            if g == k:
                total += 1
    return total
