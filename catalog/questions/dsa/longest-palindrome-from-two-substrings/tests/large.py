"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def long_all_a(rng):
    return {"s": "a" * 1000, "t": "a" * 1000}


def long_two_letters(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(1000))
    t = "".join("ab"[rng.int(0, 1)] for _ in range(1000))
    return {"s": s, "t": t}


def long_reversed(rng):
    # t is s read backwards, so the two pieces can join into a palindrome of the full length.
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(1000))
    return {"s": s, "t": s[::-1]}
