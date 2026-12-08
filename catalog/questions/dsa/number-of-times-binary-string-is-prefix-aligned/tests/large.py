"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def random_small(rng):
    n = rng.int(5, 30)
    values = list(range(1, n + 1))
    rng.shuffle(values)
    return {"flips": values}


def random_large(rng):
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"flips": values}


def increasing_large(rng):
    # Every step lines up, so the answer is the number of steps.
    return {"flips": list(range(1, N + 1))}


def decreasing_large(rng):
    # Only the last step lines up.
    return {"flips": list(range(N, 0, -1))}
