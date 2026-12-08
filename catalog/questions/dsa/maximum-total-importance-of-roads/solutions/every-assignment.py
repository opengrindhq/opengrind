from itertools import permutations


def maximum_importance(n: int, roads: list[list[int]]) -> int:
    best = 0
    for values in permutations(range(1, n + 1)):
        total = sum(values[a] + values[b] for a, b in roads)
        best = max(best, total)
    return best
