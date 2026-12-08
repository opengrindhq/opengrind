def array_sign(nums: list[int]) -> int:
    negatives = 0
    for x in nums:
        if x == 0:
            return 0
        if x < 0:
            negatives += 1
    return -1 if negatives % 2 else 1
