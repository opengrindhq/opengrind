def min_elements(nums: list[int], limit: int, goal: int) -> int:
    total = 0
    for x in nums:
        total += x
    gap = abs(goal - total)
    # Dividing counts only full steps of `limit`. The spare fills up a last step that is only partly used.
    spare = limit - 1
    padded = gap + spare
    count = padded // limit
    return count
