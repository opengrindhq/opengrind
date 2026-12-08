"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def all_even(rng):
    # Every value is even, so every pair shares the factor 2 and the answer is true.
    return {"nums": [2 * rng.int(1, 50_000) for _ in range(N)]}


def prime_island(rng):
    # 99,991 is prime and no other value is a multiple of it, so it can't be reached: the answer is false.
    nums = [2 * rng.int(1, 49_000) for _ in range(N - 1)] + [99_991]
    rng.shuffle(nums)
    return {"nums": nums}


def random_no_ones(rng):
    # No 1s, so the answer depends on how the values link, not on a 1 being present.
    return {"nums": [rng.int(2, 100_000) for _ in range(N)]}
