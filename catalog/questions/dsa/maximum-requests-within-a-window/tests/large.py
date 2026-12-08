"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_times(rng):
    return {"timestamps": [rng.int(0, 1_000_000_000) for _ in range(N)], "window": rng.int(0, 1_000_000)}


def spread_times(rng):
    # Requests every 10,000 seconds: a window of 50,000 holds at most six of them.
    return {"timestamps": [i * 10_000 for i in range(N)], "window": 50_000}


def same_moment(rng):
    # Every request lands on the same second, with a window of size 0.
    return {"timestamps": [1_000_000_000] * N, "window": 0}
