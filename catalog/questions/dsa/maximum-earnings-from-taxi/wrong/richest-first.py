def max_taxi_earnings(n: int, rides: list[list[int]]) -> int:
    # Wrong on purpose: takes the richest passengers first, skipping any that overlap a ride already taken.
    trips = [(end - start + tip, start, end) for start, end, tip in rides]
    trips.sort(key=lambda trip: trip[0], reverse=True)
    taken = []
    earned = 0
    for profit, start, end in trips:
        fits = all(end <= s or start >= e for s, e in taken)
        if fits:
            taken.append((start, end))
            earned += profit
    return earned
