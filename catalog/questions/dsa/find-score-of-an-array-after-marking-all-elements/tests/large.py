"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_max(rng):
    return {"nums": [rng.int(1, 10**6) for _ in range(N)]}


def rising_max(rng):
    # Values climb in steps of 10, so there are no ties and the walk scores every second position.
    return {"nums": [i * 10 + 1 for i in range(N)]}


def full_max(rng):
    # Every value at the limit: every tie is broken by position alone.
    return {"nums": [10**6] * N}
