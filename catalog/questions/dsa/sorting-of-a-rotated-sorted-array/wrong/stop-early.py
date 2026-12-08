def sort_rotated(nums: list[int]) -> list[int]:
    # Wrong on purpose: the scan stops one step early, so a drop onto the last value is missed.
    start = 0
    for i in range(1, len(nums) - 1):
        if nums[i] < nums[i - 1]:
            start = i
            break
    return nums[start:] + nums[:start]
