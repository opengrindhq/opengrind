"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"fruits": [rng.int(0, 10_000) for _ in range(N)], "seconds": rng.int(1, 100_000)}


def rising_row(rng):
    # Fruit rises steadily around the circle, so the best run is near the top end.
    return {"fruits": [i * 10_000 // N for i in range(N)], "seconds": 50_000}


def full_row(rng):
    # Every tree at the limit, with more time than the circle needs.
    return {"fruits": [10_000] * N, "seconds": 1_000_000_000}
