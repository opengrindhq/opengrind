from collections import Counter


def min_groups_for_valid_assignment(balls: list[int]) -> int:
    counts = Counter(balls).values()
    size = min(counts)
    return sum(-(-count // size) for count in counts)
