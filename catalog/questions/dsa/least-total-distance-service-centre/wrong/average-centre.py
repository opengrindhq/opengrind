import math


def get_min_dist_sum(positions: list[list[int]]) -> float:
    # Wrong on purpose: put the centre at the average position.
    x = sum(p[0] for p in positions) / len(positions)
    y = sum(p[1] for p in positions) / len(positions)
    return sum(math.hypot(px - x, py - y) for px, py in positions)
