def min_operations(nums: list[int]) -> int:
    ops = 0
    flipped = 0  # 1 while the flips so far have turned the values here over
    for x in nums:
        if x == flipped:  # the value reads 0 now, so a flip has to start here
            ops += 1
            flipped ^= 1
    return ops
