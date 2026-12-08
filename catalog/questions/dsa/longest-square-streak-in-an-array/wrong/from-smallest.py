def longest_square_streak(nums: list[int]) -> int:
    # Wrong on purpose: only the chain that starts at the smallest value is followed.
    present = set(nums)
    value, length = min(nums), 1
    while value * value <= 100000 and value * value in present:
        value *= value
        length += 1
    return length if length >= 2 else -1
