"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def two_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def long_run(rng):
    # A long block of one letter, then a run of new letters: the brute force restarts from every start in the block.
    return {"s": "a" * 99_990 + "bcdefghijk"}
