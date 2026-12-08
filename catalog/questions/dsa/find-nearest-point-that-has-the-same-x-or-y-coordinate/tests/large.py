"""Generators for large tests. Uses harness rng methods."""

N = 10_000


def large_all_valid(rng):
    return {"x": 5000, "y": 5000, "points": [[5000, rng.int(1, 10_000)] for _ in range(N)]}


def large_random(rng):
    return {
        "x": rng.int(1, 10_000),
        "y": rng.int(1, 10_000),
        "points": [[rng.int(1, 10_000), rng.int(1, 10_000)] for _ in range(N)],
    }
