import itertools


def hamiltonian_route(xs: list[int], ys: list[int], adjacent: list[list[int]]) -> list[list[int]]:
    n = len(xs)
    for order in itertools.permutations(range(1, n)):
        cycle = (0,) + order + (0,)
        if all(adjacent[a][b] == 1 for a, b in zip(cycle, cycle[1:])):
            return [[xs[i], ys[i]] for i in cycle]
    return [[-1]]
