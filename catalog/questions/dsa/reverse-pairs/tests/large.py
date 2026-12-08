"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def random_int32(rng):
    return {"nums": [rng.int(-2**31, 2**31 - 1) for _ in range(N)]}


def descending(rng):
    # Strictly falling values, so many pairs qualify and no shortcut skips the work.
    return {"nums": [N - i for i in range(N)]}


def small_range(rng):
    return {"nums": [rng.int(-20, 20) for _ in range(N)]}
