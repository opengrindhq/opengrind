"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def max_whole(rng):
    return {"head": [rng.int(-500, 500) for _ in range(N)], "left": 1, "right": N}


def max_range(rng):
    left = rng.int(2, 250)
    right = rng.int(251, N - 1)
    return {"head": [rng.int(-500, 500) for _ in range(N)], "left": left, "right": right}


def max_limits(rng):
    # Values alternate between the two limits, so every reversed node is easy to tell apart.
    return {"head": [500 if i % 2 == 0 else -500 for i in range(N)], "left": 2, "right": N - 1}
