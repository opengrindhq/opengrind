"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_number(rng):
    num = rng.int(1, 1_000_000_000)
    return {"num": num, "k": rng.int(1, len(str(num)))}


def mid_number(rng):
    return {"num": rng.int(100_000_000, 999_999_999), "k": rng.int(2, 9)}


def high_number(rng):
    return {"num": rng.int(999_000_000, 1_000_000_000), "k": rng.int(1, 9)}
