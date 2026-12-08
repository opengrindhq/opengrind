"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def limits_full(rng):
    return {"nums": [100] * 100, "k": 100}


def random_mid(rng):
    size = rng.int(40, 100)
    return {"nums": [rng.int(1, 100) for _ in range(size)], "k": rng.int(1, 100)}


def random_full(rng):
    return {"nums": [rng.int(1, 100) for _ in range(100)], "k": rng.int(90, 100)}
