"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 1000


def random_full(rng):
    # 1000 queries, each any value from 1 to 1000, so repeats are common.
    return {"queries": [rng.int(1, M) for _ in range(M)], "m": M}


def permutation_full(rng):
    # Every value once, in a shuffled order: the queries never repeat.
    values = list(range(1, M + 1))
    rng.shuffle(values)
    return {"queries": values, "m": M}


def same_value_full(rng):
    # The same value over and over: the answer is 999 once, then 0 every time.
    return {"queries": [M] * M, "m": M}
