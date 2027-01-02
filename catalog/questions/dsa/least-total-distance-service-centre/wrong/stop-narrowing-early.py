import math


def get_min_dist_sum(positions: list[list[int]]) -> float:
    # Wrong on purpose: the right search, stopped while the range of x is still wide.
    # On each upright line it simply tries y in steps of a hundredth. Shown values are rounded, for reading.
    bottom = min(py for _, py in positions)
    top = max(py for _, py in positions)
    steps = 100 * (top - bottom) + 1
    start = low = min(px for px, _ in positions)
    end = high = max(px for px, _ in positions)
    rounds = 5
    for turn in range(1, rounds + 1):
        a = round(low + (high - low) / 3, 2)
        b = round(high - (high - low) / 3, 2)
        total_a, y_a = min((round(sum(math.hypot(px - a, py - bottom - i / 100) for px, py in positions), 2), bottom + i / 100) for i in range(steps))
        total_b, y_b = min((round(sum(math.hypot(px - b, py - bottom - i / 100) for px, py in positions), 2), bottom + i / 100) for i in range(steps))
        if total_a <= total_b:
            high = b
        else:
            low = a
    middle = (low + high) / 2
    return min(sum(math.hypot(px - middle, py - bottom - i / 100) for px, py in positions) for i in range(steps))
