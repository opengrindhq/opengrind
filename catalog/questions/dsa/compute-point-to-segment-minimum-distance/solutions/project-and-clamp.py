import math


def point_segment_distance(px: int, py: int, ax: int, ay: int, bx: int, by: int) -> float:
    dx, dy = bx - ax, by - ay
    length_sq = dx * dx + dy * dy
    along = (px - ax) * dx + (py - ay) * dy
    if length_sq == 0 or along <= 0:
        return math.hypot(px - ax, py - ay)
    if along >= length_sq:
        return math.hypot(px - bx, py - by)
    cross = dx * (py - ay) - dy * (px - ax)
    return abs(cross) / math.sqrt(length_sq)
