"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def huge_random(rng):
    # Anywhere in the upper range the statement allows.
    return {"n": rng.int(10_000_000, 1_000_000_000)}


def huge_square(rng):
    # A perfect square at a large size, so the answer is its root exactly.
    k = rng.int(10_000, 31_622)
    return {"n": k * k}


def huge_random_low(rng):
    # Large, but below a hundred million.
    return {"n": rng.int(10_000_000, 100_000_000)}
