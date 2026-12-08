"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20_000


def small_values(rng):
    # Only three different values in the whole array, and k is the most of them.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": 3}


def all_same(rng):
    # One value repeated: every subarray has exactly one value.
    return {"nums": [N] * N, "k": 1}


def wide_values(rng):
    nums = [rng.int(1, N) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, N)}
