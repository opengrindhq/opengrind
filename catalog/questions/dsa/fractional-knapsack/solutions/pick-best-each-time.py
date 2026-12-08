def fractional_knapsack(values: list[int], weights: list[int], capacity: int) -> float:
    unused = list(range(len(values)))
    total = 0.0
    left = capacity
    while unused and left > 0:
        best = max(unused, key=lambda i: values[i] / weights[i])
        unused.remove(best)
        take = min(weights[best], left)
        total += values[best] * take / weights[best]
        left -= take
    return round(total, 6)
