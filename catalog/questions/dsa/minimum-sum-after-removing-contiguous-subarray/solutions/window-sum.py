def min_sum_after_removal(values: list[int], m: int) -> int:
    total = sum(values)
    window = sum(values[:m])
    best = window
    for i in range(m, len(values)):
        window += values[i] - values[i - m]
        best = max(best, window)
    return total - best
