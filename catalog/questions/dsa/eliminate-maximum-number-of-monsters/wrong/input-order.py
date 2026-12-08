def eliminate_maximum(dist: list[int], speed: list[int]) -> int:
    # Wrong on purpose: shoot the monsters in the order they were listed, not the order they arrive.
    arrivals = [-(-d // s) for d, s in zip(dist, speed)]
    for shot, arrival in enumerate(arrivals):
        if arrival <= shot:
            return shot
    return len(arrivals)
