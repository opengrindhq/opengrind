"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # 1000 numbers spread across the whole range.
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(1000)]}


def high_values(rng):
    # 1000 numbers near the top of the range, so many share their high bits.
    return {"nums": [rng.int(900_000_000, 1_000_000_000) for _ in range(1000)]}


def powers_of_two(rng):
    # 1000 powers of two; repeats of the same power are the only way to get a non-zero AND.
    return {"nums": [1 << rng.int(0, 29) for _ in range(1000)]}
