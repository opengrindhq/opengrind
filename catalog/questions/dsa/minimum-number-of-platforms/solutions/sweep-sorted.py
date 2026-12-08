def min_platforms(arrival: list[int], departure: list[int]) -> int:
    arrivals = sorted(arrival)
    departures = sorted(departure)
    platforms = best = 0
    i = j = 0
    while i < len(arrivals):
        # An arrival at the same time as a departure takes a new platform, so arrivals go first.
        if arrivals[i] <= departures[j]:
            platforms += 1
            best = max(best, platforms)
            i += 1
        else:
            platforms -= 1
            j += 1
    return best
