"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100


def random_full(rng):
    return {"arr": [rng.int(1, 1000) for _ in range(N)]}


def reverse_full(rng):
    # Strictly falling values: the whole array must be reversed.
    return {"arr": [1000 - 9 * i for i in range(N)]}


def extremes_full(rng):
    # Only the two limit values, mixed up.
    vals = [1000] * 50 + [1] * 50
    rng.shuffle(vals)
    return {"arr": vals}
