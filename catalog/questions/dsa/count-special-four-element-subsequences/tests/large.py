"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_row(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def small_values(rng):
    # Only three values, so many choices match and the answer runs past 32 bits.
    return {"nums": [rng.int(1, 3) for _ in range(N)]}


def all_top(rng):
    # Every value at the limit: every choice with gaps matches.
    return {"nums": [1000] * N}
