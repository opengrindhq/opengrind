"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def shuffled(rng):
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "k": rng.int(1, N)}


def ascending(rng):
    # k sits in the middle of a sorted run.
    return {"nums": list(range(1, N + 1)), "k": N // 2}


def descending(rng):
    return {"nums": list(range(N, 0, -1)), "k": 1}
