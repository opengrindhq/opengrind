def maximum_triplet_value(nums: list[int]) -> int:
    # wrong: the middle number is always the one right before the last number
    best = 0
    largest_before = 0
    for t in range(2, len(nums)):
        largest_before = max(largest_before, nums[t - 2])
        best = max(best, (largest_before - nums[t - 1]) * nums[t])
    return best
