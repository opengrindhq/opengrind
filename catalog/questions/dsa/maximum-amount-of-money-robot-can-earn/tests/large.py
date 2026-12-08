"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    return {"coins": [[rng.int(-1000, 1000) for _ in range(500)] for _ in range(400)]}


def all_robbers(rng):
    # Every cell holds a robber at the limit, so the tool can stop only two of them.
    return {"coins": [[-1000] * 500 for _ in range(400)]}


def extreme_grid(rng):
    # Every cell is either the largest gain or the largest robbery.
    return {"coins": [[rng.int(0, 1) * 2000 - 1000 for _ in range(500)] for _ in range(400)]}
