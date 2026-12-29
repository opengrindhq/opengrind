def min_elements(nums: list[int], limit: int, goal: int) -> int:
    total = sum(nums)
    count = 0
    while total != goal:
        missing = goal - total
        # Append what is missing, or as much of it as the limit allows.
        value = max(-limit, min(limit, missing))
        total += value
        count += 1
    return count
