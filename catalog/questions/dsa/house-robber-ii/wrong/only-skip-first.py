def rob(nums: list[int]) -> int:
    # Wrong on purpose: the first house is always skipped, so a best answer that takes it is missed.
    take, skip = 0, 0
    for money in nums[1:]:
        take, skip = skip + money, max(skip, take)
    return max(take, skip)
