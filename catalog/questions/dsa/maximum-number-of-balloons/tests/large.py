"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
NO_B = "acdefghijklmnopqrstuvwxyz"


def random_text(rng):
    return {"text": "".join(LETTERS[rng.int(0, 25)] for _ in range(10_000))}


def no_b_text(rng):
    return {"text": "".join(NO_B[rng.int(0, 24)] for _ in range(10_000))}


def long_balloons(rng):
    # 1,428 copies of the word back to back: 9,996 letters, just under the limit.
    return {"text": "balloon" * 1428}
