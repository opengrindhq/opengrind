"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_odd(rng):
    return {"arr": [2 * rng.int(0, 499) + 1 for _ in range(1000)]}


def random_mixed(rng):
    return {"arr": [rng.int(1, 1000) for _ in range(1000)]}


def mostly_even(rng):
    arr = []
    for _ in range(1000):
        if rng.int(0, 49) == 0:
            arr.append(2 * rng.int(0, 499) + 1)
        else:
            arr.append(2 * rng.int(1, 500))
    return {"arr": arr}
