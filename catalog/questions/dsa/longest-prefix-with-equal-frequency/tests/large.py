"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def permutation_values(rng):
    # Every value from 1 to 100,000 exactly once, in random order: every prefix is good.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"nums": values}


def dominant_then_one(rng):
    # One value repeated all the way to the last place, then a single different value.
    return {"nums": [100_000] * (N - 1) + [1]}
