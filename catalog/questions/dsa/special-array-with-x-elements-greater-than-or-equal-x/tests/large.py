"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def planted(rng):
    # Pick x first, then exactly x values at or above it and the rest below it, so x is the answer.
    x = rng.int(1, N)
    high = [rng.int(x, 1000) for _ in range(x)]
    low = [rng.int(0, x - 1) for _ in range(N - x)]
    nums = high + low
    rng.shuffle(nums)
    return {"nums": nums}


def random_values(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def all_zero(rng):
    return {"nums": [0] * N}
