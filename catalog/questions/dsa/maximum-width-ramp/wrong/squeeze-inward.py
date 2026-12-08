def max_width_ramp(nums: list[int]) -> int:
    # Wrong on purpose: one pointer at each end, moving inward only.
    left, right = 0, len(nums) - 1
    best = 0
    while left < right:
        if nums[left] <= nums[right]:
            best = max(best, right - left)
            left += 1
        else:
            right -= 1
    return best
