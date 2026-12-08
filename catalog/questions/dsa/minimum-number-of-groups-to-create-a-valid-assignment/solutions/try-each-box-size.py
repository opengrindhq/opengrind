from collections import Counter


def min_groups_for_valid_assignment(balls: list[int]) -> int:
    counts = list(Counter(balls).values())
    best = len(balls)
    for size in range(1, min(counts) + 1):
        total = 0
        for count in counts:
            boxes = -(-count // (size + 1))  # fewest boxes this number can use
            if boxes * size > count:
                break
            total += boxes
        else:
            best = min(best, total)
    return best
