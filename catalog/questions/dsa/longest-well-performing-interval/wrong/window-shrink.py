def longest_well_performing(hours: list[int]) -> int:
    # Wrong on purpose: grow a window to the right, and shrink it from the left while it is not well-performing.
    best = 0
    left = 0
    score = 0
    for right, h in enumerate(hours):
        score += 1 if h > 8 else -1
        while left <= right and score <= 0:
            score -= 1 if hours[left] > 8 else -1
            left += 1
        best = max(best, right - left + 1)
    return best
