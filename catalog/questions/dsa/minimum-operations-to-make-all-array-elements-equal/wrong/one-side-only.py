def min_operations(nums: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: only the numbers below the target are counted.
    return [sum(target - value for value in nums if value < target) for target in queries]
