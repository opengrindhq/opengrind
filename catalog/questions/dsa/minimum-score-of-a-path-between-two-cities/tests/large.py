"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def chain_graph(rng):
    # A chain through every city, plus one road closing it into a loop from city 1 to city n.
    roads = [[i, i + 1, rng.int(1, 10_000)] for i in range(1, N)]
    roads.append([1, N, rng.int(1, 10_000)])
    return {"n": N, "roads": roads}


def star_graph(rng):
    # Every city joined only to city 1: one hub with a fan of roads.
    return {"n": N, "roads": [[1, i, rng.int(1, 10_000)] for i in range(2, N + 1)]}


def split_graph(rng):
    # City 1 reaches city 50,000 through a chain, and city n is joined to 50,000 by a road of length 7,777.
    # The rest of the cities form a second chain with roads of length 1 that city 1 can never reach.
    roads = [[i, i + 1, rng.int(5_000, 10_000)] for i in range(1, 50_000)]
    roads.append([50_000, N, 7_777])
    roads += [[i, i + 1, 1] for i in range(50_001, N - 1)]
    return {"n": N, "roads": roads}
