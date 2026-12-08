"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def _letters(rng, n):
    return "".join(ALPHABET[rng.int(0, 25)] for _ in range(n))


def nested_blocks(rng):
    return {"s": "300[300[" + _letters(rng, 1) + "]]2[" + _letters(rng, 2) + "]" + _letters(rng, 1)}


def random_groups(rng):
    s = ""
    for _ in range(3):
        s += str(rng.int(1, 300)) + "[" + _letters(rng, rng.int(1, 3)) + "]"
    return {"s": s + _letters(rng, rng.int(1, 3))}
