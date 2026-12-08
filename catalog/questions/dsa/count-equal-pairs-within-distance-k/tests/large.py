"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def all_equal_max(rng):
    # Every value is the same and k reaches the end, so every pair counts: the largest possible answer.
    return {"code": [7] * N, "k": N}


def random_small_k(rng):
    return {"code": [rng.int(0, 9) for _ in range(N)], "k": rng.int(1, 50)}


def wide_values(rng):
    return {"code": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "k": 100_000}
