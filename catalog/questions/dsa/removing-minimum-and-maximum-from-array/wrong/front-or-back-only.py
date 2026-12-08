def minimum_deletions(nums: list[int]) -> int:
    # Wrong on purpose: clears both extremes from one end only, never one from each end.
    n = len(nums)
    low = nums.index(min(nums))
    high = nums.index(max(nums))
    first, second = min(low, high), max(low, high)
    return min(second + 1, n - first)
