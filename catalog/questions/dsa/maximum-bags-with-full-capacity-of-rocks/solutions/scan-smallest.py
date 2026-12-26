def maximum_bags(capacity, rocks, additional_rocks):
    # How many more rocks each bag needs to be full.
    gaps = [c - r for c, r in zip(capacity, rocks)]
    waiting = list(range(len(gaps)))  # the bags not filled yet
    left = additional_rocks
    full = 0
    while waiting:
        # Look at every waiting bag to find the cheapest one to finish.
        best = min(waiting, key=lambda bag: gaps[bag])
        gap = gaps[best]
        if gap > left:
            break
        left -= gap
        full += 1
        waiting.remove(best)
    return full
