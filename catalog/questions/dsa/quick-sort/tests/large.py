"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_big(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(20_000)]}


def many_duplicates(rng):
    return {"nums": [rng.int(-50, 50) for _ in range(20_000)]}


def sorted_run(rng):
    # Already in order: with the rightmost value as pivot, each pass peels off one value.
    return {"nums": list(range(1, 1_201))}
