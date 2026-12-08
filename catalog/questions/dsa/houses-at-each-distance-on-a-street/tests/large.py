"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def big_cycle(rng):
    return {"n": 100, "x": 1, "y": 100}


def random_street(rng):
    return {"n": 100, "x": rng.int(1, 100), "y": rng.int(1, 100)}


def loop_at_end(rng):
    return {"n": 100, "x": 100, "y": 100}
