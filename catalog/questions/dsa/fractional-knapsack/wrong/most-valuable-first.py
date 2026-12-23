def fractional_knapsack(values: list[int], weights: list[int], capacity: int) -> float:
    # Wrong on purpose: fills by total value, ignoring how much weight each item takes.
    rates = [v / w for v, w in zip(values, weights)]
    order = sorted(range(len(values)), key=lambda i: values[i], reverse=True)
    total = 0.0
    filled = 0
    for i in order:
        room = capacity - filled
        if room == 0:
            break
        take = min(weights[i], room)
        rate = rates[i]
        gain = take * rate
        total += gain
        filled += take
    return round(total, 6)
