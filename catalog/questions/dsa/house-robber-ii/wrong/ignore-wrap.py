def rob(nums: list[int]) -> int:
    # Wrong on purpose: the houses are treated as a straight row, so the first and last may both be taken.
    take, skip = 0, 0
    for money in nums:
        take, skip = skip + money, max(skip, take)
    return max(take, skip)
