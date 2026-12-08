import math


def get_min_dist_sum(positions: list[list[int]]) -> float:
    x = sum(p[0] for p in positions) / len(positions)
    y = sum(p[1] for p in positions) / len(positions)
    for _ in range(5000):
        wx = wy = total = 0.0
        for px, py in positions:
            d = math.hypot(px - x, py - y)
            if d < 1e-12:
                continue
            wx += px / d
            wy += py / d
            total += 1 / d
        if total == 0:
            break
        nx, ny = wx / total, wy / total
        moved = abs(nx - x) + abs(ny - y)
        x, y = nx, ny
        if moved < 1e-11:
            break
    return sum(math.hypot(px - x, py - y) for px, py in positions)
