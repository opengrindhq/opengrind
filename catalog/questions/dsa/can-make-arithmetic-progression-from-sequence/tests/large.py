"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def arithmetic_shuffled(rng):
    # A true progression, shuffled. Its span stays inside the value limits.
    start = rng.int(-1000, 1000)
    step = rng.int(-999, 999)
    values = [start + i * step for i in range(N)]
    rng.shuffle(values)
    return {"arr": values}


def arithmetic_near(rng):
    # The same kind of list, with one number nudged, so it almost fits but does not.
    start = rng.int(-1000, 1000)
    step = rng.int(-999, 999)
    values = [start + i * step for i in range(N)]
    rng.shuffle(values)
    values[-1] += 1
    return {"arr": values}


def random_values(rng):
    # Numbers chosen at random across the whole range: no progression in practice.
    return {"arr": [rng.int(-1000000, 1000000) for _ in range(N)]}
