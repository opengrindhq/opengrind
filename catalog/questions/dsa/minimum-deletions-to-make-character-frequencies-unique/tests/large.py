"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def skewed_counts(rng):
    # Counts are multiples of 75 up to 3,000, so many letters share a count and several must shrink.
    letters = []
    for i in range(26):
        letters.extend(LETTERS[i] * (rng.int(1, 40) * 75))
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def one_letter(rng):
    return {"s": "z" * N}
