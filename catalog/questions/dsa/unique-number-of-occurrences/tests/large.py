"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    return {"arr": [rng.int(-1000, 1000) for _ in range(1000)]}


def staircase(rng):
    arr = []
    for k in range(1, 45):
        arr += [k - 1000] * k
    return {"arr": arr}


def shuffled_staircase(rng):
    arr = []
    for k in range(1, 45):
        arr += [k - 1000] * k
    rng.shuffle(arr)
    return {"arr": arr}
