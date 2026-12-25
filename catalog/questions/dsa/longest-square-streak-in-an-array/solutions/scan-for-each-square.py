def longest_square_streak(nums: list[int]) -> int:
    limit = 100000  # no value in the list is larger
    best = -1
    for start in nums:
        value, length = start, 1
        while value * value <= limit:
            square = value * value
            # Each square is looked for by scanning the list from the front.
            found = square in nums
            if not found:
                break
            value = square
            length += 1
        if length >= 2:
            best = max(best, length)
    return best
