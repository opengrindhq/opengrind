def least_score(values: list[int]) -> int:
    ordered = sorted(values)
    n = len(ordered)
    best = ordered[n - 1] - ordered[0]
    # Two values are changed: `start` of them are the smallest, the rest are the largest.
    for start in range(3):
        end = start + n - 3
        spread = ordered[end] - ordered[start]
        best = min(best, spread)
    # A changed value can copy a kept one, so the low score is 0 and the spread is the whole score.
    return best
