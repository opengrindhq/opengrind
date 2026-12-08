"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_values(rng):
    return {"nums": [rng.int(1, 10**6) for _ in range(N)]}


def one_marker(rng):
    # One 1 among large values: the answer is just the number of other values.
    nums = [rng.int(2, 10**6) for _ in range(N)]
    nums[rng.int(0, N - 1)] = 1
    return {"nums": nums}


def even_only(rng):
    # Every value is even, so no run can ever reach a gcd of 1.
    return {"nums": [2 * rng.int(1, 500000) for _ in range(N)]}
