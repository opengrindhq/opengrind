"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 1000


def random_guests(rng):
    return {"happiness": [rng.int(1, N) for _ in range(N)]}


def all_top(rng):
    # Every guest at the top value: the slots must spread out the whole way.
    return {"happiness": [N] * N}


def all_bottom(rng):
    # Every guest at the lowest value: the slots must spread out the whole way.
    return {"happiness": [1] * N}
