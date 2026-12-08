def find_final_value(nums: list[int], original: int) -> int:
    # Wrong on purpose: one pass over nums in order, so a value that sits before its match is never used.
    for x in nums:
        if x == original:
            original *= 2
    return original
