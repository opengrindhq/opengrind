"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 30_000


def random_letters(rng):
    return {"s": "".join(chr(ord("a") + rng.int(0, 25)) for _ in range(N))}


def two_letter_text(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def four_letter_text(rng):
    return {"s": "".join("acgt"[rng.int(0, 3)] for _ in range(N))}
