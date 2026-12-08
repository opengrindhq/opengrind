"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The limits are the constraint maximums: 5 * 10^4 people, weights up to 3 * 10^4."""

N = 50_000
LIMIT = 30_000


def random_people(rng):
    return {"people": [rng.int(1, LIMIT) for _ in range(N)], "limit": LIMIT}


def all_light(rng):
    # Everyone weighs 1, so every two people share a boat.
    return {"people": [1] * N, "limit": 3}


def heavy_only(rng):
    # Everyone is heavier than half the limit, so nobody can share: one boat each.
    return {"people": [rng.int(LIMIT // 2 + 1, LIMIT) for _ in range(N)], "limit": LIMIT}
