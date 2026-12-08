"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def shuffled_all(rng):
    # Every value from 1 to 100, in random order.
    values = list(range(1, 101))
    rng.shuffle(values)
    return {"nums": values}


def max_at_ends(rng):
    # 100 first, 1 last, and the values 2 to 99 shuffled in between.
    middle = list(range(2, 100))
    rng.shuffle(middle)
    return {"nums": [100] + middle + [1]}
