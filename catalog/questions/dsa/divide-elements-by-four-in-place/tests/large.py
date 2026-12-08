"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 5000


def random_row(rng):
    return {"arr": [rng.int(0, 100) for _ in range(N)]}


def rising_row(rng):
    # Values climb from 0 to 100, so the -1 rule applies only near the start.
    return {"arr": [i * 101 // N for i in range(N)]}


def small_row(rng):
    # Only 0 to 3 appear, so every quotient is 0 and every slot becomes -1.
    return {"arr": [rng.int(0, 3) for _ in range(N)]}
