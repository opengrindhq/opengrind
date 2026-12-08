"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(1, 100) for _ in range(N)]}


def all_ones(rng):
    # A run's total is its length, so about half of the roughly 5 billion runs (those of odd length) are odd.
    return {"arr": [1] * N}


def all_hundreds(rng):
    # Every total is even, so the answer is zero.
    return {"arr": [100] * N}


def few_odd(rng):
    # Even numbers everywhere except one odd number at a random place.
    arr = [2 * rng.int(1, 50) for _ in range(N)]
    arr[rng.int(0, N - 1)] = 2 * rng.int(0, 49) + 1
    return {"arr": arr}
