from itertools import permutations


def max_circular_sum(arr: list[int]) -> int:
    values = sorted(arr)
    n = len(values)
    best = 0
    # A circle has no start, so the first value can stay where it is.
    for rest in permutations(values[1:]):
        order = values[:1] + list(rest)
        gaps = [abs(order[i] - order[(i + 1) % n]) for i in range(n)]
        total = sum(gaps)
        best = max(best, total)
    return best
