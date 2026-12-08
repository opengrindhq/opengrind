"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_full(rng):
    nums = [rng.int(1, 1000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, 2000)}


def all_maximum(rng):
    return {"nums": [1000] * N, "k": 2000}


def tight_limit(rng):
    nums = [rng.int(1, 1000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(2, 60)}
