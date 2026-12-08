"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_row(rng):
    return {"nums": [rng.int(1, 3) for _ in range(N)]}


def blocks_shuffled(rng):
    nums = [1] * 40 + [2] * 30 + [3] * 30
    rng.shuffle(nums)
    return {"nums": nums}


def threes_then_twos_then_ones(rng):
    return {"nums": [3] * 34 + [2] * 33 + [1] * 33}


def all_ones(rng):
    return {"nums": [1] * N}
