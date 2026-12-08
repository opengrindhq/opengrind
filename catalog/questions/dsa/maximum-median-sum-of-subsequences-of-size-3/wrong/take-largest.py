def max_median_sum(nums: list[int]) -> int:
    # Wrong on purpose: takes the largest of each group instead of the median.
    nums = sorted(nums, reverse=True)
    return sum(nums[0::3])
