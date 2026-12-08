def max_three_sum(digits: str) -> int:
    # Wrong on purpose: the loop stops one position early, so the final triple is never measured.
    values = [int(c) for c in digits]
    window = sum(values[:3])
    best = window
    for i in range(3, len(values) - 1):
        window += values[i] - values[i - 3]
        best = max(best, window)
    return best
