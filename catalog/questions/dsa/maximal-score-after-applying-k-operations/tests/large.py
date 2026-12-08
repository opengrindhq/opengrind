"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_big(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": N}


def all_max(rng):
    return {"nums": [1_000_000_000] * N, "k": N}


def small_values(rng):
    return {"nums": [rng.int(1, 10) for _ in range(N)], "k": N}
