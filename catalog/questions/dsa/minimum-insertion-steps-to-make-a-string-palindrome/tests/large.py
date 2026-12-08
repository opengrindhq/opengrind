"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_500(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def near_palindrome_500(rng):
    # A palindrome with one letter moved to its next letter: one mismatch to repair.
    half = [LETTERS[rng.int(0, 25)] for _ in range(N // 2)]
    s = half + half[::-1]
    i = rng.int(0, N - 1)
    s[i] = LETTERS[(LETTERS.index(s[i]) + 1) % 26]
    return {"s": "".join(s)}


def repeat_ab(rng):
    return {"s": "ab" * (N // 2)}
