"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_costs(rng):
    return {"costs": [rng.int(1, 100_000) for _ in range(N)], "coins": rng.int(1, 100_000_000)}


def top_costs(rng):
    # Every bar at the highest price, with the largest budget.
    return {"costs": [100_000] * N, "coins": 100_000_000}


def rising_costs(rng):
    # Prices climb steadily from 1 up to the highest price.
    return {"costs": [i * 100_000 // N + 1 for i in range(N)], "coins": 3_000_000}
