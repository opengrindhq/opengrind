import math


def solve_quadratic(a: int, b: int, c: int) -> list[int]:
    d = b * b - 4 * a * c
    if d < 0:
        return [-1, -1]
    s = math.sqrt(d)
    r1 = (-b + s) / (2 * a)
    r2 = (-b - s) / (2 * a)
    return [math.floor(max(r1, r2)), math.floor(min(r1, r2))]
