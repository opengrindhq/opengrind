"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LEN = 16


def random_ab(rng):
    # Two letters only: many short palindromes, so many ways to cut.
    return {"s": "".join(chr(97 + rng.int(0, 1)) for _ in range(LEN))}


def random_abc(rng):
    return {"s": "".join(chr(97 + rng.int(0, 2)) for _ in range(LEN))}


def all_same(rng):
    # One repeated letter: every cut is valid, the most ways a 16-letter word can have.
    return {"s": "a" * LEN}
