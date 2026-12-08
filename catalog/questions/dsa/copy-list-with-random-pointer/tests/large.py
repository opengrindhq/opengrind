"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def big_random(rng):
    nodes = [[rng.int(-10_000, 10_000), None] for _ in range(N)]
    for node in nodes:
        if rng.int(0, 3) > 0:
            node[1] = rng.int(0, N - 1)
    return {"head": nodes}


def big_duplicates(rng):
    return {"head": [[rng.int(0, 2), rng.int(0, N - 1)] for _ in range(N)]}


def big_chain(rng):
    nodes = [[rng.int(-10_000, 10_000), 0] for _ in range(N)]
    nodes[-1][1] = None
    return {"head": nodes}
