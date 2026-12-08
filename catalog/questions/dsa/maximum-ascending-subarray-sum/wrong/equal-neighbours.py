def max_ascending_sum(nums: list[int]) -> int:
    # Wrong on purpose: lets equal neighbours continue the same stretch.
    best = current = nums[0]
    for i in range(1, len(nums)):
        current = current + nums[i] if nums[i] >= nums[i - 1] else nums[i]
        best = max(best, current)
    return best
