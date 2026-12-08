"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000
LIMIT = 20_000


def ones(rng):
    return {"nums": [1] * N, "l": 3_000, "r": 17_000}


def bits(rng):
    nums = [rng.int(0, 1) for _ in range(N)]
    return {"nums": nums, "l": 2_000, "r": 9_000}


def distinct(rng):
    return {"nums": list(range(1, 200)), "l": 0, "r": 19_900}


def random_sum(rng):
    nums = []
    total = 0
    for _ in range(N):
        value = rng.int(0, 200)
        if total + value <= LIMIT:
            nums.append(value)
            total += value
    left = rng.int(0, 10_000)
    return {"nums": nums, "l": left, "r": rng.int(left, LIMIT)}
