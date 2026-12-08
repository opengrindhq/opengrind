"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_triple(rng):
    a, b, c = rng.sample(range(1, 101), 3)
    return {"a": a, "b": b, "c": c}


def near_top(rng):
    a, b, c = rng.sample(range(90, 101), 3)
    return {"a": a, "b": b, "c": c}


def ends_and_middle(rng):
    return {"a": 1, "b": rng.int(2, 99), "c": 100}
