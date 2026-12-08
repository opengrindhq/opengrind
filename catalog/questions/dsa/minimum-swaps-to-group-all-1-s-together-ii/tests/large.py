"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def all_ones(rng):
    return {"nums": [1] * N}


def mostly_ones(rng):
    # About 60,000 ones shuffled among the zeros: a large group with many ways to spread out.
    nums = [1] * 60_000 + [0] * 40_000
    rng.shuffle(nums)
    return {"nums": nums}


def few_ones(rng):
    # Three ones far apart in a sea of zeros: the answer depends on where they happen to sit.
    nums = [0] * N
    for p in rng.sample(range(N), 3):
        nums[p] = 1
    return {"nums": nums}
