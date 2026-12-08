"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def full_row(rng):
    # Every number at the limit: the answer is one number, since two in a row cancel out.
    return {"nums": [100_000] * N}


def random_row(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def rising_row(rng):
    return {"nums": [i + 1 for i in range(N)]}


def falling_row(rng):
    return {"nums": [N - i for i in range(N)]}
