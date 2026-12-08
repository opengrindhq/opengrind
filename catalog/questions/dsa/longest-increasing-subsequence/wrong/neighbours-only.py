def length_of_lis(nums: list[int]) -> int:
    # Wrong on purpose: only compares each value with the one right before it.
    best = run = 1
    for i in range(1, len(nums)):
        run = run + 1 if nums[i] > nums[i - 1] else 1
        best = max(best, run)
    return best
