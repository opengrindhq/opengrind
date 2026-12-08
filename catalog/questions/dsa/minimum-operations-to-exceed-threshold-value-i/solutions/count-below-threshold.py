def min_operations(nums: list[int], k: int) -> int:
    return sum(1 for value in nums if value < k)
