"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_ones(rng):
    # One unbroken run at the full length: the longest possible answer.
    return {"nums": [1] * N}


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def mostly_ones(rng):
    # About one entry in fifty is a 0, so the runs are long but not endless.
    return {"nums": [0 if rng.int(0, 49) == 0 else 1 for _ in range(N)]}
