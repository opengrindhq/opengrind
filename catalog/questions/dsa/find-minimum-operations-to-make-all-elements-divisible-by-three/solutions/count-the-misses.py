def minimum_operations(nums: list[int]) -> int:
    return sum(1 for x in nums if x % 3 != 0)
