def eliminate_maximum(dist: list[int], speed: list[int]) -> int:
    arrivals = []
    for d, s in zip(dist, speed):
        whole = d // s  # full minutes it walks
        left = d % s  # what is still to go after them
        # The first whole minute at which this monster is in the city.
        arrivals.append(whole + 1 if left > 0 else whole)
    arrivals.sort()
    for shot, arrival in enumerate(arrivals):
        # Shot number `shot` is fired at minute `shot`, and must come before this monster arrives.
        if arrival <= shot:
            return shot
    return len(arrivals)
