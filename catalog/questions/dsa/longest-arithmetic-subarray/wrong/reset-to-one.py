def longest_arithmetic_subarray(nums: list[int]) -> int:
    # Wrong on purpose: a new streak is counted from one value, forgetting the pair that broke it.
    best = 2
    run = 2
    step = nums[1] - nums[0]
    for i in range(2, len(nums)):
        new_step = nums[i] - nums[i - 1]
        if new_step == step:
            run += 1
        else:
            step = new_step
            run = 1
        best = max(best, run)
    return best
