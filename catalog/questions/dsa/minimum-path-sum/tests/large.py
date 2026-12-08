"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 200


def large_random(rng):
    return {"grid": [[rng.int(0, 200) for _ in range(SIZE)] for _ in range(SIZE)]}


def large_all_max(rng):
    # Every cell holds the most it can: every route has 399 cells, so the answer is 399 times 200.
    return {"grid": [[200] * SIZE for _ in range(SIZE)]}
