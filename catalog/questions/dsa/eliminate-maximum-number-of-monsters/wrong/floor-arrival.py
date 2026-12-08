def eliminate_maximum(dist: list[int], speed: list[int]) -> int:
    # Wrong on purpose: round the arrival minute down, so a monster that arrives partway through a minute
    # is counted as arriving one minute early.
    arrivals = sorted(d // s for d, s in zip(dist, speed))
    for shot, arrival in enumerate(arrivals):
        if arrival <= shot:
            return shot
    return len(arrivals)
