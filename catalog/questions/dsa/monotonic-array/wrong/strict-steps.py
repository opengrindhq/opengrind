def is_monotonic(nums: list[int]) -> bool:
    pairs = list(zip(nums, nums[1:]))
    return all(a < b for a, b in pairs) or all(a > b for a, b in pairs)
