def longest_square_streak(nums: list[int]) -> int:
    present = set(nums)
    best = -1
    for start in present:
        value, length = start, 1
        while value * value <= 100000 and value * value in present:
            value *= value
            length += 1
        if length >= 2:
            best = max(best, length)
    return best
