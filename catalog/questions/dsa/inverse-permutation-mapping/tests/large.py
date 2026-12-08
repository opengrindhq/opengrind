"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pair(rng):
    a = list(range(1, N + 1))
    b = list(range(1, N + 1))
    rng.shuffle(a)
    rng.shuffle(b)
    return {"a": a, "b": b}


def reverse_pair(rng):
    # The right side is the left side read backwards.
    return {"a": list(range(1, N + 1)), "b": list(range(N, 0, -1))}


def shift_pair(rng):
    # The right side is the left side rotated by one place.
    return {"a": list(range(1, N + 1)), "b": list(range(2, N + 1)) + [1]}
