"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_small_range(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)], "min_k": 1, "max_k": 50}


def all_max(rng):
    return {"nums": [1_000_000] * N, "min_k": 1_000_000, "max_k": 1_000_000}


def sparse_bounds(rng):
    nums = []
    for _ in range(N):
        if rng.int(1, 100) > 1:
            nums.append(rng.int(2, 999))
        else:
            nums.append(1 if rng.int(0, 1) == 0 else 1_000_000)
    return {"nums": nums, "min_k": 1, "max_k": 1_000_000}
