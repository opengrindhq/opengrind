"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def all_a(rng):
    # Every length of echo is present, so the answer is as large as it gets for this length.
    return {"text": "a" * 2000}


def two_letters(rng):
    # Only two letters, so many stretches repeat and the echoes pile up.
    return {"text": "".join("ab"[rng.int(0, 1)] for _ in range(2000))}


def doubled_block(rng):
    # One random block of 1,000 letters written twice: the whole text is an echo.
    block = "".join(LETTERS[rng.int(0, 25)] for _ in range(1000))
    return {"text": block + block}
