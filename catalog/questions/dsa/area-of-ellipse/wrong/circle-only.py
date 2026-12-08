import math


def area_of_ellipse(a: float, b: float) -> float:
    # Wrong on purpose: treats the ellipse as a circle of radius a.
    return math.pi * a * a
