"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def full_range_binary(rng):
    return {"low": 1, "high": 100_000, "zero": 1, "one": 1}


def random_range(rng):
    low = rng.int(1, 100_000)
    high = rng.int(low, 100_000)
    return {"low": low, "high": high, "zero": rng.int(1, low), "one": rng.int(1, low)}


def big_blocks(rng):
    low = rng.int(60_000, 100_000)
    high = rng.int(low, 100_000)
    return {"low": low, "high": high, "zero": rng.int(1, 30_000), "one": rng.int(1, 30_000)}


def one_long_block(rng):
    return {"low": 100_000, "high": 100_000, "zero": 1, "one": 100_000}
