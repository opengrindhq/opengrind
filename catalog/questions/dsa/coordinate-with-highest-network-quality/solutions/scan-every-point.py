import math


def best_coordinate(towers: list[list[int]], radius: int) -> list[int]:
    # A point outside the 0 to 50 box can be moved toward it and never lose a tower or any signal.
    best_quality = -1
    best = [0, 0]
    for x in range(51):
        for y in range(51):
            quality = 0
            for tx, ty, q in towers:
                d2 = (x - tx) ** 2 + (y - ty) ** 2
                if d2 <= radius * radius:
                    quality += math.floor(q / (1 + math.sqrt(d2)))
            if quality > best_quality:
                best_quality = quality
                best = [x, y]
    return best
