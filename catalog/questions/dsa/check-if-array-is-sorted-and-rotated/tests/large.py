"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def rotated_hundred(rng):
    values = sorted(rng.int(1, 100) for _ in range(100))
    k = rng.int(0, 99)
    return {"nums": values[k:] + values[:k]}


def shuffled_hundred(rng):
    values = list(range(1, 101))
    rng.shuffle(values)
    return {"nums": values}


def ramp_rotated(rng):
    return {"nums": [(i + 37) % 100 + 1 for i in range(100)]}
