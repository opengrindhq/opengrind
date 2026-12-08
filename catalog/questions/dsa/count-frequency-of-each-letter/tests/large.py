"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def all_z(rng):
    # Every character is z: the largest possible count, 10,000.
    return {"s": "z" * N}


def two_letter_mix(rng):
    # Only m and n, in random order: two big counts and 24 zeros.
    return {"s": "".join("mn"[rng.int(0, 1)] for _ in range(N))}
