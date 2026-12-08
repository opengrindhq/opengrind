import math


def min_max_distance(positions: list[int], k: int) -> float:
    low, high = 0.0, float(positions[-1] - positions[0])
    for _ in range(100):
        mid = (low + high) / 2
        needed = 0
        for a, b in zip(positions, positions[1:]):
            needed += math.ceil((b - a) / mid) - 1
        if needed <= k:
            high = mid
        else:
            low = mid
    return high
