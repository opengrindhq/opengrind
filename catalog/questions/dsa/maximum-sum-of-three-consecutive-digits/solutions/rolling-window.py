def max_three_sum(digits: str) -> int:
    values = [int(c) for c in digits]
    window = sum(values[:3])
    best = window
    for i in range(3, len(values)):
        window += values[i] - values[i - 3]
        best = max(best, window)
    return best
