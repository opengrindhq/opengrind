import math

EPS = 1e-9


def visible_points(points: list[list[int]], angle: int, location: list[int]) -> int:
    px, py = location
    at_spot = 0
    dirs = []
    for x, y in points:
        dx, dy = x - px, y - py
        if dx == 0 and dy == 0:
            at_spot += 1  # always seen, whichever way the watcher faces
        else:
            dirs.append(math.degrees(math.atan2(dy, dx)) % 360)
    dirs.sort()
    n = len(dirs)
    # Each direction again a full turn later, so a wedge can pass east.
    doubled = dirs + [d + 360 for d in dirs]
    best = 0
    j = 0
    for i in range(n):
        start = doubled[i]
        edge = start + angle
        while j < i + n and doubled[j] <= edge + EPS:
            j += 1
        seen = j - i
        best = max(best, seen)
    return best + at_spot
