"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": rng.int(1, 100_000)}


def rising_large(rng):
    # Steady climb, so the answer is the largest of the prefix and the next value.
    return {"nums": [i * 10_000 for i in range(N)], "k": 99_999}


def sparse_large(rng):
    # Almost every value is zero; two values are set at random positions.
    nums = [0] * N
    nums[rng.int(0, N - 1)] = 1_000_000_000
    nums[rng.int(0, N - 1)] = 7
    return {"nums": nums, "k": 50_000}
