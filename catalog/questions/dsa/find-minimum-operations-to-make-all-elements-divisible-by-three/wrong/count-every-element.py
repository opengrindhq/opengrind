def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts one move for every element, including those already divisible by 3.
    return len(nums)
