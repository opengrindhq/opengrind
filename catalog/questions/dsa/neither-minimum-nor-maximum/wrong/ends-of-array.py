def find_non_min_or_max(nums: list[int]) -> int:
    # Wrong on purpose: takes the first and the last number for the smallest and the largest.
    inner = nums[1:-1]
    return inner[0] if inner else -1
