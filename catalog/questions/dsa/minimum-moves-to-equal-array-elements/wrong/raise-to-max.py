def min_moves(nums: list[int]) -> int:
    # Wrong on purpose: counts the steps to lift every element up to the largest one.
    top = max(nums)
    return sum(top - x for x in nums)
