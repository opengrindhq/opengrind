"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_items(rng):
    return {
        "values": [rng.int(1, 500) for _ in range(N)],
        "weights": [rng.int(1, 500) for _ in range(N)],
        "capacity": 1000,
    }


def small_weights(rng):
    # Light items: many copies fit, so the answer depends on nearly every item.
    return {
        "values": [rng.int(1, 500) for _ in range(N)],
        "weights": [rng.int(1, 20) for _ in range(N)],
        "capacity": 1000,
    }


def equal_values(rng):
    # Every item is worth the most possible; the weights climb from 1 to 500.
    return {"values": [500] * N, "weights": [i + 1 for i in range(N)], "capacity": 1000}
