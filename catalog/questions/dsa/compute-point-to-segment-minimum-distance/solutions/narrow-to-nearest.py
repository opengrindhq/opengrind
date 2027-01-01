import math


def point_segment_distance(px: int, py: int, ax: int, ay: int, bx: int, by: int) -> float:
    def distance_at(fraction: float) -> float:
        x = ax + fraction * (bx - ax)
        y = ay + fraction * (by - ay)
        return math.hypot(px - x, py - y)

    left, right = 0.0, 1.0
    for _ in range(100):
        third = (right - left) / 3
        first = left + third
        second = right - third
        if distance_at(first) < distance_at(second):
            right = second
        else:
            left = first
    return distance_at((left + right) / 2)
