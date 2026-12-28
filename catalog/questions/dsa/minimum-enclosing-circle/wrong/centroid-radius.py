import math


def min_enclosing_circle(xs: list[int], ys: list[int]) -> list[float]:
    # Wrong on purpose: centre on the average point, radius to the farthest point.
    n = len(xs)
    cx = sum(xs) / n
    cy = sum(ys) / n
    r = 0.0
    for x, y in zip(xs, ys):
        dist = math.hypot(x - cx, y - cy)
        r = max(r, dist)
    return [cx, cy, r]
