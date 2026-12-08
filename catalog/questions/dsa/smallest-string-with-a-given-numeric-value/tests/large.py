"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_mid(rng):
    return {"n": N, "k": rng.int(N, 26 * N)}


def max_all_z(rng):
    # The largest total: every letter is 'z'.
    return {"n": N, "k": 26 * N}


def max_low(rng):
    # Just one point above the smallest total: almost every letter stays 'a'.
    return {"n": N, "k": N + 1}
