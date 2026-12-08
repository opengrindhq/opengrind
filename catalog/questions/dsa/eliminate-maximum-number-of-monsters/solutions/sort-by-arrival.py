def eliminate_maximum(dist: list[int], speed: list[int]) -> int:
    # The first whole minute at or after which each monster has reached the city.
    arrivals = sorted(-(-d // s) for d, s in zip(dist, speed))
    for shot, arrival in enumerate(arrivals):
        # The shot number `shot` lands at minute `shot`, and it must land before this monster arrives.
        if arrival <= shot:
            return shot
    return len(arrivals)
