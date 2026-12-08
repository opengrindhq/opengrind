"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ,."


def _text(rng):
    return "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(N))


def random_text(rng):
    return {"s": _text(rng), "num_rows": rng.int(1, N)}


def rows_at_limit(rng):
    # As many rows as the limit allows: the zigzag never bounces, so the text comes back unchanged.
    return {"s": _text(rng), "num_rows": N}


def two_rows(rng):
    return {"s": _text(rng), "num_rows": 2}
