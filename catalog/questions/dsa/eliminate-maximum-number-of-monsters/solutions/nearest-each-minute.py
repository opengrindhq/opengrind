def eliminate_maximum(dist: list[int], speed: list[int]) -> int:
    # The first whole minute at or after which each monster has reached the city.
    arrivals = [-(-d // s) for d, s in zip(dist, speed)]
    alive = list(range(len(dist)))
    shots = 0
    while alive:
        soonest = min(alive, key=lambda i: arrivals[i])
        if arrivals[soonest] <= shots:
            break
        alive.remove(soonest)
        shots += 1
    return shots
