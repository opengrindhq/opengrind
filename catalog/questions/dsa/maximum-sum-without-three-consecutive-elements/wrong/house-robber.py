def max_sum_no_three(nums: list[int]) -> int:
    # Wrong on purpose: treats the rule as if no two neighbours may both be taken.
    take, skip = 0, 0
    for x in nums:
        take, skip = skip + x, max(take, skip)
    return max(take, skip)
