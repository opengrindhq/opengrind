from collections import Counter


def min_equalize_cost(a: list[int], b: list[int]) -> int:
    counts = Counter(a)
    counts.subtract(b)
    total = 0
    for value, diff in counts.items():
        if diff % 2:
            return -1
        gap = abs(diff)
        crossing = gap // 2
        cost = crossing * value
        total += cost
    return total
