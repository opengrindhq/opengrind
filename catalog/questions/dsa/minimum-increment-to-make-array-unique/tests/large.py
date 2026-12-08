"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, 100_000) for _ in range(N)]}


def distinct_values(rng):
    nums = list(range(N))
    rng.shuffle(nums)
    return {"nums": nums}


def pile_up(rng):
    nums = [100_000] * 300 + [rng.int(0, 100_000) for _ in range(N - 300)]
    rng.shuffle(nums)
    return {"nums": nums}
