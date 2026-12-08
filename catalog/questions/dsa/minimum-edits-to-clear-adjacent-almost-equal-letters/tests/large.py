"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    return {"word": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def all_z(rng):
    # One long run of the last letter: every neighboring pair clashes.
    return {"word": "z" * N}


def az_pattern(rng):
    # Alternating a and z: no pair clashes, because the alphabet does not wrap around.
    return {"word": "az" * (N // 2)}
