"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_k7(rng):
    return {"n": 50, "k": 7}


def large_k23(rng):
    return {"n": 50, "k": 23}


def large_k49(rng):
    return {"n": 50, "k": 49}
