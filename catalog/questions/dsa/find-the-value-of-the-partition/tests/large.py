"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def distinct_random(rng):
    return {"nums": rng.sample(range(1, 10**9 + 1), 100000)}


def many_duplicates(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(100000)]}


def spaced_shuffled(rng):
    nums = [i * 10000 + 1 for i in range(100000)]
    rng.shuffle(nums)
    return {"nums": nums}
