"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def random_stairs(rng):
    return {"heights": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(1, 100)}


def zigzag_stairs(rng):
    # Heights swing between the two limits.
    return {"heights": [10_000 if i % 2 else 0 for i in range(N)], "k": 100}


def rising_stairs(rng):
    # Every stair is one higher than the last, so no shortcut skips the scan.
    return {"heights": [i for i in range(N)], "k": 100}
