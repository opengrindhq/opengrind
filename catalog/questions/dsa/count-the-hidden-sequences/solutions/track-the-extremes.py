def number_of_arrays(differences: list[int], lower: int, upper: int) -> int:
    total = low = high = 0
    for step in differences:
        total += step
        low = min(low, total)
        high = max(high, total)
    # Any smaller first value sinks below lower, and any larger one climbs above upper.
    lowest_first = lower - low
    highest_first = upper - high
    ways = highest_first - lowest_first + 1
    return max(0, ways)
