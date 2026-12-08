"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 100_000
K = 10_000


def random_ops(rng):
    out = []
    for _ in range(K):
        s = rng.int(0, LENGTH - 1)
        out.append([s, rng.int(s, LENGTH - 1), rng.int(-1000, 1000)])
    return {"length": LENGTH, "updates": out}


def full_width(rng):
    # Every update covers the whole row, so every cell ends with the same value.
    return {"length": LENGTH, "updates": [[0, LENGTH - 1, rng.int(-1000, 1000)] for _ in range(K)]}


def sparse(rng):
    # One-cell updates, spread out across the row, with the cells picked at random.
    cells = [i * 10 for i in range(K)]
    rng.shuffle(cells)
    return {"length": LENGTH, "updates": [[c, c, rng.int(-1000, 1000)] for c in cells]}
