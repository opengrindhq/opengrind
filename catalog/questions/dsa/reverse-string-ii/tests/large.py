"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)), "k": rng.int(1, 10_000)}


def whole_text_k(rng):
    # k equals the length, so the single block is the whole string and it reverses in full.
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)), "k": N}


def repeated_letter(rng):
    return {"s": "z" * N, "k": 7}
