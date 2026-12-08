from itertools import permutations


def min_tour(dist: list[list[int]]) -> int:
    n = len(dist)
    best = None
    for order in permutations(range(1, n)):
        route = (0,) + order + (0,)
        total = sum(dist[route[i]][route[i + 1]] for i in range(n))
        if best is None or total < best:
            best = total
    return best
