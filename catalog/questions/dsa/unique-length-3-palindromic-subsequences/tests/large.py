"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def one_letter(rng):
    # The longest word, one letter repeated: every palindrome is the same word.
    return {"s": "q" * N}


def alphabet_cycle(rng):
    # The alphabet over and over, so each letter appears about 3,846 times, spread across the word.
    return {"s": (LETTERS * (N // 26 + 1))[:N]}


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}
