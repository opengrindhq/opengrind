"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000
LIMIT = 10**9


def random_values(rng):
    return {"nums": [rng.int(-LIMIT, LIMIT) for _ in range(N)]}


def falling_values(rng):
    # Strictly falling in steps of 20,000, from the top of the range down to the bottom.
    return {"nums": [LIMIT - i * 20000 for i in range(N)]}


def zigzag_values(rng):
    # The two extremes alternate, so many neighbouring sums are exactly 0.
    return {"nums": [-LIMIT if i % 2 == 0 else LIMIT for i in range(N)]}
