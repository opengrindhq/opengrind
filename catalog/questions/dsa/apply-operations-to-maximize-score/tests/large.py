"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000
TOP = 100_000
MAX_K = 10**9


def random_values(rng):
    return {"nums": [rng.int(1, TOP) for _ in range(N)], "k": rng.int(1, MAX_K)}


def same_prime(rng):
    # 99991 is prime, so every element ties and the smallest index always wins its block.
    return {"nums": [99991] * N, "k": rng.int(1, MAX_K)}


def small_k(rng):
    return {"nums": [rng.int(1, TOP) for _ in range(N)], "k": rng.int(1, 1000)}
