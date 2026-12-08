def find_max_consecutive_ones(nums: list[int]) -> int:
    # Wrong on purpose: compares the best run only when a 0 ends it.
    best = 0
    run = 0
    for value in nums:
        if value == 1:
            run += 1
        else:
            best = max(best, run)
            run = 0
    return best
