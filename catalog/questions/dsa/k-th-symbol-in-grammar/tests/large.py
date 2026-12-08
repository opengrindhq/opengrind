"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 30
HALF = 2 ** (N - 1)


def random_position(rng):
    # Any position in row 30, from the first to the last.
    return {"n": N, "k": rng.int(1, HALF)}


def last_symbol(rng):
    # The very last position of the largest row, at the limit.
    return {"n": N, "k": HALF}


def upper_half(rng):
    # A position in the second half of row 30, where the first step is always a flip.
    return {"n": N, "k": HALF // 2 + rng.int(0, HALF // 2 - 1)}
