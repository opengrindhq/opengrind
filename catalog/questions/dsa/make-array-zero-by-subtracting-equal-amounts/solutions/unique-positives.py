def minimum_operations(nums: list[int]) -> int:
    return len(set(num for num in nums if num > 0))
