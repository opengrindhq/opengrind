def max_stoppages(trains: list[list[int]], platforms: int) -> int:
    # Wrong on purpose: a train arriving at the exact minute the previous one leaves is refused.
    by_platform = [[] for _ in range(platforms + 1)]
    for arrival, departure, platform in trains:
        by_platform[platform].append((departure, arrival))
    total = 0
    for pairs in by_platform:
        pairs.sort()
        last_end = -1
        for departure, arrival in pairs:
            if arrival > last_end:
                total += 1
                last_end = departure
    return total
