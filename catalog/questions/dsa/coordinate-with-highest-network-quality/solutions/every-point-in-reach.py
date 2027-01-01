import math


def best_coordinate(towers: list[list[int]], radius: int) -> list[int]:
    # No tower reaches past its own spot plus the radius, so every point beyond that has quality 0.
    last_x = max(t[0] for t in towers) + radius
    last_y = max(t[1] for t in towers) + radius
    totals = [[0] * (last_y + 1) for _ in range(last_x + 1)]
    for x in range(last_x + 1):
        for y in range(last_y + 1):
            signals = []
            for tx, ty, q in towers:
                d2 = (x - tx) ** 2 + (y - ty) ** 2
                if d2 <= radius * radius:
                    signals.append(math.floor(q / (1 + math.sqrt(d2))))
                else:
                    signals.append(0)
            totals[x][y] = sum(signals)

    # Read the grid by x, then y, so the first of several equal totals is the one kept.
    best_quality = -1
    best = [0, 0]
    for x in range(last_x + 1):
        for y in range(last_y + 1):
            if totals[x][y] > best_quality:
                best_quality = totals[x][y]
                best = [x, y]
    return best
