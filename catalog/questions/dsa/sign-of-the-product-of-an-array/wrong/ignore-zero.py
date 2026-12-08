def array_sign(nums: list[int]) -> int:
    # Wrong on purpose: never looks for a zero.
    negatives = sum(1 for x in nums if x < 0)
    return -1 if negatives % 2 else 1
