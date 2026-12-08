"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_binary(rng):
    # Two letters only, so prefixes and suffixes match often enough to matter.
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(500))}


def a_then_b(rng):
    # Starts with a and ends with b, so no happy prefix exists and every length gets checked.
    return {"s": "a" * 99999 + "b"}


def ab_repeated(rng):
    return {"s": "ab" * 50000}


def all_a(rng):
    return {"s": "a" * 100000}
