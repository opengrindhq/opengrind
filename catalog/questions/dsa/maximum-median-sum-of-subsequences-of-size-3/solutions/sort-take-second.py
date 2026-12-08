def max_median_sum(nums: list[int]) -> int:
    nums = sorted(nums)
    n = len(nums)
    # Medians come from every second value counting down from the top.
    return sum(nums[n - 2 - 2 * i] for i in range(n // 3))
