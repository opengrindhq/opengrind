"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_prices(rng):
    return {"length": N, "price": [rng.int(1, 100_000) for _ in range(N)]}


def linear_prices(rng):
    # Every piece sells at the same price per inch, so many ways of cutting tie.
    return {"length": N, "price": [(i + 1) * 100 for i in range(N)]}


def max_prices(rng):
    # Every piece at the price limit: the largest possible answer.
    return {"length": N, "price": [100_000] * N}
