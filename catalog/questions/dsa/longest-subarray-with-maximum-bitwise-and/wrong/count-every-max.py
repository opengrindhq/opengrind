def longest_subarray(nums):
    # Wrong on purpose: counts every copy of the largest number, wherever it sits.
    top = max(nums)
    return sum(1 for x in nums if x == top)
