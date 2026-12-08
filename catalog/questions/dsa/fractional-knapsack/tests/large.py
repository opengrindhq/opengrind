"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_items(rng):
    values = [rng.int(1, 10_000) for _ in range(N)]
    weights = [rng.int(1, 10_000) for _ in range(N)]
    # About half the total weight fits, so the last item is cut.
    return {"values": values, "weights": weights, "capacity": rng.int(1, 500_000_000)}


def equal_items(rng):
    # Every item at the limit, and the capacity is exactly their total weight: everything fits.
    return {"values": [10_000] * N, "weights": [10_000] * N, "capacity": 1_000_000_000}


def unit_capacity(rng):
    # The knapsack holds one unit: the answer is the best single unit of any item.
    values = [rng.int(1, 10_000) for _ in range(N)]
    weights = [rng.int(1, 10_000) for _ in range(N)]
    return {"values": values, "weights": weights, "capacity": 1}
