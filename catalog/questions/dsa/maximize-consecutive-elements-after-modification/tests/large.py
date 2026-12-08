"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 1_000_000


def random_values(rng):
    return {"nums": [rng.int(1, LIMIT) for _ in range(N)]}


def limit_values(rng):
    # Every element is at the largest allowed value.
    return {"nums": [LIMIT] * N}


def dense_values(rng):
    # The values 1 to 100,000 in order, so every element can join one long run.
    return {"nums": [i + 1 for i in range(N)]}
