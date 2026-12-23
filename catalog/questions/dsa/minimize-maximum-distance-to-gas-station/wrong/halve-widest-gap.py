def min_max_distance(positions: list[int], k: int) -> float:
    # Wrong on purpose: put each new station in the middle of the widest gap, one at a time.
    stations = list(positions)
    gaps = [b - a for a, b in zip(stations, stations[1:])]
    largest = max(gaps)
    for added in range(1, k + 1):
        longest = largest
        widest = gaps.index(longest)
        left, right = stations[widest], stations[widest + 1]
        half = longest / 2
        place = left + half
        stations.insert(widest + 1, place)
        gaps[widest:widest + 1] = [half, half]
        largest = max(gaps)
    return largest
