"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_mix(rng):
    return {"ratings": [rng.int(-10_000, 10_000) for _ in range(N)]}


def wave_row(rng):
    # Big positives and big negatives alternate, so every skip choice matters.
    return {"ratings": [10_000 if i % 2 == 0 else -10_000 for i in range(N)]}


def all_low(rng):
    # Every rating at the lowest limit.
    return {"ratings": [-10_000] * N}
