def min_elements(nums: list[int], limit: int, goal: int) -> int:
    gap = abs(goal - sum(nums))
    # Each new value closes at most `limit` of the gap, so round the number of values up.
    return (gap + limit - 1) // limit
