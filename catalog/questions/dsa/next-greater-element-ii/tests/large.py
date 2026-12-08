"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_row(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def falling_row(rng):
    # Every value is below the one before it, so each answer has to wrap all the way round to the first value.
    return {"nums": [1_000_000_000 - i * 200_000 for i in range(N)]}


def one_peak(rng):
    # Small values, then one large value at the end: every other position searches forward to it.
    return {"nums": [rng.int(-100, 100) for _ in range(N - 1)] + [1_000_000_000]}
