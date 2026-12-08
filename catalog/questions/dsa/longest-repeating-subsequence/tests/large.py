"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 100


def all_same(rng):
    return {"text": "A" * N}


def two_letters(rng):
    return {"text": "".join("AB"[rng.int(0, 1)] for _ in range(N))}


def alphabet(rng):
    return {"text": "".join(chr(65 + rng.int(0, 25)) for _ in range(N))}


def repeated_block(rng):
    return {"text": "ABCDE" * (N // 5)}
