def ship_within_days(weights, days):
    capacity = max(weights)
    while True:
        used, load = 1, 0
        for w in weights:
            if load + w > capacity:
                used += 1
                load = 0
            load += w
        if used <= days:
            return capacity
        capacity += 1
