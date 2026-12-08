"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 60_000


def random_songs(rng):
    return {"time": [rng.int(1, 500) for _ in range(N)]}


def multiples_of_sixty(rng):
    # Every pair adds to a multiple of 60, so the answer is about the largest it can be.
    return {"time": [60 * rng.int(1, 8) for _ in range(N)]}


def tight_range(rng):
    # Sums stay between 960 and 1000, so only exact pairs of 960 count.
    return {"time": [rng.int(480, 500) for _ in range(N)]}
