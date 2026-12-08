"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 2000


def random_letters(rng):
    # Any lowercase letter at random: the count runs far past the modulus, so the answer wraps.
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(LENGTH))}


def all_z(rng):
    # One letter repeated to the limit: every different string is a run of z's.
    return {"s": "z" * LENGTH}


def two_letters(rng):
    # Only a and b, so there are many repeats and the number of different strings stays large.
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(LENGTH))}
