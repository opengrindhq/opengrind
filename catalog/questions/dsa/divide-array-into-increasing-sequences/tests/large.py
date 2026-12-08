"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 200000


def random_row(rng):
    nums = [rng.int(1, 1000000) for _ in range(N)]
    nums.sort()
    return {"nums": nums, "k": rng.int(40000, 50000)}


def dense_row(rng):
    # 60,000 copies of the largest value: at least 60,000 subsequences of 4 cannot fit.
    nums = [rng.int(1, 999999) for _ in range(140000)] + [1000000] * 60000
    nums.sort()
    return {"nums": nums, "k": 4}


def distinct_row(rng):
    # Strictly increasing values, all distinct, reaching the top of the range.
    nums = [i * 5 + rng.int(1, 5) for i in range(N)]
    return {"nums": nums, "k": rng.int(2, N)}
