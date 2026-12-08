"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20000


def random_nums(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "k": rng.int(-300, 300)}


def all_ones(rng):
    # Every number is 1, so the pieces of length 10,000 all sum to k.
    return {"nums": [1] * N, "k": 10000}


def zigzag(rng):
    # The running total swings between 1000 and 0, so many pieces sum to 0.
    return {"nums": [1000 if i % 2 == 0 else -1000 for i in range(N)], "k": 0}


def k_at_limit(rng):
    # A target at the edge of its range, which random numbers almost never reach.
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "k": 10000000}
