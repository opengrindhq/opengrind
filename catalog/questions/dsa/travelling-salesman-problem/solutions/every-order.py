from itertools import permutations


def min_tour(dist: list[list[int]]) -> int:
    n = len(dist)
    best = None
    for order in permutations(range(1, n)):
        stops = (0,) + order
        legs = [dist[stops[i]][stops[i + 1]] for i in range(n - 1)]
        out = sum(legs)
        home = dist[stops[-1]][0]
        total = out + home
        if best is None or total < best:
            best = total
    return best
