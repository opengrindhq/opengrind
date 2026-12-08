def min_pair_sum(nums: list[int]) -> int:
    # Wrong on purpose: pairs the first and last values as they are given, without sorting.
    n = len(nums)
    return max(nums[i] + nums[n - 1 - i] for i in range(n // 2))
