def find_max_consecutive_ones(nums: list[int]) -> int:
    best = 0
    run = 0
    for value in nums:
        if value == 1:
            run += 1
            best = max(best, run)
        else:
            run = 0
    return best
