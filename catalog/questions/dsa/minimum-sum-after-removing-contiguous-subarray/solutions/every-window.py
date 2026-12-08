def min_sum_after_removal(values: list[int], m: int) -> int:
    total = sum(values)
    best = max(sum(values[i:i + m]) for i in range(len(values) - m + 1))
    return total - best
