def min_moves2(nums: list[int]) -> int:
    # Wrong on purpose: moves every number to the rounded-down average instead of the middle value.
    target = sum(nums) // len(nums)
    return sum(abs(x - target) for x in nums)
