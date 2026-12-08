def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: charges each element its remainder, as if every fix had to subtract.
    return sum(x % 3 for x in nums)
