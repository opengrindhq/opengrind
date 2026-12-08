import math

EPS = 1e-9


def visible_points(points: list[list[int]], angle: int, location: list[int]) -> int:
    # Wrong on purpose: the window never passes 360 degrees back to 0, so a wedge that straddles east is never counted.
    px, py = location
    at_spot = 0
    dirs = []
    for x, y in points:
        dx, dy = x - px, y - py
        if dx == 0 and dy == 0:
            at_spot += 1
        else:
            dirs.append(math.degrees(math.atan2(dy, dx)) % 360)
    dirs.sort()
    best = 0
    j = 0
    for i in range(len(dirs)):
        j = max(j, i)
        while j < len(dirs) and dirs[j] - dirs[i] <= angle + EPS:
            j += 1
        best = max(best, j - i)
    return best + at_spot
