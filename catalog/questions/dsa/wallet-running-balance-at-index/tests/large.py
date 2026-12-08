"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_ledger(rng):
    return {"transactions": [rng.int(-10_000, 10_000) for _ in range(N)], "index": rng.int(0, N - 1)}


def full_credit(rng):
    return {"transactions": [10_000] * N, "index": N - 1}


def alternating(rng):
    return {"transactions": [10_000 if i % 2 == 0 else -10_000 for i in range(N)], "index": N - 2}
