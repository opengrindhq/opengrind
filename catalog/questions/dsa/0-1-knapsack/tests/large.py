"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
CAPACITY = 1000


def random_items(rng):
    # Random values and weights across the full range: the bag fills with a mix of items.
    values = [rng.int(1, 500) for _ in range(N)]
    weights = [rng.int(1, 500) for _ in range(N)]
    return {"values": values, "weights": weights, "capacity": CAPACITY}


def many_fit(rng):
    # Very light items: hundreds of them fit, so almost every choice is possible.
    values = [rng.int(1, 500) for _ in range(N)]
    weights = [rng.int(1, 2) for _ in range(N)]
    return {"values": values, "weights": weights, "capacity": CAPACITY}


def heavy_items(rng):
    # Heavy items: only a few fit in the bag, so the choice of which ones matters most.
    values = [rng.int(1, 500) for _ in range(N)]
    weights = [rng.int(300, 500) for _ in range(N)]
    return {"values": values, "weights": weights, "capacity": CAPACITY}
