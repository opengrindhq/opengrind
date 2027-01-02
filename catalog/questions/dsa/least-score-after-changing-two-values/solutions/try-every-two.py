def least_score(values: list[int]) -> int:
    n = len(values)
    best = float("inf")
    for first in range(n - 1):
        for second in range(first + 1, n):
            lowest = float("inf")
            highest = float("-inf")
            for k in range(n):
                if k == first or k == second:
                    continue
                lowest = min(lowest, values[k])
                highest = max(highest, values[k])
            spread = highest - lowest
            best = min(best, spread)
    # The changed values copy a kept one, so the low score is 0 and the spread is the whole score.
    return best
