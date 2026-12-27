import itertools


def hamiltonian_route(xs: list[int], ys: list[int], adjacent: list[list[int]]) -> list[list[int]]:
    n = len(xs)
    for order in itertools.permutations(range(1, n)):
        cycle = (0,) + order + (0,)
        driven = 0
        while driven < n and adjacent[cycle[driven]][cycle[driven + 1]] == 1:
            driven += 1
        if driven == n:
            return [[xs[i], ys[i]] for i in cycle]
    return [[-1]]
