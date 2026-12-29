from collections import Counter


def min_groups_for_valid_assignment(balls: list[int]) -> int:
    counts = list(Counter(balls).values())
    best = len(balls)
    for size in range(1, min(counts) + 1):
        most = size + 1  # no box may hold more than this
        total = 0
        for count in counts:
            boxes = -(-count // most)  # fewest boxes, rounded up
            total += boxes
            spare = count - boxes * size  # balls left once every box holds size
            if spare < 0:
                break
        else:
            best = min(best, total)
    return best
