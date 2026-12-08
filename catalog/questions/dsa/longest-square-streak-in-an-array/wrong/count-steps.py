def longest_square_streak(nums: list[int]) -> int:
    # Wrong on purpose: the number of squarings is returned, one less than the number of values.
    present = set(nums)
    best = -1
    for start in present:
        value, steps = start, 0
        while value * value <= 100000 and value * value in present:
            value *= value
            steps += 1
        if steps >= 1:
            best = max(best, steps)
    return best
