"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, N) for _ in range(N)]}


def all_ones(rng):
    return {"nums": [1] * N}


def permutation(rng):
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums}
