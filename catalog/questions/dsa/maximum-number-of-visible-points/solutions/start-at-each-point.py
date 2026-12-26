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
    best = 0
    # Some best wedge starts at one of the directions, so try each direction as its start.
    for start in dirs:
        # How far counterclockwise each direction is from the start.
        gaps = [(d - start) % 360 for d in dirs]
        seen = 0
        for gap in gaps:
            if gap <= angle + EPS or gap >= 360 - EPS:
                seen += 1
        best = max(best, seen)
    return best + at_spot
