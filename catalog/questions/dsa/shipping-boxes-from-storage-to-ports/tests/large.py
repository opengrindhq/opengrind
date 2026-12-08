"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 100_000


def random_queue(rng):
    return {
        "boxes": [[rng.int(1, LIMIT), rng.int(1, 1000)] for _ in range(N)],
        "ports_count": LIMIT,
        "max_boxes": 300,
        "max_weight": LIMIT,
    }


def ping_pong_queue(rng):
    # Ports alternate between the first and the last, so every neighbour pair is a long trip.
    return {
        "boxes": [[1 if i % 2 == 0 else LIMIT, 1 + i % 50] for i in range(N)],
        "ports_count": LIMIT,
        "max_boxes": 1000,
        "max_weight": 5000,
    }


def heavy_queue(rng):
    return {
        "boxes": [[rng.int(1, LIMIT), LIMIT] for _ in range(N)],
        "ports_count": LIMIT,
        "max_boxes": LIMIT,
        "max_weight": LIMIT,
    }
