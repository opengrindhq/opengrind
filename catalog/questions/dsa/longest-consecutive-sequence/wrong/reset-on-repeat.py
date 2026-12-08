def longest_consecutive(nums: list[int]) -> int:
    # Wrong on purpose: a repeated value is treated as a break in the run.
    best = 0
    run = 0
    previous = None
    for value in sorted(nums):
        if previous is not None and value == previous + 1:
            run += 1
        else:
            run = 1
        best = max(best, run)
        previous = value
    return best
