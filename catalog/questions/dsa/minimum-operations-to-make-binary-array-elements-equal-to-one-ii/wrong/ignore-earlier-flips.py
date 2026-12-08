def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: each value is read as it was given, not after the earlier flips.
    ops = 0
    flipped = 0
    for x in nums:
        if x == 0:
            ops += 1
            flipped ^= 1
    return ops
