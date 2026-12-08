"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_dense(rng):
    # Values packed into a small range, so many harmonious pairs exist.
    return {"nums": [rng.int(-50, 50) for _ in range(N)]}


def random_sparse(rng):
    # Values spread across the whole allowed range, so harmonious pairs are rare.
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def top_of_range(rng):
    # Values at the upper limit and one below it: the answer is the whole list.
    return {"nums": [10**9 if i % 2 == 0 else 10**9 - 1 for i in range(N)]}


def all_equal_large(rng):
    return {"nums": [1000] * N}
