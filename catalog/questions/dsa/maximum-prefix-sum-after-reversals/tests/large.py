"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"a": [rng.int(1, 1000) for _ in range(N)], "k": rng.int(1, N)}


def rising_row(rng):
    # Values rise steadily from 1 to 1000, so the best choice is spread across the whole row.
    return {"a": [1 + i * 1000 // N for i in range(N)], "k": N // 3}


def full_row(rng):
    # Every value at the limit and k equal to n: the largest possible answer, 100,000 × 1000.
    return {"a": [1000] * N, "k": N}
