"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 30000


def random_mix(rng):
    nums = [rng.int(-10000, 10000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(2, 10000)}


def top_k(rng):
    nums = [rng.int(-10000, 10000) for _ in range(N)]
    return {"nums": nums, "k": 10000}


def all_max(rng):
    return {"nums": [10000] * N, "k": 2}
