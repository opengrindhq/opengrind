def sort_rotated(nums: list[int]) -> list[int]:
    # Wrong on purpose: the smallest value can repeat, and its first copy is not always where the sorted list began.
    start = nums.index(min(nums))
    return nums[start:] + nums[:start]
