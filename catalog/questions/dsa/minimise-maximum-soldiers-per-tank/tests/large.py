# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 1000


def random_battalions(rng):
    return {"soldiers": [rng.int(1, 1_000_000) for _ in range(N)], "tanks": 10_000}


def rising_battalions(rng):
    # Sizes climb steadily from 1 to 999,001.
    return {"soldiers": [1 + i * 1000 for i in range(N)], "tanks": 10_000}


def equal_battalions(rng):
    # Every battalion at the limit.
    return {"soldiers": [1_000_000] * N, "tanks": 9_999}


def tight_battalions(rng):
    # Only one spare tank beyond one per battalion.
    return {"soldiers": [rng.int(1, 1_000_000) for _ in range(N)], "tanks": N + 1}
