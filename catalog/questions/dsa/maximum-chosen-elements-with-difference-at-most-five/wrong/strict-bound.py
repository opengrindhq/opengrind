def max_chosen(heights: list[int]) -> int:
    # Wrong on purpose: it refuses a difference of exactly 5.
    values = sorted(heights)
    best = 0
    left = 0
    for right in range(len(values)):
        while values[right] - values[left] >= 5:
            left += 1
        best = max(best, right - left + 1)
    return best
