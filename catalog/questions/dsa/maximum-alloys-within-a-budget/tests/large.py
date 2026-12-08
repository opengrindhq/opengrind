"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_plant(rng):
    return {
        "n": N,
        "k": N,
        "budget": rng.int(0, 10**8),
        "composition": [[rng.int(1, 100) for _ in range(N)] for _ in range(N)],
        "stock": [rng.int(0, 10**8) for _ in range(N)],
        "cost": [rng.int(1, 100) for _ in range(N)],
    }


def full_plant(rng):
    # Every metal at the top of its range: stock covers most of a million alloys, and the budget is the limit.
    return {
        "n": N,
        "k": N,
        "budget": 10**8,
        "composition": [[100] * N for _ in range(N)],
        "stock": [10**8] * N,
        "cost": [100] * N,
    }


def cheap_plant(rng):
    # No stock at all: every unit is bought, so the budget alone decides.
    return {
        "n": N,
        "k": N,
        "budget": 10**8,
        "composition": [[rng.int(1, 100) for _ in range(N)] for _ in range(N)],
        "stock": [0] * N,
        "cost": [1] * N,
    }
