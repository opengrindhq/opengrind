def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts one move for every number, including those already multiples of 3.
    return len(nums)
