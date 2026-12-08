def longest_consecutive(nums: list[int]) -> int:
    best = 0
    run = 0
    previous = None
    for value in sorted(set(nums)):
        if previous is not None and value == previous + 1:
            run += 1
        else:
            run = 1
        best = max(best, run)
        previous = value
    return best
