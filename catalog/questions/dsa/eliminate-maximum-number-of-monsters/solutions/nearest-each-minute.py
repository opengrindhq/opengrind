def eliminate_maximum(dist: list[int], speed: list[int]) -> int:
    arrivals = []
    for d, s in zip(dist, speed):
        whole = d // s  # full minutes it walks
        left = d % s  # what is still to go after them
        # The first whole minute at which this monster is in the city.
        arrival = whole + 1 if left > 0 else whole
        arrivals.append(arrival)
    alive = list(range(len(dist)))
    shots = 0
    while alive:
        soonest = min(alive, key=lambda i: arrivals[i])
        if arrivals[soonest] <= shots:
            break
        alive.remove(soonest)
        shots += 1
    return shots
