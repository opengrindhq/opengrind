def min_operations(nums: list[int]) -> int:
    ops = 0
    flipped = 0  # 1 when an odd number of flips reach the value we are at
    for x in nums:
        value = x ^ flipped  # what this value reads after the flips so far
        if value == 0:  # only a flip starting here can mend it
            ops += 1
            flipped ^= 1
    return ops
