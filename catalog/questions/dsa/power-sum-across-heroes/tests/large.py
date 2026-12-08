"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_STRENGTH = 1_000_000_000


def random_values(rng):
    return {"nums": [rng.int(1, MAX_STRENGTH) for _ in range(N)]}


def all_equal_top(rng):
    return {"nums": [MAX_STRENGTH] * N}


def small_range(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)]}
