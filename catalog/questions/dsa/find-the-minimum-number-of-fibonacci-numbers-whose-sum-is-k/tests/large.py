"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_k(rng):
    # Any k in range.
    return {"k": rng.int(1, 10**9)}


def high_k(rng):
    # Only the largest values, where the sequence of Fibonacci numbers is longest.
    return {"k": rng.int(9 * 10**8, 10**9)}
