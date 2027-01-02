def max_chosen(heights: list[int]) -> int:
    values = sorted(heights)
    best = 0
    left = 0
    for right in range(len(values)):
        # Drop the values more than 5 below the newest one.
        lowest = values[right] - 5
        while values[left] < lowest:
            left += 1
        kept = right - left + 1
        best = max(best, kept)
    return best
