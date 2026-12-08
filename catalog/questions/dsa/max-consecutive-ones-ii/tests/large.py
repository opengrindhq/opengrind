"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_bits(rng):
    n = rng.int(1, 40)
    return {"nums": [rng.int(0, 1) for _ in range(n)]}


def random_bits_max(rng):
    return {"nums": [rng.int(0, 1) for _ in range(100000)]}


def long_runs(rng):
    nums = []
    while len(nums) < 100000:
        nums.extend([1] * rng.int(500, 1000))
        nums.append(0)
    return {"nums": nums[:100000]}


def all_ones(rng):
    return {"nums": [1] * 100000}
