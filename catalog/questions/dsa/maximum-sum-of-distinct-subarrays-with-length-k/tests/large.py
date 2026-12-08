"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_small(rng):
    n = rng.int(1, 12)
    nums = [rng.int(1, 6) for _ in range(n)]
    return {"nums": nums, "k": rng.int(1, n)}


def dense_duplicates(rng):
    # Only three values, so almost every run repeats one of them.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": rng.int(2, 3)}


def permutation_large(rng):
    # Every value is different, so every run counts; the run length is large enough to rule out a slow scan.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "k": rng.int(40_000, 60_000)}


def permutation_full(rng):
    # The whole permutation as one run: the sum is 5,000,050,000, which does not fit in 32 bits.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "k": N}


def all_equal_large(rng):
    return {"nums": [5] * N, "k": 2}
