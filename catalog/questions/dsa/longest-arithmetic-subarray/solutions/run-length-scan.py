def longest_arithmetic_subarray(nums: list[int]) -> int:
    best = 2
    run = 2
    step = nums[1] - nums[0]
    for i in range(2, len(nums)):
        new_step = nums[i] - nums[i - 1]
        if new_step == step:
            run += 1
        else:
            step = new_step
            run = 2
        best = max(best, run)
    return best
