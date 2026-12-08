"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _letters(rng, count):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(count))


def stray_letter(rng):
    # One letter, a palindrome half, one middle letter, the mirrored half, and nothing else: N letters in all.
    half = _letters(rng, 49_999)
    return {"s": LETTERS[rng.int(0, 25)] + half + LETTERS[rng.int(0, 25)] + half[::-1]}


def random_letters(rng):
    return {"s": _letters(rng, N)}


def same_letters(rng):
    return {"s": LETTERS[rng.int(0, 25)] * N}
