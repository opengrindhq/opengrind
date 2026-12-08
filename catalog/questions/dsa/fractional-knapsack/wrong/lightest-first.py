def fractional_knapsack(values: list[int], weights: list[int], capacity: int) -> float:
    # Wrong on purpose: fills with the lightest items first, ignoring their value.
    order = sorted(range(len(values)), key=lambda i: weights[i])
    total = 0.0
    left = capacity
    for i in order:
        if left == 0:
            break
        take = min(weights[i], left)
        total += values[i] * take / weights[i]
        left -= take
    return round(total, 6)
