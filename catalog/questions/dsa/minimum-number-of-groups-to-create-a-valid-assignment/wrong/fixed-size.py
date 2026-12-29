from collections import Counter


def min_groups_for_valid_assignment(balls: list[int]) -> int:
    counts = list(Counter(balls).values())
    size = min(counts)
    total = 0
    for count in counts:
        boxes = -(-count // size)
        total += boxes
    return total
