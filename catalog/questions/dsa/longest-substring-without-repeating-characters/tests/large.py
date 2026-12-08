"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def printable_cycle(rng):
    # All 95 printable ASCII characters in a shuffled order, repeated: the longest run holds all 95.
    chars = [chr(code) for code in range(32, 127)]
    rng.shuffle(chars)
    return {"s": ("".join(chars) * (N // len(chars) + 1))[:N]}


def two_letters(rng):
    # Only two letters: every run longer than two repeats one of them.
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}
