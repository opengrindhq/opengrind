def find_non_min_or_max(nums: list[int]) -> int:
    # Wrong on purpose: treats the first and last positions as the extremes, so anything inside them is returned.
    inner = nums[1:-1]
    return inner[0] if inner else -1
