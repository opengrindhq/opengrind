"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100


def random_row(rng):
    pool = list(range(0, 10001))
    picked = rng.sample(pool, N)
    picked.sort()
    return {'positions': picked}


def spread_row(rng):
    pool = list(range(1, 10000))
    picked = rng.sample(pool, N - 2)
    picked.append(0)
    picked.append(10000)
    picked.sort()
    return {'positions': picked}


def clustered_row(rng):
    low = rng.sample(list(range(0, 50)), 50)
    high = rng.sample(list(range(9950, 10001)), 50)
    picked = low + high
    picked.sort()
    return {'positions': picked}


def small_random(rng):
    pool = list(range(0, 201))
    picked = rng.sample(pool, 30)
    picked.sort()
    return {'positions': picked}
