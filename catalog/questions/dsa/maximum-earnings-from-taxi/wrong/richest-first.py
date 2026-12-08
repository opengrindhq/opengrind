def max_taxi_earnings(n: int, rides: list[list[int]]) -> int:
    # Wrong on purpose: takes the richest passengers first, skipping any that overlap a ride already taken.
    taken = []
    total = 0
    for start, end, tip in sorted(rides, key=lambda ride: ride[1] - ride[0] + ride[2], reverse=True):
        if all(end <= s or start >= e for s, e in taken):
            taken.append((start, end))
            total += end - start + tip
    return total
