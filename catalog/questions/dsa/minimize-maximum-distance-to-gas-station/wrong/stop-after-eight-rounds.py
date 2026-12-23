import math


def min_max_distance(positions: list[int], k: int) -> float:
    # Wrong on purpose: the right search, stopped long before the range is as narrow as the answer needs.
    gaps = [b - a for a, b in zip(positions, positions[1:])]
    low, high = 0.0, float(positions[-1] - positions[0])
    rounds = 8
    for attempt in range(1, rounds + 1):
        mid = (low + high) / 2
        stations = [math.ceil(gap / mid) - 1 for gap in gaps]
        needed = sum(stations)
        if needed <= k:
            high = mid
        else:
            low = mid
    return high
