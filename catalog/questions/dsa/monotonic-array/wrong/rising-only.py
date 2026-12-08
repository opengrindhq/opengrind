def is_monotonic(nums: list[int]) -> bool:
    return all(a <= b for a, b in zip(nums, nums[1:]))
