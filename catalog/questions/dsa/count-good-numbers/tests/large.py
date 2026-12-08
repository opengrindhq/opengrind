"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_huge(rng):
    return {"n": rng.int(10**14, 10**15)}


def random_mid(rng):
    return {"n": rng.int(1, 10**6)}
