"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def all_hundreds(rng):
    return {"nums": [100] * N}


def every_value_twice(rng):
    # The values 1 to 50, each appearing exactly twice, in increasing order.
    return {"nums": [i // 2 + 1 for i in range(N)]}


def random_pairs(rng):
    # Fifty different values, each appearing exactly twice, shuffled.
    values = rng.sample(list(range(1, 101)), 50)
    nums = values + values
    rng.shuffle(nums)
    return {"nums": nums}


def random_spread(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}
