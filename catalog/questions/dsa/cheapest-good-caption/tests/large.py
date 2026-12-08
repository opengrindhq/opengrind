"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_letters(rng):
    return {"caption": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def repeated_letter(rng):
    # Already good: one run of 50,000 m's, so the answer is the caption itself.
    return {"caption": "m" * N}


def far_apart_pattern(rng):
    # Neighbours are as far apart as possible, so every letter is expensive to keep.
    return {"caption": "az" * (N // 2)}
