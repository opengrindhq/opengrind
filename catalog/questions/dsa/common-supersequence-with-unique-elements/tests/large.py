"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def same_order_row(rng):
    pool = list(range(1, 1_000_001))
    pick = rng.sample(pool, 150000)
    # The first 100,000 numbers form arr1; arr2 starts at 50,000 so the shared block keeps its order.
    return {"arr1": pick[:100000], "arr2": pick[50000:]}


def flipped_row(rng):
    pool = list(range(1, 1_000_001))
    pick = rng.sample(pool, 150000)
    arr2 = pick[50000:]
    # Swap two neighbouring shared numbers so their order disagrees.
    arr2[0], arr2[1] = arr2[1], arr2[0]
    return {"arr1": pick[:100000], "arr2": arr2}


def random_row(rng):
    pool = list(range(1, 1_000_001))
    return {"arr1": rng.sample(pool, 100000), "arr2": rng.sample(pool, 100000)}
