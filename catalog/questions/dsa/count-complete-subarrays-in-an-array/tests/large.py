"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_values(rng):
    # Values spread over the whole range at full length, so most values appear several times.
    return {"nums": [rng.int(1, 2000) for _ in range(N)]}


def all_max(rng):
    # One value at the top of its range, repeated: every stretch is complete.
    return {"nums": [2000] * N}


def repeating_block(rng):
    # Two hundred different values in a random order, repeated five times.
    block = rng.sample(range(1, 2001), 200)
    return {"nums": block * 5}
