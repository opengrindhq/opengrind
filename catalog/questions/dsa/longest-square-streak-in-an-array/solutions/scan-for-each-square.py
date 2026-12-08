def longest_square_streak(nums: list[int]) -> int:
    best = -1
    for start in nums:
        value, length = start, 1
        # Each square is looked for by scanning the whole list.
        while value * value <= 100000 and value * value in nums:
            value *= value
            length += 1
        if length >= 2:
            best = max(best, length)
    return best
