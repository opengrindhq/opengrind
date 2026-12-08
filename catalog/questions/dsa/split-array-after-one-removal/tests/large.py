"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def mirror_row(rng):
    # Two equal halves around one middle element: removing the middle leaves a true split.
    half = [rng.int(0, 10_000) for _ in range(49_999)]
    return {"nums": half + [rng.int(0, 10_000)] + half + [0]}


def full_row(rng):
    return {"nums": [10_000] * N}
