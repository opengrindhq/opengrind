"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 16


def small_alphabet(rng):
    # Two letters only, so pieces repeat a lot.
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def four_letters(rng):
    return {"s": "".join("pqrs"[rng.int(0, 3)] for _ in range(N))}


def mixed_letters(rng):
    return {"s": "".join("lmno"[rng.int(0, 3)] + "x" * rng.int(0, 1) for _ in range(N))[:N]}
