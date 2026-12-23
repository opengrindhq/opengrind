def min_refuel_stops(target, start_fuel, stations):
    # reach[j] is the furthest mile the car can get to with j stops, using only the stations looked at so far.
    n = len(stations)
    reach = [start_fuel] + [0] * n
    for i, (pos, amount) in enumerate(stations):
        # Walk the counts downwards, so a station is never used twice in the same pass.
        for j in range(i, -1, -1):
            more = j + 1  # the count if the car stops here too
            if reach[j] >= pos:
                further = reach[j] + amount
                reach[more] = max(reach[more], further)
    for stops in range(n + 1):
        if reach[stops] >= target:
            return stops
    return -1
