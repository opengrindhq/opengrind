"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _text(rng, length):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(length))


def short_window(rng):
    return {"s": _text(rng, N), "k": 1000}


def half_window(rng):
    return {"s": _text(rng, N), "k": 50_000}


def whole_string(rng):
    return {"s": _text(rng, N), "k": N}
