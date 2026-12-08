"""Generators for the large tests. Each takes the harness seeded rng and returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    return {"queue": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "k": rng.int(1, N)}


def large_full(rng):
    return {"queue": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "k": N}


def large_small_k(rng):
    return {"queue": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "k": 2}
