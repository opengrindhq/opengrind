"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    return {"nums": [rng.int(-100_000, 100_000) for _ in range(N)]}


def extremes_heavy(rng):
    # Most entries are one of three values, the two limits and zero, so the answer stays small.
    return {"nums": [(-100_000, 0, 100_000)[rng.int(0, 2)] for _ in range(N)]}


def rising_steps(rng):
    # Every value is different and evenly spaced, so every entry but the two ends counts.
    return {"nums": [i * 1_000 - 50_000 for i in range(N)]}
