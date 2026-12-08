"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def max_n(rng):
    # The largest allowed n.
    return {"n": N}


def random_large(rng):
    return {"n": rng.int(90_000, 99_999)}


def random_mid(rng):
    return {"n": rng.int(20_000, 60_000)}
