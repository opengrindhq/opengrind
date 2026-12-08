"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LOW, HIGH = -10_000, 10_000


def random_values(rng):
    arr = [rng.int(LOW, HIGH) for _ in range(N)]
    return {"arr": arr, "difference": rng.int(LOW, HIGH)}


def full_cycle(rng):
    # The values count up from -10,000 to 10,000 and then start again, so the longest chain with difference 1
    # runs through the whole first cycle.
    arr = [LOW + i % (HIGH - LOW + 1) for i in range(N)]
    return {"arr": arr, "difference": 1}


def random_zero_step(rng):
    return {"arr": [rng.int(LOW, HIGH) for _ in range(N)], "difference": 0}
