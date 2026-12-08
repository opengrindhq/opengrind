import math


def best_coordinate(towers: list[list[int]], radius: int) -> list[int]:
    # Wrong on purpose: only the spots where a tower stands are measured.
    best_quality = -1
    best = None
    for sx, sy, _ in towers:
        quality = 0
        for tx, ty, q in towers:
            d2 = (sx - tx) ** 2 + (sy - ty) ** 2
            if d2 <= radius * radius:
                quality += math.floor(q / (1 + math.sqrt(d2)))
        if quality > best_quality or (quality == best_quality and [sx, sy] < best):
            best_quality = quality
            best = [sx, sy]
    return best
