import math


def point_segment_distance(px: int, py: int, ax: int, ay: int, bx: int, by: int) -> float:
    # Wrong on purpose: it measures to the endless line through A and B, even past an end.
    dx, dy = bx - ax, by - ay
    length_sq = dx * dx + dy * dy
    if length_sq == 0:
        return math.hypot(px - ax, py - ay)
    return abs(dx * (py - ay) - dy * (px - ax)) / math.sqrt(length_sq)
