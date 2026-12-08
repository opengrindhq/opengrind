"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 50


def small_polygon(rng):
    return {"values": [rng.int(1, 100) for _ in range(8)]}


def random_polygon(rng):
    return {"values": [rng.int(1, 100) for _ in range(N)]}


def all_hundred(rng):
    # Every corner at the limit, so every triangle has the largest possible score.
    return {"values": [100] * N}


def zigzag(rng):
    # Corners alternate between the smallest and the largest value.
    return {"values": [1 if i % 2 == 0 else 100 for i in range(N)]}
