import math

EPS = 1e-9


def visible_points(points: list[list[int]], angle: int, location: list[int]) -> int:
    # Wrong on purpose: points on the same ray are counted once, as if one direction could hold one point.
    px, py = location
    at_spot = 0
    dirs = set()
    for x, y in points:
        dx, dy = x - px, y - py
        if dx == 0 and dy == 0:
            at_spot += 1
        else:
            dirs.add(round(math.degrees(math.atan2(dy, dx)) % 360, 9))
    dirs = sorted(dirs)
    n = len(dirs)
    doubled = dirs + [d + 360 for d in dirs]
    best = 0
    j = 0
    for i in range(n):
        while j < i + n and doubled[j] - doubled[i] <= angle + EPS:
            j += 1
        best = max(best, j - i)
    return best + at_spot
