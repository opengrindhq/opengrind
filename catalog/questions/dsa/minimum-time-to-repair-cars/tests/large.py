"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000
CARS = 1_000_000


def random_ranks(rng):
    return {"ranks": [rng.int(1, 100) for _ in range(N)], "cars": CARS}


def top_ranks(rng):
    # Every mechanic has the highest rank, so each one repairs ten cars.
    return {"ranks": [100] * N, "cars": CARS}


def few_ranks(rng):
    # Only three ranks, so many mechanics share one, and the number of cars varies.
    return {"ranks": [rng.int(1, 3) for _ in range(N)], "cars": rng.int(900_000, CARS)}
