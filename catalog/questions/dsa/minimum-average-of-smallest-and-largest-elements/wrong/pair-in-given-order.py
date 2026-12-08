def minimum_average(nums: list[int]) -> float:
    # Wrong on purpose: pairs the numbers in the given order and never sorts them.
    n = len(nums)
    return min((nums[i] + nums[n - 1 - i]) / 2 for i in range(n // 2))
