"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_values(rng):
    return {"nums": [rng.int(0, 50) for _ in range(N)]}


def all_zeros(rng):
    # Every part can be matched against the next one, so most cuts are counted, and the answer is large.
    return {"nums": [0] * N}


def zero_or_fifty(rng):
    return {"nums": [50 * rng.int(0, 1) for _ in range(N)]}
