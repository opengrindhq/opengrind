"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # 1000 numbers, each from 1 to 10000.
    return {"nums": [rng.int(1, 10000) for _ in range(1000)]}


def all_maximum(rng):
    # 1000 numbers, every one at the largest allowed value.
    return {"nums": [10000] * 1000}
