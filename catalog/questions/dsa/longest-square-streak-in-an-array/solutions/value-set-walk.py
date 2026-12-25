def longest_square_streak(nums: list[int]) -> int:
    limit = 100000  # no value in the list is larger
    present = set(nums)
    best = -1
    for start in present:
        value, length = start, 1
        square = value * value
        while square <= limit and square in present:
            value = square
            length += 1
            square = value * value
        if length >= 2:
            best = max(best, length)
    return best
