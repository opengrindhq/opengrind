"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_perm(rng):
    values = list(range(-50_000, 50_000))
    rng.shuffle(values)
    return {"nums": values}


def rising_row(rng):
    return {"nums": list(range(0, N))}


def mountain_row(rng):
    # Values rise to a peak, then fall. Every value is distinct and within the limits.
    up = list(range(1, 50_001))
    down = list(range(N, 50_000, -1))
    return {"nums": up + down}
