import math


def point_segment_distance(px: int, py: int, ax: int, ay: int, bx: int, by: int) -> float:
    # Wrong on purpose: only the two endpoints are checked.
    return min(math.hypot(px - ax, py - ay), math.hypot(px - bx, py - by))
