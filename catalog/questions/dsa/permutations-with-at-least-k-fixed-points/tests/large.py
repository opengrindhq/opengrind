"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N_MAX = 10 ** 15


def random_big(rng):
    n = rng.int(10 ** 14, N_MAX - 1)
    return {"n": n, "k": n - rng.int(0, 4)}


def full_big(rng):
    # The largest allowed n, with the most unfixed positions allowed.
    return {"n": N_MAX, "k": N_MAX - 4}


def all_fixed_big(rng):
    # The largest allowed n, with every position fixed.
    return {"n": N_MAX, "k": N_MAX}
