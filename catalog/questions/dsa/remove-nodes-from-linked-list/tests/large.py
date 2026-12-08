"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_list(rng):
    return {"head": [rng.int(1, 100_000) for _ in range(N)]}


def zigzag(rng):
    # The smallest and largest values alternate, so every small node goes and every large one stays.
    return {"head": [1 if i % 2 == 0 else 100_000 for i in range(N)]}


def rising(rng):
    # Values climb from 1 to the limit, so only the last node is left.
    return {"head": [i + 1 for i in range(N)]}
