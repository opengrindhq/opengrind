def find_final_value(nums: list[int], original: int) -> int:
    # Wrong on purpose: one pass over nums in order, so a value needed after a doubling may already be behind us.
    for x in nums:
        if x == original:
            original *= 2
    return original
