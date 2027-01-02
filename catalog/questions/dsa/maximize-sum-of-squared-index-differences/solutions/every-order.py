from itertools import permutations


def max_squared_index_sum(x: list[int]) -> int:
    best = 0
    for order in permutations(x):
        squares = [(v - i) ** 2 for i, v in enumerate(order)]
        total = sum(squares)
        best = max(best, total)
    return best
