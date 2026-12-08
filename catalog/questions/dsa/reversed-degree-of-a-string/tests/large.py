"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def all_zeds(rng):
    # Every letter is z, the smallest weight, so the answer is the smallest possible for this length.
    return {"s": "z" * N}


def all_as(rng):
    # Every letter is a, the largest weight, so the answer is the largest possible for this length.
    return {"s": "a" * N}


def random_letters(rng):
    # A thousand letters chosen at random from the whole alphabet.
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}
