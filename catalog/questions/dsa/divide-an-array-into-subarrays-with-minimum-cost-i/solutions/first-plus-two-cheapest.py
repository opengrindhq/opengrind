def minimum_cost(nums: list[int]) -> int:
    rest = sorted(nums[1:])
    return nums[0] + rest[0] + rest[1]
