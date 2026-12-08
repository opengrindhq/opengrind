"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000
LIMIT = 100_000


def random_values(rng):
    return {"nums": [rng.int(-LIMIT, LIMIT) for _ in range(N)]}


def one_dip(rng):
    # Sorted values with one drop in the middle, which one change can repair.
    values = sorted(rng.int(-LIMIT + 1, LIMIT) for _ in range(N))
    spot = rng.int(2, N - 2)
    values[spot] = values[spot - 1] - 1
    return {"nums": values}


def two_dips(rng):
    # Sorted values with two drops far apart, which one change cannot repair.
    values = sorted(rng.int(-LIMIT + 1, LIMIT) for _ in range(N))
    first = rng.int(2, N // 2 - 1)
    second = rng.int(N // 2 + 1, N - 2)
    values[first] = values[first - 1] - 1
    values[second] = values[second - 1] - 1
    return {"nums": values}
