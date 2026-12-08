def min_refuel_stops(target, start_fuel, stations):
    # reach[j] is the furthest mile the car can reach after j refuels, using only the stations passed so far.
    n = len(stations)
    reach = [start_fuel] + [0] * n
    for i, (pos, amount) in enumerate(stations):
        # Walk the counts downwards, so a station is never used twice in the same pass.
        for j in range(i, -1, -1):
            if reach[j] >= pos:
                reach[j + 1] = max(reach[j + 1], reach[j] + amount)
    for j in range(n + 1):
        if reach[j] >= target:
            return j
    return -1
