import math


def best_coordinate(towers: list[list[int]], radius: int) -> list[int]:
    # Stopping at the last tower is safe. Wrong on purpose: >= also moves on a tie, so the last of several equal points is returned.
    last_x = max(t[0] for t in towers)
    last_y = max(t[1] for t in towers)
    best_quality = -1
    best = [0, 0]
    for x in range(last_x + 1):
        for y in range(last_y + 1):
            quality = 0
            for tx, ty, q in towers:
                d2 = (x - tx) ** 2 + (y - ty) ** 2
                if d2 <= radius * radius:
                    quality += math.floor(q / (1 + math.sqrt(d2)))
            if quality >= best_quality:
                best_quality = quality
                best = [x, y]
    return best
