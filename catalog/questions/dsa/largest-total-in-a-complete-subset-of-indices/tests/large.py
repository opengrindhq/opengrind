"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def top_values(rng):
    # Every value at the limit: the biggest complete set is a long run of sums past 32 bits.
    return {"nums": [1_000_000_000] * N}


def small_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}
