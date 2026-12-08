"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def small_random(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(5))}


def eight_random(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(8))}


def eight_abc(rng):
    return {"s": "".join("abc"[rng.int(0, 2)] for _ in range(8))}
