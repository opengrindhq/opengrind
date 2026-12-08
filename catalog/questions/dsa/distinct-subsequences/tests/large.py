"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def all_a(rng):
    # One letter only: every choice of three of the thousand a's spells the word, so the answer is large.
    return {"s": "a" * 1000, "t": "aaa"}


def binary_medium(rng):
    # Two letters at random, with a short word to spell.
    s = "".join("ab"[rng.int(0, 1)] for _ in range(1000))
    t = "".join("ab"[rng.int(0, 1)] for _ in range(3))
    return {"s": s, "t": t}


def random_letters(rng):
    # All English lowercase letters at random, with a four-letter word.
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(1000))
    t = "".join(LETTERS[rng.int(0, 25)] for _ in range(4))
    return {"s": s, "t": t}


def deep_random(rng):
    # All lowercase letters at random, with a six-letter word: deep enough to overflow a naive recursion.
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(1000))
    t = "".join(LETTERS[rng.int(0, 25)] for _ in range(6))
    return {"s": s, "t": t}
