"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def two_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def one_letter(rng):
    # A single letter repeated to the limit: the answer is 2 because the count is even.
    return {"s": "k" * N}


def alphabet_repeats(rng):
    # The alphabet repeated, so every letter's count is close to N / 26 and the parities are mixed.
    return {"s": (LETTERS * (N // 26 + 1))[:N]}
