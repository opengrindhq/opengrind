# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_full(rng):
    return {'nums': [rng.int(1, 1_000_000_000) for _ in range(N)]}


def spread_row(rng):
    # Distinct values spread across the whole range, in shuffled order.
    nums = [1 + i * 9_999 for i in range(N)]
    rng.shuffle(nums)
    return {'nums': nums}


def near_top(rng):
    # The largest values allowed, all distinct, listed from the top down.
    return {'nums': [1_000_000_000 - i for i in range(N)]}
