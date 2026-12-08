import math


def min_enclosing_circle(xs: list[int], ys: list[int]) -> list[float]:
    # Wrong on purpose: centre on the average point, radius to the farthest point.
    n = len(xs)
    cx = sum(xs) / n
    cy = sum(ys) / n
    r = max(math.hypot(x - cx, y - cy) for x, y in zip(xs, ys))
    return [cx, cy, r]
