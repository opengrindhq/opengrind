"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_costs(rng):
    return {
        "regular": [rng.int(1, 10_000) for _ in range(N)],
        "express": [rng.int(1, 10_000) for _ in range(N)],
        "express_cost": rng.int(0, 10_000),
    }


def rising_costs(rng):
    # Regular fares rise along the line while express fares fall, so the best switch point is in the middle.
    regular = [1 + i * 9_999 // N for i in range(N)]
    express = [10_000 - i * 9_999 // N for i in range(N)]
    return {"regular": regular, "express": express, "express_cost": 5_000}


def full_costs(rng):
    # Every fare at the limit, so the answers are as large as they can get.
    return {"regular": [10_000] * N, "express": [10_000] * N, "express_cost": 10_000}
