def fractional_knapsack(values: list[int], weights: list[int], capacity: int) -> float:
    rates = [v / w for v, w in zip(values, weights)]
    unused = list(range(len(values)))
    total = 0.0
    filled = 0
    while unused and filled < capacity:
        best = max(unused, key=lambda i: rates[i])
        unused.remove(best)
        room = capacity - filled
        take = min(weights[best], room)
        gain = values[best] * take / weights[best]
        total += gain
        filled += take
    return round(total, 6)
