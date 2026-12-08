"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_gains(rng):
    return {"gain": [rng.int(-100, 100) for _ in range(N)]}


def max_climb(rng):
    # Every step climbs as much as allowed.
    return {"gain": [100] * N}


def all_drop(rng):
    # Every step descends as much as allowed, so the starting point is the highest.
    return {"gain": [-100] * N}


def rise_then_fall(rng):
    # Climb to the middle of the trail, then descend back: the peak is not at the end.
    return {"gain": [100] * (N // 2) + [-100] * (N // 2)}
