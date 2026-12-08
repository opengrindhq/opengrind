"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, n, alphabet=LETTERS):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(n))


def random_letters(rng):
    return {"s": _word(rng, 100), "target": _word(rng, rng.int(1, 10))}


def binary_letters(rng):
    return {"s": _word(rng, 100, "ab"), "target": _word(rng, 10, "ab")}


def single_letter(rng):
    return {"s": "a" * 100, "target": "a" * 10}
