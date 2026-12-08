def min_absolute_difference(nums: list[int], x: int) -> int:
    # Wrong on purpose: only positions exactly x apart are compared, not every pair far enough apart.
    gap = max(x, 1)
    return min(abs(nums[i] - nums[i + gap]) for i in range(len(nums) - gap))
