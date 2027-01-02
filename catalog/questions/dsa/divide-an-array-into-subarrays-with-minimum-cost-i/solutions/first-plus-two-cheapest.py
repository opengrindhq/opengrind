def minimum_cost(nums: list[int]) -> int:
    rest = sorted(nums[1:])
    total = nums[0] + rest[0] + rest[1]
    return total
