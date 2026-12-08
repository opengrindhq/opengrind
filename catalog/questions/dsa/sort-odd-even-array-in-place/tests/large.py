# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_nums(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def all_odd_large(rng):
    # Every value is odd and the order is shuffled, so the odd half is the whole list.
    values = [2 * i + 1 for i in range(N)]
    rng.shuffle(values)
    return {"nums": values}


def descending_large(rng):
    # Consecutive values near the top of the range, mixing odd and even, from largest to smallest.
    return {"nums": [1_000_000_000 - i for i in range(N)]}
