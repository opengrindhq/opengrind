def longest_arith_seq_length(nums: list[int]) -> int:
    # Wrong on purpose: only counts runs of neighbouring numbers.
    best = 2
    run = 2
    for j in range(2, len(nums)):
        if nums[j] - nums[j - 1] == nums[j - 1] - nums[j - 2]:
            run += 1
        else:
            run = 2
        best = max(best, run)
    return best
