"""Generators for large tests. Uses harness rng methods."""

N = 100


def large_valid(rng):
    perm = list(range(1, N + 1))
    rng.shuffle(perm)
    return {"matrix": [[perm[(r + c) % N] for c in range(N)] for r in range(N)]}


def large_invalid_col(rng):
    perm = list(range(1, N + 1))
    rng.shuffle(perm)
    return {"matrix": [list(perm) for _ in range(N)]}
