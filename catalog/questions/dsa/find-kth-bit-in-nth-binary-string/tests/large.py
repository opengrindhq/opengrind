"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""


def random_k(rng):
    # Any position in the largest string, chosen at random.
    return {"n": 20, "k": rng.int(1, (1 << 20) - 1)}


def last_bit(rng):
    # The very last position of the largest string.
    return {"n": 20, "k": (1 << 20) - 1}


def right_half(rng):
    # Always in the right half, so the walk goes down through all 20 rounds.
    return {"n": 20, "k": rng.int(1 << 19, (1 << 20) - 1)}
