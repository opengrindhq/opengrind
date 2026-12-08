def min_sum_after_removal(values: list[int], m: int) -> int:
    # Wrong on purpose: the last block of m elements is never checked.
    total = sum(values)
    window = sum(values[:m])
    best = window
    for i in range(m, len(values) - 1):
        window += values[i] - values[i - m]
        best = max(best, window)
    return total - best
