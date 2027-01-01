import math


def area_of_ellipse(a: float, b: float) -> float:
    area = math.pi  # a circle of radius 1
    for stretch in (a, b):
        area *= stretch
    return area
