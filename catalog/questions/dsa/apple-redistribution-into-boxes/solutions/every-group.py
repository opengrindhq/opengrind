from itertools import combinations


def minimum_boxes(apple: list[int], capacity: list[int]) -> int:
    need = sum(apple)
    m = len(capacity)
    for count in range(1, m + 1):
        for group in combinations(range(m), count):
            sizes = [capacity[box] for box in group]
            held = sum(sizes)
            if held >= need:
                return count
    return m
