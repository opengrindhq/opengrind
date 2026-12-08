def min_operations(nums: list[int], queries: list[int]) -> list[int]:
    return [sum(abs(value - target) for value in nums) for target in queries]
