"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_target(rng):
    return {"target": [rng.int(1, 100) for _ in range(N)]}


def all_max(rng):
    # Every bar at the limit: the answer is the height itself, reached by one long range per unit.
    return {"target": [100_000] * N}


def alternating_peaks(rng):
    # Tall bars alternate with ones, so every tall bar climbs again after each drop.
    return {"target": [40_000 if i % 2 == 0 else 1 for i in range(N)]}
