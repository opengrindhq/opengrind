def fractional_knapsack(values: list[int], weights: list[int], capacity: int) -> float:
    # Highest value per unit of weight first: each unit of room goes to the best item still left.
    rates = [v / w for v, w in zip(values, weights)]
    order = sorted(range(len(values)), key=lambda i: rates[i], reverse=True)
    total = 0.0
    filled = 0
    for i in order:
        room = capacity - filled
        if room == 0:
            break
        take = min(weights[i], room)
        gain = values[i] * take / weights[i]
        total += gain
        filled += take
    return round(total, 6)
