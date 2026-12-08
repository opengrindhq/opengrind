def min_bitwise_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: clear the lowest set bit. The result is a valid partner, but not always the smallest.
    return [-1 if p == 2 else p & (p - 1) for p in nums]
